import type { ApiConfig, CommentDto, FieldDto } from "./types";

const STORAGE_TOKEN = "agroscout_token";
const STORAGE_CFG = "agroscout_api_urls";

/** У production / preview звертайтесь до API напряму; у `npm run dev` — через Vite proxy (див. vite.config). */
const prodDefaults: ApiConfig = {
  userApi: "http://localhost:8080",
  postApi: "http://localhost:8081",
  geoApi: "http://localhost:8082",
};

const devProxyDefaults: ApiConfig = {
  userApi: "/user-api",
  postApi: "/post-api",
  geoApi: "/geo-api",
};

export const defaultConfig: ApiConfig = import.meta.env.DEV ? devProxyDefaults : prodDefaults;

function isOldDirectDockerUrl(url: string | undefined): boolean {
  if (!url) return false;
  return /^(https?:)?\/\/(localhost|127\.0\.0\.1):808[0-2]\b/.test(url.trim());
}

/** Відносні шляхи без провідного "/" з `/profile` перетворюються на `/profile/user-api/...` → 404. */
function normalizeDevApiBase(raw: string | undefined, fallback: string): string {
  const v = (raw ?? fallback).trim();
  if (!v) return fallback;
  if (isOldDirectDockerUrl(v)) return fallback;
  if (/^https?:\/\//i.test(v)) return trimApiBase(v);
  return v.startsWith("/") ? trimApiBase(v) : `/${trimApiBase(v)}`;
}

export function loadStoredConfig(): ApiConfig {
  const base = import.meta.env.DEV ? devProxyDefaults : prodDefaults;
  try {
    const raw = localStorage.getItem(STORAGE_CFG);
    if (!raw) return { ...base };
    const parsed = JSON.parse(raw) as Partial<ApiConfig>;
    if (import.meta.env.DEV) {
      return {
        userApi: normalizeDevApiBase(parsed.userApi, base.userApi),
        postApi: normalizeDevApiBase(parsed.postApi, base.postApi),
        geoApi: normalizeDevApiBase(parsed.geoApi, base.geoApi),
      };
    }
    return { ...base, ...parsed };
  } catch {
    return { ...base };
  }
}

export function saveStoredConfig(cfg: ApiConfig) {
  localStorage.setItem(STORAGE_CFG, JSON.stringify(cfg));
}

export function getToken(): string {
  return localStorage.getItem(STORAGE_TOKEN) ?? "";
}

export function setToken(token: string | null) {
  if (token) localStorage.setItem(STORAGE_TOKEN, token);
  else localStorage.removeItem(STORAGE_TOKEN);
}

export function trimApiBase(url: string) {
  return url.replace(/\/$/, "");
}

function trimBase(url: string) {
  return trimApiBase(url);
}

async function parseJsonResponse(res: Response): Promise<unknown> {
  const text = await res.text();
  if (!text) return null;
  try {
    return JSON.parse(text);
  } catch {
    return text;
  }
}

/** Запобігає 404: зі сторінки `/profile` відносний `user-api/...` інакше піде в `/profile/user-api/...`. */
function normalizeFetchUrl(url: string): string {
  const u = url.trim();
  if (!u || /^https?:\/\//i.test(u)) return u;
  return u.startsWith("/") ? u : `/${u}`;
}

export async function apiFetch(
  url: string,
  init: RequestInit & { token?: string | null } = {}
): Promise<unknown> {
  url = normalizeFetchUrl(url);
  const { token, headers: h, ...rest } = init;
  const headers: HeadersInit = {
    ...(typeof h === "object" && h !== null ? h : {}),
  };
  const hdr = headers as Record<string, string>;
  const t = token !== undefined && token !== null ? token : getToken();
  if (t) hdr["Authorization"] = `Bearer ${t}`;
  const isForm = typeof FormData !== "undefined" && rest.body instanceof FormData;
  if (rest.body && !isForm && hdr["Content-Type"] === undefined)
    hdr["Content-Type"] = "application/json";

  const res = await fetch(url, { ...rest, headers });
  const data = await parseJsonResponse(res);
  if (!res.ok) {
    const msg =
      (typeof data === "object" &&
        data !== null &&
        ("title" in data || "detail" in data || "message" in data) &&
        String(
          (data as { title?: string; detail?: string; message?: string }).title ??
            (data as { detail?: string }).detail ??
            (data as { message?: string }).message
        )) ||
      (typeof data === "string" ? data : res.statusText);
    throw new Error(msg || `HTTP ${res.status}`);
  }
  return data;
}

export async function register(
  cfg: ApiConfig,
  body: {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    role?: string | null;
  }
): Promise<void> {
  const res = await fetch(normalizeFetchUrl(`${trimBase(cfg.userApi)}/api/auth/register`), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      firstName: body.firstName,
      lastName: body.lastName,
      email: body.email,
      password: body.password,
      role: body.role ?? null,
    }),
  });
  const text = await res.text();
  let data: Record<string, unknown> | null = null;
  if (text) {
    try {
      data = JSON.parse(text) as Record<string, unknown>;
    } catch {
      if (!res.ok) throw new Error(text || res.statusText);
    }
  }
  if (!res.ok) throw new Error(String(data?.message ?? data?.title ?? text ?? res.statusText));
}

export async function login(cfg: ApiConfig, email: string, password: string): Promise<string> {
  const res = await fetch(normalizeFetchUrl(`${trimBase(cfg.userApi)}/api/auth/login`), {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password }),
  });
  const text = await res.text();
  let data: Record<string, unknown> | null = null;
  if (text) {
    try {
      data = JSON.parse(text) as Record<string, unknown>;
    } catch {
      throw new Error(text || res.statusText);
    }
  }
  if (!res.ok) throw new Error(String(data?.message ?? text ?? res.statusText));
  const token = (data?.token ?? data?.Token) as string | undefined;
  if (!token) throw new Error("Токен не отримано");
  return token;
}

export type ProfileMeDto = {
  email: string;
  firstName: string;
  lastName: string;
  role: string;
};

export async function fetchMyProfile(cfg: ApiConfig): Promise<ProfileMeDto> {
  const data = (await apiFetch(`${trimBase(cfg.userApi)}/api/profile/me`, { method: "GET" })) as Record<
    string,
    unknown
  >;
  return {
    email: String(data.email ?? data.Email ?? ""),
    firstName: String(data.firstName ?? data.FirstName ?? ""),
    lastName: String(data.lastName ?? data.LastName ?? ""),
    role: String(data.role ?? data.Role ?? ""),
  };
}

export async function patchMyProfile(
  cfg: ApiConfig,
  body: { firstName: string; lastName: string }
): Promise<void> {
  await apiFetch(`${trimBase(cfg.userApi)}/api/profile/me`, {
    method: "PATCH",
    body: JSON.stringify({ firstName: body.firstName, lastName: body.lastName }),
  });
}

export async function fetchFields(cfg: ApiConfig): Promise<FieldDto[]> {
  const data = await apiFetch(`${trimBase(cfg.geoApi)}/api/fields`, { method: "GET" });
  return Array.isArray(data) ? (data as FieldDto[]) : [];
}

export async function createPost(
  cfg: ApiConfig,
  body: { description: string; imageUrl: string | null; latitude: number; longitude: number }
) {
  return apiFetch(`${trimBase(cfg.postApi)}/api/posts`, {
    method: "POST",
    body: JSON.stringify(body),
  });
}

/** Публічний шлях зображення (/uploads/...) → повний URL для <img src> у dev/prod. */
export function resolvePostMediaUrl(postApi: string, imageUrl: string): string {
  const u = (imageUrl ?? "").trim();
  if (!u) return "";
  if (/^https?:\/\//i.test(u)) return u;
  if (u.startsWith("/")) return `${trimBase(postApi)}${u}`;
  return u;
}

export async function uploadPostImage(cfg: ApiConfig, file: File): Promise<string> {
  const form = new FormData();
  form.append("file", file);
  const data = (await apiFetch(`${trimBase(cfg.postApi)}/api/posts/upload`, {
    method: "POST",
    body: form,
  })) as Record<string, unknown>;
  const url = String(data.imageUrl ?? data.ImageUrl ?? "");
  if (!url) throw new Error("Сервер не повернув URL зображення.");
  return url;
}

export function normalizeCommentPayload(raw: Record<string, unknown>): CommentDto | null {
  const id = String(raw.id ?? raw.Id ?? "");
  const postId = String(raw.postId ?? raw.PostId ?? "");
  if (!id || !postId) return null;
  const af = raw.authorFirstName ?? raw.AuthorFirstName;
  const al = raw.authorLastName ?? raw.AuthorLastName;
  const ar = raw.authorRole ?? raw.AuthorRole;
  return {
    id,
    postId,
    userId: String(raw.userId ?? raw.UserId ?? ""),
    text: String(raw.text ?? raw.Text ?? ""),
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ""),
    isAiGenerated: Boolean(raw.isAiGenerated ?? raw.IsAiGenerated ?? false),
    authorFirstName: typeof af === "string" ? af : null,
    authorLastName: typeof al === "string" ? al : null,
    authorRole: typeof ar === "string" ? ar : null,
  };
}

export async function fetchComments(cfg: ApiConfig, postId: string): Promise<CommentDto[]> {
  const data = await apiFetch(`${trimBase(cfg.postApi)}/api/posts/${postId}/comments`, {
    method: "GET",
  });
  if (!Array.isArray(data)) return [];
  const out: CommentDto[] = [];
  for (const row of data) {
    if (row && typeof row === "object") {
      const c = normalizeCommentPayload(row as Record<string, unknown>);
      if (c) out.push(c);
    }
  }
  return out;
}

export async function addComment(cfg: ApiConfig, postId: string, text: string): Promise<CommentDto> {
  const data = (await apiFetch(`${trimBase(cfg.postApi)}/api/posts/${postId}/comments`, {
    method: "POST",
    body: JSON.stringify({ text }),
  })) as Record<string, unknown>;
  const c = normalizeCommentPayload(data);
  if (!c) throw new Error("Некоректна відповідь сервера.");
  return c;
}

export async function verifyPost(cfg: ApiConfig, postId: string): Promise<unknown> {
  return apiFetch(`${trimBase(cfg.postApi)}/api/posts/${postId}/verify`, { method: "POST" });
}

export async function createField(cfg: ApiConfig, body: { name: string; coordinates: number[][] }) {
  return apiFetch(`${trimBase(cfg.geoApi)}/api/fields`, {
    method: "POST",
    body: JSON.stringify(body),
  });
}

export function lonLatRingFromLeaflet(latlngs: { lat: number; lng: number }[]): number[][] {
  const eps = 1e-9;
  const ring = latlngs.map((ll) => [ll.lng, ll.lat]);
  const first = ring[0];
  const last = ring[ring.length - 1];
  if (Math.abs(first[0] - last[0]) > eps || Math.abs(first[1] - last[1]) > eps)
    ring.push([first[0], first[1]]);
  return ring;
}

export function fieldCoordsToLeafletLatLngs(coords: number[][]): [number, number][] {
  return coords.map((pair) => [pair[1], pair[0]] as [number, number]);
}
