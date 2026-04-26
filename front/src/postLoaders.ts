import { apiFetch } from "./api";
import type { ApiConfig, PostDto } from "./types";

export const DEFAULT_NEAR_RADIUS_METERS = 5000;

function trim(url: string) {
  return url.replace(/\/$/, "");
}

export function normalizePost(raw: Record<string, unknown>): PostDto | null {
  const id = String(raw.id ?? raw.Id ?? "");
  const lat = Number(raw.latitude ?? raw.Latitude);
  const lon = Number(raw.longitude ?? raw.Longitude);
  if (!id || Number.isNaN(lat) || Number.isNaN(lon)) return null;
  const trustRaw = raw.trustScore ?? raw.TrustScore;
  const countRaw = raw.expertConfirmationCount ?? raw.ExpertConfirmationCount;
  return {
    id,
    userId: String(raw.userId ?? raw.UserId ?? ""),
    description: String(raw.description ?? raw.Description ?? ""),
    imageUrl: String(raw.imageUrl ?? raw.ImageUrl ?? ""),
    latitude: lat,
    longitude: lon,
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ""),
    isVerified: Boolean(raw.isVerified ?? raw.IsVerified ?? false),
    trustScore: Number.isFinite(Number(trustRaw)) ? Number(trustRaw) : 0,
    expertConfirmationCount: Number.isFinite(Number(countRaw)) ? Number(countRaw) : 0,
  };
}

function normalizePosts(data: unknown): PostDto[] {
  if (!Array.isArray(data)) return [];
  const out: PostDto[] = [];
  for (const row of data) {
    if (row && typeof row === "object") {
      const p = normalizePost(row as Record<string, unknown>);
      if (p) out.push(p);
    }
  }
  return out;
}

/** GET /api/posts — усі пости (потрібен Bearer). */
export async function loadAllPosts(cfg: ApiConfig, signal?: AbortSignal): Promise<PostDto[]> {
  const data = await apiFetch(`${trim(cfg.postApi)}/api/posts`, { method: "GET", signal });
  return normalizePosts(data);
}

/** GET /api/posts/near?lat=&lon=&radius= (метри). Leaflet → lat, lon у query. */
export async function loadNearbyPosts(
  cfg: ApiConfig,
  lat: number,
  lon: number,
  radiusMeters: number,
  signal?: AbortSignal
): Promise<PostDto[]> {
  const path = `${trim(cfg.postApi)}/api/posts/near`;
  const qs = new URLSearchParams({
    lat: String(lat),
    lon: String(lon),
    radius: String(radiusMeters),
  });
  const data = await apiFetch(`${path}?${qs}`, { method: "GET", signal });
  return normalizePosts(data);
}

/** GET /api/fields/{id}/posts — пости всередині поля. */
export async function loadFieldPosts(cfg: ApiConfig, fieldId: string, signal?: AbortSignal): Promise<PostDto[]> {
  const data = await apiFetch(`${trim(cfg.geoApi)}/api/fields/${fieldId}/posts`, {
    method: "GET",
    signal,
  });
  return normalizePosts(data);
}
