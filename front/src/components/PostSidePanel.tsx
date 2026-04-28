import { useCallback, useEffect, useMemo, useState } from "react";
import * as signalR from "@microsoft/signalr";
import {
  addComment,
  fetchComments,
  getToken,
  normalizeCommentPayload,
  resolvePostMediaUrl,
  trimApiBase,
  verifyPost,
} from "../api";
import { normalizePost } from "../postLoaders";
import type { ApiConfig, CommentDto, PostDto } from "../types";
import { formatRoleUk, tokenHasRole, tokenSubject } from "../jwtRoles";

type Props = {
  config: ApiConfig;
  post: PostDto;
  onClose: () => void;
  onPostVerified: (updated: PostDto) => void;
  onStatus: (msg: string, err?: boolean) => void;
};

export function PostSidePanel({ config, post, onClose, onPostVerified, onStatus }: Props) {
  const [comments, setComments] = useState<CommentDto[]>([]);
  const [draft, setDraft] = useState("");
  const [busy, setBusy] = useState(false);
  const [verifyBusy, setVerifyBusy] = useState(false);

  const token = getToken();
  const isExpert = tokenHasRole(token, "Expert");
  const mySub = tokenSubject(token);
  const isOwnPost = mySub !== null && mySub.toLowerCase() === post.userId.toLowerCase();
  const imgSrc = resolvePostMediaUrl(config.postApi, post.imageUrl);

  const canVerify = isExpert && !isOwnPost && !post.isVerified;

  const reloadComments = useCallback(async () => {
    try {
      const list = await fetchComments(config, post.id);
      setComments(list);
    } catch (e) {
      onStatus(e instanceof Error ? e.message : String(e), true);
    }
  }, [config, post.id, onStatus]);

  useEffect(() => {
    void reloadComments();
  }, [post.id, reloadComments]);

  useEffect(() => {
    if (!token) return;
    const url = `${trimApiBase(config.postApi)}/hubs/post`;
    const hub = new signalR.HubConnectionBuilder()
      .withUrl(url, { accessTokenFactory: () => getToken() })
      .withAutomaticReconnect()
      .build();

    hub.on("NewComment", (payload: unknown) => {
      if (!payload || typeof payload !== "object") return;
      const c = normalizeCommentPayload(payload as Record<string, unknown>);
      if (!c || c.postId !== post.id) return;
      setComments((prev) => {
        if (prev.some((x) => x.id === c.id)) return prev;
        return [...prev, c].sort((a, b) => a.createdAt.localeCompare(b.createdAt));
      });
    });

    let cancelled = false;
    void (async () => {
      try {
        await hub.start();
        if (cancelled) return;
        await hub.invoke("JoinPost", post.id);
      } catch (e) {
        if (!cancelled) onStatus(e instanceof Error ? e.message : String(e), true);
      }
    })();

    return () => {
      cancelled = true;
      void (async () => {
        try {
          await hub.invoke("LeavePost", post.id);
        } catch {
          /* ignore */
        }
        await hub.stop();
      })();
    };
  }, [config.postApi, post.id, token, onStatus]);

  const sendComment = async () => {
    const text = draft.trim();
    if (!text) return;
    try {
      setBusy(true);
      const created = await addComment(config, post.id, text);
      setDraft("");
      setComments((prev) => {
        if (prev.some((x) => x.id === created.id)) return prev;
        return [...prev, created].sort((a, b) => a.createdAt.localeCompare(b.createdAt));
      });
    } catch (e) {
      onStatus(e instanceof Error ? e.message : String(e), true);
    } finally {
      setBusy(false);
    }
  };

  const onVerify = async () => {
    try {
      setVerifyBusy(true);
      const raw = (await verifyPost(config, post.id)) as Record<string, unknown>;
      const updated = normalizePost(raw);
      if (!updated) throw new Error("Некоректна відповідь після верифікації.");
      onPostVerified(updated);
      onStatus("Підтвердження збережено.");
    } catch (e) {
      onStatus(e instanceof Error ? e.message : String(e), true);
    } finally {
      setVerifyBusy(false);
    }
  };

  const sorted = useMemo(
    () => [...comments].sort((a, b) => a.createdAt.localeCompare(b.createdAt)),
    [comments]
  );

  const createdAtLabel = useMemo(() => formatDateTime(post.createdAt), [post.createdAt]);

  return (
    <aside className="post-panel" aria-label="Пост і обговорення">
      <div className="post-panel__head">
        <div>
          <p className="post-panel__kicker">Звіт з поля</p>
          <h2 className="post-panel__title">Деталі поста</h2>
        </div>
        <button type="button" className="btn btn--icon btn--ghost post-panel__close" onClick={onClose} aria-label="Закрити панель">
          <span aria-hidden>×</span>
        </button>
      </div>

      {imgSrc ? (
        <div className="post-panel__media">
          <img
            className="post-panel__img"
            src={imgSrc}
            alt=""
            onError={(e) => {
              (e.target as HTMLImageElement).style.display = "none";
            }}
          />
          <span className={`post-panel__media-tag${post.isVerified ? " is-ok" : ""}`}>
            {post.isVerified ? "Verified" : "На перевірці"}
          </span>
        </div>
      ) : null}

      <div className="post-panel__coords-row">
        <span className="post-panel__coords" title="Широта, довгота">
          <span aria-hidden>📍</span>
          {post.latitude.toFixed(5)}, {post.longitude.toFixed(5)}
        </span>
        {createdAtLabel ? (
          <span className="post-panel__time" title="Дата звіту">
            <span aria-hidden>🕒</span>
            {createdAtLabel}
          </span>
        ) : null}
      </div>

      <p className="post-panel__desc">{post.description}</p>

      <div className="post-panel__meta">
        <span className="post-panel__meta-muted">
          Підтверджень: <strong>{post.expertConfirmationCount} / 3</strong>
        </span>
        {isOwnPost ? <span className="post-panel__badge">Ваш звіт</span> : null}
      </div>

      <div className="post-panel__trust-block">
        <div className="post-panel__trust-head">
          <span>Рівень довіри</span>
          <span className="post-panel__trust-value">{post.trustScore}%</span>
        </div>
        <div
          className="post-panel__trust"
          role="progressbar"
          aria-valuemin={0}
          aria-valuemax={100}
          aria-valuenow={post.trustScore}
        >
          <div className="post-panel__trust-fill" style={{ width: `${Math.min(100, Math.max(0, post.trustScore))}%` }} />
        </div>
      </div>

      {canVerify ? (
        <button
          type="button"
          className="btn btn--primary post-panel__verify"
          disabled={verifyBusy}
          onClick={() => void onVerify()}
        >
          {verifyBusy ? "…" : "Підтвердити діагноз (експерт)"}
        </button>
      ) : null}

      <h3 className="post-panel__h3">
        Обговорення <span className="post-panel__h3-count">{sorted.length}</span>
      </h3>
      <ul className="post-panel__comments">
        {sorted.length === 0 ? (
          <li className="post-panel__comment post-panel__comment--empty">
            Поки немає коментарів. Будьте першим, хто висловиться.
          </li>
        ) : null}
        {sorted.map((c) => {
          const isMine = mySub !== null && c.userId.toLowerCase() === mySub.toLowerCase();
          const variant = c.isAiGenerated ? "ai" : isMine ? "me" : "other";
          return (
            <li
              key={c.id}
              className={`post-panel__comment post-panel__comment--${variant}`}
            >
              <div className="post-panel__comment-top">
                <span
                  className={`post-panel__author${c.isAiGenerated ? " post-panel__author--ai" : ""}`}
                >
                  <span
                    className={`post-panel__avatar post-panel__avatar--${variant}`}
                    aria-hidden
                  >
                    {commentInitials(c, isMine)}
                  </span>
                  <span className="post-panel__author-name">{commentPersonLine(c, isMine)}</span>
                </span>
                <span className="post-panel__comment-meta">{formatTime(c.createdAt)}</span>
              </div>
              <p className="post-panel__comment-text">{c.text}</p>
            </li>
          );
        })}
      </ul>

      <div className="post-panel__compose">
        <textarea
          value={draft}
          onChange={(e) => setDraft(e.target.value)}
          onKeyDown={(e) => {
            if (e.key === "Enter" && (e.ctrlKey || e.metaKey)) {
              e.preventDefault();
              if (!busy) void sendComment();
            }
          }}
          placeholder="Коментар… (Ctrl+Enter — надіслати)"
          rows={3}
        />
        <button type="button" className="btn btn--accent" disabled={busy} onClick={() => void sendComment()}>
          {busy ? "Надсилання…" : "Надіслати"}
        </button>
      </div>
    </aside>
  );
}

function formatTime(iso: string) {
  try {
    const d = new Date(iso);
    return d.toLocaleString(undefined, { dateStyle: "short", timeStyle: "short" });
  } catch {
    return iso;
  }
}

function formatDateTime(iso: string): string {
  if (!iso) return "";
  try {
    const d = new Date(iso);
    if (Number.isNaN(d.getTime())) return "";
    return d.toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
  } catch {
    return "";
  }
}

function initials(id: string): string {
  const cleaned = id.replace(/[^a-zA-Z0-9]/g, "");
  if (cleaned.length === 0) return "?";
  return cleaned.slice(0, 2).toUpperCase();
}

function commentPersonLine(c: CommentDto, isMine: boolean): string {
  if (c.isAiGenerated) return "AI-асистент";
  const fn = (c.authorFirstName ?? "").trim();
  const ln = (c.authorLastName ?? "").trim();
  const name = `${fn} ${ln}`.trim();
  const display = name || (isMine ? "Ви" : "Користувач");
  const rolePart = c.authorRole ? ` (${formatRoleUk(c.authorRole)})` : "";
  return `${display}${rolePart}`;
}

function commentInitials(c: CommentDto, isMine: boolean): string {
  if (c.isAiGenerated) return "AI";
  const fn = (c.authorFirstName ?? "").trim();
  const ln = (c.authorLastName ?? "").trim();
  if (fn || ln) {
    const a = (fn.charAt(0) + (ln.charAt(0) || fn.charAt(1) || "")).toUpperCase();
    if (a.replace(/\s/g, "").length > 0) return a.slice(0, 2);
  }
  if (isMine) return "Я";
  return initials(c.userId);
}
