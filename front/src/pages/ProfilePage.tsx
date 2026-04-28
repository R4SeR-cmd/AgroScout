import { type FormEvent, useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { fetchMyProfile, getToken, loadStoredConfig, patchMyProfile } from "../api";
import { formatRoleUk } from "../jwtRoles";

export default function ProfilePage() {
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [role, setRole] = useState("");
  const [error, setError] = useState("");
  const [ok, setOk] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (!getToken()) {
      navigate("/login", { replace: true });
      return;
    }
    const cfg = loadStoredConfig();
    void (async () => {
      try {
        setLoading(true);
        const p = await fetchMyProfile(cfg);
        setEmail(p.email);
        setFirstName(p.firstName);
        setLastName(p.lastName);
        setRole(p.role);
        setError("");
      } catch (e) {
        setError(e instanceof Error ? e.message : String(e));
      } finally {
        setLoading(false);
      }
    })();
  }, [navigate]);

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError("");
    setOk("");
    const f = firstName.trim();
    const l = lastName.trim();
    if (!f || !l) {
      setError("Ім'я та прізвище не можуть бути порожніми.");
      return;
    }
    try {
      setSaving(true);
      await patchMyProfile(loadStoredConfig(), { firstName: f, lastName: l });
      setOk("Збережено. Щоб оновити ім'я в тулбарі та токені, вийдіть і увійдіть знову.");
    } catch (err) {
      setError(err instanceof Error ? err.message : String(err));
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="auth-layout">
      <div className="auth-card auth-card--wide">
        <div className="auth-card__header">
          <span className="auth-card__logo" aria-hidden>
            <svg viewBox="0 0 32 32" width="26" height="26" aria-hidden focusable="false">
              <path
                d="M16 3c4 5 7 9 7 14a7 7 0 1 1-14 0c0-5 3-9 7-14z"
                fill="#052e16"
                opacity="0.55"
              />
              <path d="M16 6c3 4 5 8 5 11a5 5 0 1 1-10 0c0-3 2-7 5-11z" fill="#ecfdf5" />
            </svg>
          </span>
          <div>
            <h1 className="auth-card__title">Мій профіль</h1>
            <p className="auth-card__subtitle">Ім'я та прізвище відображаються в коментарях і в обліковому записі.</p>
          </div>
        </div>

        {loading ? <p className="auth-banner">Завантаження…</p> : null}
        {error ? <p className="auth-banner auth-banner--error">{error}</p> : null}
        {ok ? <p className="auth-banner auth-banner--success">{ok}</p> : null}

        {!loading ? (
          <form className="auth-form" onSubmit={(e) => void onSubmit(e)}>
            <label className="auth-label" htmlFor="profile-email">
              Email
            </label>
            <input id="profile-email" className="auth-input" type="email" value={email} readOnly />

            <label className="auth-label" htmlFor="profile-role">
              Роль
            </label>
            <input id="profile-role" className="auth-input" type="text" value={formatRoleUk(role)} readOnly />

            <label className="auth-label" htmlFor="profile-first">
              Ім'я
            </label>
            <input
              id="profile-first"
              className="auth-input"
              type="text"
              autoComplete="given-name"
              value={firstName}
              onChange={(e) => setFirstName(e.target.value)}
            />

            <label className="auth-label" htmlFor="profile-last">
              Прізвище
            </label>
            <input
              id="profile-last"
              className="auth-input"
              type="text"
              autoComplete="family-name"
              value={lastName}
              onChange={(e) => setLastName(e.target.value)}
            />

            <div className="auth-actions">
              <button type="submit" className="btn btn--primary" disabled={saving}>
                {saving ? "Збереження…" : "Зберегти"}
              </button>
              <Link to="/" className="btn btn--ghost">
                На карту
              </Link>
            </div>
          </form>
        ) : null}
      </div>
    </div>
  );
}
