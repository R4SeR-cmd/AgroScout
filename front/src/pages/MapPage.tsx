import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  createField,
  createPost,
  fetchFields,
  getToken,
  loadStoredConfig,
  lonLatRingFromLeaflet,
  saveStoredConfig,
  setToken as persistToken,
  uploadPostImage,
} from "../api";
import type { ApiConfig, FieldDto, PostDto, PostViewMode } from "../types";
import { AgroMap } from "../components/AgroMap";
import { FieldSaveModal } from "../components/FieldSaveModal";
import { GeoFeedPanel } from "../components/GeoFeedPanel";
import { PostCreateModal } from "../components/PostCreateModal";
import { PostSidePanel } from "../components/PostSidePanel";
import { Toolbar } from "../components/Toolbar";
import { tokenDisplayName, tokenHasRole } from "../jwtRoles";
import {
  DEFAULT_NEAR_RADIUS_METERS,
  loadAllPosts,
  loadFieldPosts,
  loadNearbyPosts,
} from "../postLoaders";

export default function MapPage() {
  const navigate = useNavigate();
  const [config, setConfig] = useState<ApiConfig>(() => loadStoredConfig());
  const [token, setTokenState] = useState(() => getToken());
  const [posts, setPosts] = useState<PostDto[]>([]);
  const [fields, setFields] = useState<FieldDto[]>([]);
  const [status, setStatus] = useState("");
  const [statusError, setStatusError] = useState(false);

  const [postViewMode, setPostViewMode] = useState<PostViewMode>("all");
  const [selectedFieldId, setSelectedFieldId] = useState<string | null>(null);

  const [fieldDrawMode, setFieldDrawMode] = useState(false);
  const [fieldDraft, setFieldDraft] = useState<{ lat: number; lng: number }[]>([]);

  const [pendingPost, setPendingPost] = useState<{ lat: number; lng: number } | null>(null);
  const [postDesc, setPostDesc] = useState("");
  const [postImageUrl, setPostImageUrl] = useState("");
  const [postImageFile, setPostImageFile] = useState<File | null>(null);
  const [postBusy, setPostBusy] = useState(false);
  const [selectedPostId, setSelectedPostId] = useState<string | null>(null);
  const [verifiedClusterMode, setVerifiedClusterMode] = useState(false);
  const [verifiedHeatmapMode, setVerifiedHeatmapMode] = useState(false);
  const [feedOpen, setFeedOpen] = useState(true);

  const [fieldModalOpen, setFieldModalOpen] = useState(false);
  const [fieldName, setFieldName] = useState("");
  const [fieldBusy, setFieldBusy] = useState(false);

  const postsAbortRef = useRef<AbortController | null>(null);
  const lastMapCenterRef = useRef({ lat: 49.8397, lng: 24.0297 });

  const loggedIn = !!token;

  const setStatusMsg = useCallback((msg: string, err = false) => {
    setStatus(msg);
    setStatusError(err);
  }, []);

  const abortPostsFetch = () => {
    postsAbortRef.current?.abort();
    postsAbortRef.current = null;
  };

  const reloadFields = useCallback(async () => {
    const f = await fetchFields(config);
    setFields(f);
  }, [config]);

  /** Пости для режимів «усі» та «по полю» (не «поруч»). */
  const reloadPostsAllOrField = useCallback(async () => {
    if (!getToken()) return;
    abortPostsFetch();
    const ac = new AbortController();
    postsAbortRef.current = ac;
    try {
      if (postViewMode === "all") {
        setPosts(await loadAllPosts(config, ac.signal));
        setStatusMsg("Пости: усі");
      } else if (postViewMode === "field") {
        if (!selectedFieldId) {
          setPosts([]);
          setStatusMsg("Оберіть поле на карті (клік по полігону).");
          return;
        }
        setPosts(await loadFieldPosts(config, selectedFieldId, ac.signal));
        setStatusMsg("Пости в обраному полі");
      }
    } catch (e) {
      if ((e as Error).name === "AbortError") return;
      setStatusMsg(e instanceof Error ? e.message : String(e), true);
    }
  }, [config, postViewMode, selectedFieldId, setStatusMsg]);

  const handleNearCenterStable = useCallback(
    (lat: number, lng: number) => {
      lastMapCenterRef.current = { lat, lng };
      if (postViewMode !== "near" || !getToken()) return;
      abortPostsFetch();
      const ac = new AbortController();
      postsAbortRef.current = ac;
      setStatusMsg("Оновлення постів поруч…");
      loadNearbyPosts(config, lat, lng, DEFAULT_NEAR_RADIUS_METERS, ac.signal)
        .then((list) => {
          if (ac.signal.aborted) return;
          setPosts(list);
          setStatusMsg(`Поруч (${DEFAULT_NEAR_RADIUS_METERS} м): ${list.length} постів`);
        })
        .catch((e) => {
          if ((e as Error).name === "AbortError") return;
          setStatusMsg(e instanceof Error ? e.message : String(e), true);
        });
    },
    [config, postViewMode, setStatusMsg]
  );

  const reloadPostsAfterMutation = useCallback(async () => {
    if (!getToken()) return;
    abortPostsFetch();
    const ac = new AbortController();
    postsAbortRef.current = ac;
    try {
      if (postViewMode === "all") {
        setPosts(await loadAllPosts(config, ac.signal));
      } else if (postViewMode === "near") {
        const { lat, lng } = lastMapCenterRef.current;
        setPosts(await loadNearbyPosts(config, lat, lng, DEFAULT_NEAR_RADIUS_METERS, ac.signal));
      } else if (postViewMode === "field" && selectedFieldId) {
        setPosts(await loadFieldPosts(config, selectedFieldId, ac.signal));
      }
    } catch (e) {
      if ((e as Error).name === "AbortError") return;
      setStatusMsg(e instanceof Error ? e.message : String(e), true);
    }
  }, [config, postViewMode, selectedFieldId, setStatusMsg]);

  useEffect(() => {
    if (!token) {
      setPosts([]);
      setFields([]);
      abortPostsFetch();
      return;
    }
    void (async () => {
      try {
        setStatusMsg("Завантаження полів…");
        await reloadFields();
        setStatusMsg("Поля завантажено.");
      } catch (e) {
        setStatusMsg(e instanceof Error ? e.message : String(e), true);
      }
    })();
  }, [token, reloadFields, setStatusMsg]);

  useEffect(() => {
    if (!token || postViewMode === "near") return;
    void reloadPostsAllOrField();
  }, [token, postViewMode, selectedFieldId, reloadPostsAllOrField]);

  const changePostViewMode = (m: PostViewMode) => {
    if (m === "field") setSelectedFieldId(null);
    if (m === "near" || m === "all") setSelectedFieldId(null);
    if (m === "near") {
      setPosts([]);
      setStatusMsg("Режим «Поруч»: завантаження постів… (рух карти оновлює список)");
    }
    setPostViewMode(m);
  };

  const saveConfig = () => {
    saveStoredConfig(config);
    setStatusMsg("URL збережено.");
  };

  const handleLogout = () => {
    persistToken(null);
    setTokenState("");
    setPosts([]);
    setFields([]);
    setPostViewMode("all");
    setSelectedFieldId(null);
    setFieldDrawMode(false);
    setFieldDraft([]);
    setPendingPost(null);
    setSelectedPostId(null);
    setVerifiedClusterMode(false);
    setVerifiedHeatmapMode(false);
    setFieldModalOpen(false);
    abortPostsFetch();
    setStatusMsg("Вийшли з облікового запису.");
    navigate("/login", { replace: true });
  };

  const exitFieldMode = () => {
    setFieldDrawMode(false);
    setFieldDraft([]);
    setFieldModalOpen(false);
    setFieldName("");
  };

  const handleMapClick = useCallback(
    (lat: number, lng: number) => {
      if (fieldDrawMode) {
        setFieldDraft((prev) => [...prev, { lat, lng }]);
        return;
      }
      if (!getToken()) {
        setStatusMsg("Увійдіть, щоб створювати пости.", true);
        return;
      }
      setSelectedPostId(null);
      setPostDesc("");
      setPostImageUrl("");
      setPostImageFile(null);
      setPendingPost({ lat, lng });
    },
    [fieldDrawMode, setStatusMsg]
  );

  const handlePostVerified = useCallback((updated: PostDto) => {
    setPosts((prev) => prev.map((p) => (p.id === updated.id ? updated : p)));
  }, []);

  const selectedPost = useMemo(
    () => (selectedPostId ? posts.find((p) => p.id === selectedPostId) ?? null : null),
    [posts, selectedPostId]
  );

  const stats = useMemo(
    () => ({
      total: posts.length,
      verified: posts.reduce((n, p) => n + (p.isVerified ? 1 : 0), 0),
    }),
    [posts]
  );

  const userRoleLabel = useMemo(() => {
    if (!token) return null;
    const name = tokenDisplayName(token);
    const role = tokenHasRole(token, "Expert")
      ? "Агроном"
      : tokenHasRole(token, "Scout")
        ? "Скаут"
        : null;
    if (name && role) return `${name} · ${role}`;
    if (name) return name;
    return role;
  }, [token]);

  const handleFieldPolygonClick = useCallback((fieldId: string) => {
    setSelectedFieldId(fieldId);
  }, []);

  const submitPost = async () => {
    if (!pendingPost) return;
    const description = postDesc.trim();
    if (!description) {
      setStatusMsg("Введіть опис поста.", true);
      return;
    }
    let imageUrl = postImageUrl.trim();
    try {
      setPostBusy(true);
      if (postImageFile) {
        imageUrl = await uploadPostImage(config, postImageFile);
      }
      if (!imageUrl) {
        setStatusMsg("Потрібне фото: завантажте файл або вкажіть URL.", true);
        return;
      }
      await createPost(config, {
        description,
        imageUrl,
        latitude: pendingPost.lat,
        longitude: pendingPost.lng,
      });
      setPendingPost(null);
      setPostImageFile(null);
      setStatusMsg("Пост створено.");
      await reloadFields();
      await reloadPostsAfterMutation();
    } catch (e) {
      setStatusMsg(e instanceof Error ? e.message : String(e), true);
    } finally {
      setPostBusy(false);
    }
  };

  const submitField = async () => {
    const name = fieldName.trim();
    if (!name) {
      setStatusMsg("Вкажіть назву поля.", true);
      return;
    }
    if (fieldDraft.length < 3) {
      setStatusMsg("Потрібно щонайменше 3 вершини.", true);
      return;
    }
    try {
      setFieldBusy(true);
      const coordinates = lonLatRingFromLeaflet(fieldDraft);
      await createField(config, { name, coordinates });
      setFieldModalOpen(false);
      setFieldName("");
      exitFieldMode();
      setStatusMsg("Поле створено.");
      await reloadFields();
      await reloadPostsAfterMutation();
    } catch (e) {
      setStatusMsg(e instanceof Error ? e.message : String(e), true);
    } finally {
      setFieldBusy(false);
    }
  };

  const hint = useMemo(() => {
    if (fieldDrawMode) return "Клікайте по карті, щоб додати вершини полігону.";
    if (!loggedIn) return "Завантаження…";
    if (postViewMode === "near") return "Рух карти → пости в радіусі 5 км від центру.";
    if (postViewMode === "field") return "Клік по синьому полю → пости всередині нього.";
    return "Клік по карті — новий пост. Режими: Усі / Поруч / По полю.";
  }, [fieldDrawMode, loggedIn, postViewMode]);

  return (
    <div className="app-shell">
      <Toolbar
        showConnectionSettings={!import.meta.env.DEV}
        config={config}
        onConfigChange={setConfig}
        onSaveConfig={saveConfig}
        loggedIn={loggedIn}
        onLogout={handleLogout}
        postViewMode={postViewMode}
        onPostViewModeChange={changePostViewMode}
        postModeDisabled={fieldDrawMode}
        fieldDrawMode={fieldDrawMode}
        onToggleFieldMode={() => {
          if (!loggedIn) {
            setStatusMsg("Спочатку увійдіть.", true);
            return;
          }
          if (fieldDrawMode) exitFieldMode();
          else {
            setFieldDrawMode(true);
            setFieldDraft([]);
            setPendingPost(null);
            setStatusMsg("Режим поля: додайте вершини.");
          }
        }}
        onUndoFieldPoint={() => setFieldDraft((prev) => prev.slice(0, -1))}
        onFinishFieldPolygon={() => {
          if (fieldDraft.length < 3) {
            setStatusMsg("Потрібно щонайменше 3 вершини.", true);
            return;
          }
          setFieldName("");
          setFieldModalOpen(true);
        }}
        onCancelFieldDraw={exitFieldMode}
        canUndoField={fieldDraft.length > 0}
        status={status}
        statusError={statusError}
        verifiedClusterMode={loggedIn && !fieldDrawMode ? verifiedClusterMode : undefined}
        onVerifiedClusterModeChange={
          loggedIn && !fieldDrawMode ? (v) => setVerifiedClusterMode(v) : undefined
        }
        verifiedHeatmapMode={loggedIn && !fieldDrawMode ? verifiedHeatmapMode : undefined}
        onVerifiedHeatmapModeChange={
          loggedIn && !fieldDrawMode ? (v) => setVerifiedHeatmapMode(v) : undefined
        }
        feedOpen={feedOpen}
        onToggleFeed={loggedIn && !fieldDrawMode ? () => setFeedOpen((v) => !v) : undefined}
        stats={loggedIn ? stats : undefined}
        userRoleLabel={userRoleLabel}
        onOpenProfile={loggedIn ? () => navigate("/profile") : undefined}
      />

      <div
        className={
          "map-wrap" +
          (fieldDrawMode ? " map-wrap--draw" : "") +
          (loggedIn && feedOpen && !fieldDrawMode ? " map-wrap--with-feed" : "")
        }
      >
        <AgroMap
          fieldDraft={fieldDraft}
          fieldDrawMode={fieldDrawMode}
          posts={posts}
          fields={fields}
          postViewMode={postViewMode}
          selectedFieldId={selectedFieldId}
          selectedPostId={selectedPostId}
          showVerifiedClusters={verifiedClusterMode && !fieldDrawMode}
          showVerifiedHeatmap={verifiedHeatmapMode && !fieldDrawMode}
          postApi={config.postApi}
          onMapClick={handleMapClick}
          onPostSelect={(p) => setSelectedPostId(p.id)}
          onNearCenterStable={loggedIn ? handleNearCenterStable : undefined}
          onFieldPolygonClick={loggedIn ? handleFieldPolygonClick : undefined}
        />
        {loggedIn && !fieldDrawMode ? (
          <GeoFeedPanel
            open={feedOpen}
            posts={posts}
            postApi={config.postApi}
            selectedPostId={selectedPostId}
            onSelect={(p) => setSelectedPostId(p.id)}
            onClose={() => setFeedOpen(false)}
          />
        ) : null}
        {selectedPost ? (
          <PostSidePanel
            config={config}
            post={selectedPost}
            onClose={() => setSelectedPostId(null)}
            onPostVerified={handlePostVerified}
            onStatus={setStatusMsg}
          />
        ) : null}
        <div className="hint-chip">{hint}</div>
      </div>

      <PostCreateModal
        open={pendingPost !== null}
        lat={pendingPost?.lat ?? 0}
        lng={pendingPost?.lng ?? 0}
        description={postDesc}
        imageUrl={postImageUrl}
        imageFile={postImageFile}
        onDescriptionChange={setPostDesc}
        onImageUrlChange={setPostImageUrl}
        onImageFileChange={setPostImageFile}
        onClose={() => {
          setPendingPost(null);
          setPostImageFile(null);
        }}
        onSubmit={() => void submitPost()}
        busy={postBusy}
      />

      <FieldSaveModal
        open={fieldModalOpen}
        vertexCount={fieldDraft.length}
        name={fieldName}
        onNameChange={setFieldName}
        onClose={() => setFieldModalOpen(false)}
        onSubmit={() => void submitField()}
        busy={fieldBusy}
      />
    </div>
  );
}
