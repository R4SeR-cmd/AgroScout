import { type FormEvent, useEffect, useState } from "react";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { getToken, loadStoredConfig, login, setToken } from "../api";

export default function LoginPage() {
  const navigate = useNavigate();
  const location = useLocation();
  const fromReg = (location.state as { registered?: boolean } | null)?.registered;

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (getToken()) navigate("/", { replace: true });
  }, [navigate]);

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError("");
    if (!email.trim() || !password) {
      setError("Введіть email і пароль.");
      return;
    }
    try {
      setBusy(true);
      const cfg = loadStoredConfig();
      const token = await login(cfg, email.trim(), password);
      setToken(token);
      navigate("/", { replace: true });
    } catch (err) {
      setError(err instanceof Error ? err.message : String(err));
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="auth-layout">
      <div className="auth-card">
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
            <h1 className="auth-card__title">AgroScout</h1>
            <p className="auth-card__subtitle">
              Геосоціальна платформа агроскаутингу: геотеговані звіти, верифікація агрономами та
              AI-асистент.
            </p>
          </div>
        </div>

        {fromReg ? <p className="auth-banner auth-banner--success">Реєстрація успішна. Увійдіть у систему.</p> : null}

        <form className="auth-form" onSubmit={(e) => void onSubmit(e)}>
          <label className="auth-label" htmlFor="login-email">
            Email
          </label>
          <input
            id="login-email"
            className="auth-input"
            type="email"
            autoComplete="username"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />

          <label className="auth-label" htmlFor="login-password">
            Пароль
          </label>
          <input
            id="login-password"
            className="auth-input"
            type="password"
            autoComplete="current-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />

          {error ? <p className="auth-error">{error}</p> : null}

          <button type="submit" className="auth-submit" disabled={busy}>
            {busy ? "Вхід…" : "Увійти"}
          </button>
        </form>

        <p className="auth-footer">
          Немає облікового запису?{" "}
          <Link className="auth-link" to="/register">
            Зареєструватися
          </Link>
        </p>

        <div className="auth-features" aria-hidden>
          <div className="auth-feature">
            <span className="auth-feature__dot" />
            <span>GPS-звіти з поля та Geo-Feed</span>
          </div>
          <div className="auth-feature">
            <span className="auth-feature__dot" />
            <span>Real-time обговорення (SignalR)</span>
          </div>
          <div className="auth-feature">
            <span className="auth-feature__dot" />
            <span>AI-асистент: попередній діагноз</span>
          </div>
          <div className="auth-feature">
            <span className="auth-feature__dot" />
            <span>Верифікація та теплова карта</span>
          </div>
        </div>
      </div>
    </div>
  );
}
