const ROLE_CLAIM_LONG = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

export function parseJwtPayload(token: string): Record<string, unknown> | null {
  try {
    const parts = token.split(".");
    if (parts.length < 2) return null;
    const b64 = parts[1].replace(/-/g, "+").replace(/_/g, "/");
    const padLen = (4 - (b64.length % 4)) % 4;
    const json = atob(b64 + "=".repeat(padLen));
    return JSON.parse(json) as Record<string, unknown>;
  } catch {
    return null;
  }
}

function claimMatchesRole(value: unknown, role: string): boolean {
  if (typeof value === "string") return value === role;
  if (Array.isArray(value)) return value.some((v) => typeof v === "string" && v === role);
  return false;
}

export function tokenHasRole(token: string, role: string): boolean {
  const p = parseJwtPayload(token);
  if (!p) return false;
  if (claimMatchesRole(p.role ?? p.Role, role)) return true;
  if (claimMatchesRole(p[ROLE_CLAIM_LONG], role)) return true;
  return false;
}

export function tokenSubject(token: string): string | null {
  const p = parseJwtPayload(token);
  if (!p) return null;
  const sub = p.sub ?? p.Sub ?? p.nameid;
  return typeof sub === "string" && sub.length > 0 ? sub : null;
}

/** Локалізована назва ролі для UI (коментарі, профіль). */
export function formatRoleUk(role: string): string {
  const r = role.trim();
  if (!r) return "";
  if (r === "Expert") return "Агроном";
  if (r === "Scout") return "Скаут";
  if (r === "AIAssistant") return "AI-асистент";
  return r;
}

/** Повне ім'я з JWT (profile: name / given_name + family_name). */
export function tokenDisplayName(token: string): string | null {
  const p = parseJwtPayload(token);
  if (!p) return null;
  const name = p.name ?? p.Name;
  if (typeof name === "string" && name.trim().length > 0) return name.trim();
  const given = p.given_name ?? p.givenName;
  const family = p.family_name ?? p.familyName;
  const g = typeof given === "string" ? given.trim() : "";
  const f = typeof family === "string" ? family.trim() : "";
  const combined = `${g} ${f}`.trim();
  return combined.length > 0 ? combined : null;
}
