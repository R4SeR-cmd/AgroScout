import { type FormEvent, useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { getToken, loadStoredConfig, register } from "../api";

const ROLES = [
  { value: "Scout", label: "Скаут (у полі)" },
  { value: "Expert", label: "Агроном (експерт)" },
] as const;

export default function RegisterPage() {
  const navigate = useNavigate();
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirm, setConfirm] = useState("");
  const [role, setRole] = useState<string>("Scout");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (getToken()) navigate("/", { replace: true });
  }, [navigate]);

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError("");
    if (!firstName.trim() || !lastName.trim()) {
      setError("Вкажіть ім'я та прізвище.");
      return;
    }
    if (!email.trim()) {
      setError("Вкажіть email.");
      return;
    }
    if (password.length < 8) {
      setError("Пароль: мінімум 8 символів, велика й мала літери та цифра.");
      return;
    }
    if (password !== confirm) {
      setError("Паролі не збігаються.");
      return;
    }
    try {
      setBusy(true);
      const cfg = loadStoredConfig();
      await register(cfg, {
        firstName: firstName.trim(),
        lastName: lastName.trim(),
        email: email.trim(),
        password,
        role,
      });
      navigate("/login", { replace: true, state: { registered: true } });
    } catch (err) {
      setError(err instanceof Error ? err.message : String(err));
    } finally {
      setBusy(false);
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
            <h1 className="auth-card__title">Реєстрація</h1>
            <p className="auth-card__subtitle">
              Створіть обліковий запис AgroScout і оберіть роль: скаут для збору звітів чи агроном
              для верифікації діагнозів.
            </p>
          </div>
        </div>

        <form className="auth-form" onSubmit={(e) => void onSubmit(e)}>
          <label className="auth-label" htmlFor="reg-first">
            Ім'я
          </label>
          <input
            id="reg-first"
            className="auth-input"
            type="text"
            autoComplete="given-name"
            value={firstName}
            onChange={(e) => setFirstName(e.target.value)}
          />

          <label className="auth-label" htmlFor="reg-last">
            Прізвище
          </label>
          <input
            id="reg-last"
            className="auth-input"
            type="text"
            autoComplete="family-name"
            value={lastName}
            onChange={(e) => setLastName(e.target.value)}
          />

          <label className="auth-label" htmlFor="reg-email">
            Email
          </label>
          <input
            id="reg-email"
            className="auth-input"
            type="email"
            autoComplete="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />

          <label className="auth-label" htmlFor="reg-role">
            Роль
          </label>
          <select id="reg-role" className="auth-input auth-select" value={role} onChange={(e) => setRole(e.target.value)}>
            {ROLES.map((r) => (
              <option key={r.value} value={r.value}>
                {r.label}
              </option>
            ))}
          </select>

          <label className="auth-label" htmlFor="reg-password">
            Пароль
          </label>
          <input
            id="reg-password"
            className="auth-input"
            type="password"
            autoComplete="new-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />

          <label className="auth-label" htmlFor="reg-confirm">
            Підтвердження пароля
          </label>
          <input
            id="reg-confirm"
            className="auth-input"
            type="password"
            autoComplete="new-password"
            value={confirm}
            onChange={(e) => setConfirm(e.target.value)}
          />

          {error ? <p className="auth-error">{error}</p> : null}

          <button type="submit" className="auth-submit" disabled={busy}>
            {busy ? "Зачекайте…" : "Зареєструватися"}
          </button>
        </form>

        <p className="auth-footer">
          Вже є акаунт?{" "}
          <Link className="auth-link" to="/login">
            Увійти
          </Link>
        </p>
      </div>
    </div>
  );
}
