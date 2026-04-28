import type { ApiConfig, PostViewMode } from "../types";

type Props = {
  /** У `npm run dev` ховаємо поля URL — працює проксі Vite (/user-api тощо). */
  showConnectionSettings: boolean;
  config: ApiConfig;
  onConfigChange: (c: ApiConfig) => void;
  onSaveConfig: () => void;
  /** Лише для екрану входу в тулбарі; на карті не передаються. */
  email?: string;
  password?: string;
  onEmailChange?: (v: string) => void;
  onPasswordChange?: (v: string) => void;
  loggedIn: boolean;
  onLogin?: () => void;
  onLogout: () => void;
  postViewMode: PostViewMode;
  onPostViewModeChange: (m: PostViewMode) => void;
  /** Блокує перемикач режимів під час малювання поля. */
  postModeDisabled: boolean;
  fieldDrawMode: boolean;
  onToggleFieldMode: () => void;
  onUndoFieldPoint: () => void;
  onFinishFieldPolygon: () => void;
  onCancelFieldDraw: () => void;
  canUndoField: boolean;
  status: string;
  statusError: boolean;
  /** Кластери лише для верифікованих постів (теплова / епіцентри). */
  verifiedClusterMode?: boolean;
  onVerifiedClusterModeChange?: (v: boolean) => void;
  /** Теплова карта (heatmap) верифікованих постів. */
  verifiedHeatmapMode?: boolean;
  onVerifiedHeatmapModeChange?: (v: boolean) => void;
  /** Показ/приховування Geo-Feed. */
  feedOpen?: boolean;
  onToggleFeed?: () => void;
  /** Коротка зведена статистика для індикаторів. */
  stats?: { total: number; verified: number };
  userRoleLabel?: string | null;
  onOpenProfile?: () => void;
};

export function Toolbar({
  showConnectionSettings,
  config,
  onConfigChange,
  onSaveConfig,
  email,
  password,
  onEmailChange,
  onPasswordChange,
  loggedIn,
  onLogin,
  onLogout,
  postViewMode,
  onPostViewModeChange,
  postModeDisabled,
  fieldDrawMode,
  onToggleFieldMode,
  onUndoFieldPoint,
  onFinishFieldPolygon,
  onCancelFieldDraw,
  canUndoField,
  status,
  statusError,
  verifiedClusterMode,
  onVerifiedClusterModeChange,
  verifiedHeatmapMode,
  onVerifiedHeatmapModeChange,
  feedOpen,
  onToggleFeed,
  stats,
  userRoleLabel,
  onOpenProfile,
}: Props) {
  return (
    <header className="toolbar">
      <div className="toolbar__brand">
        <span className="toolbar__brand-mark" aria-hidden>
          <svg viewBox="0 0 32 32" width="22" height="22" aria-hidden focusable="false">
            <path
              d="M16 3c4 5 7 9 7 14a7 7 0 1 1-14 0c0-5 3-9 7-14z"
              fill="#052e16"
              opacity="0.55"
            />
            <path
              d="M16 6c3 4 5 8 5 11a5 5 0 1 1-10 0c0-3 2-7 5-11z"
              fill="#ecfdf5"
            />
          </svg>
        </span>
        <div className="toolbar__brand-text">
          <span className="toolbar__title">AgroScout</span>
          <span className="toolbar__tagline">
            Геосоціальна платформа агроскаутингу
            {userRoleLabel ? ` · ${userRoleLabel}` : ""}
          </span>
        </div>
        {!showConnectionSettings ? (
          <span
            className="toolbar__dev-pill"
            title="User / Post / Geo / AI йдуть через проксі Vite на localhost:8080–8083. Поля URL не потрібні."
          >
            dev
          </span>
        ) : null}
        {stats ? (
          <span className="toolbar__stats" title="Кількість звітів у поточній вибірці">
            <span className="toolbar__stats-num">{stats.total}</span>
            <span className="toolbar__stats-sep" aria-hidden>
              /
            </span>
            <span className="toolbar__stats-num toolbar__stats-num--ok">{stats.verified}</span>
            <span className="toolbar__stats-label">звіти · verified</span>
          </span>
        ) : null}
      </div>

      {showConnectionSettings ? (
        <div className="toolbar__group">
          <label>
            User
            <input
              type="url"
              value={config.userApi}
              onChange={(e) => onConfigChange({ ...config, userApi: e.target.value })}
            />
          </label>
          <label>
            Post
            <input
              type="url"
              value={config.postApi}
              onChange={(e) => onConfigChange({ ...config, postApi: e.target.value })}
            />
          </label>
          <label>
            Geo
            <input
              type="url"
              value={config.geoApi}
              onChange={(e) => onConfigChange({ ...config, geoApi: e.target.value })}
            />
          </label>
          <button type="button" className="btn btn--ghost" onClick={onSaveConfig}>
            Зберегти URL
          </button>
        </div>
      ) : null}

      {loggedIn && !postModeDisabled ? (
        <div className="toolbar__segment" role="group" aria-label="Режим відображення постів">
          <span className="toolbar__segment-label">Пости</span>
          <button
            type="button"
            className={`toolbar__segment-btn${postViewMode === "all" ? " is-active" : ""}`}
            onClick={() => onPostViewModeChange("all")}
          >
            Усі
          </button>
          <button
            type="button"
            className={`toolbar__segment-btn${postViewMode === "near" ? " is-active" : ""}`}
            onClick={() => onPostViewModeChange("near")}
          >
            Поруч
          </button>
          <button
            type="button"
            className={`toolbar__segment-btn${postViewMode === "field" ? " is-active" : ""}`}
            onClick={() => onPostViewModeChange("field")}
          >
            По полю
          </button>
          {typeof verifiedClusterMode === "boolean" && onVerifiedClusterModeChange ? (
            <button
              type="button"
              className={`toolbar__cluster${verifiedClusterMode ? " is-active" : ""}`}
              title="Верифіковані пости групуються кластерами на карті"
              aria-pressed={verifiedClusterMode}
              onClick={() => onVerifiedClusterModeChange(!verifiedClusterMode)}
            >
              Кластери
            </button>
          ) : null}
          {typeof verifiedHeatmapMode === "boolean" && onVerifiedHeatmapModeChange ? (
            <button
              type="button"
              className={`toolbar__cluster toolbar__cluster--heat${verifiedHeatmapMode ? " is-active" : ""}`}
              title="Теплова карта верифікованих постів (епіцентри хвороб)"
              aria-pressed={verifiedHeatmapMode}
              onClick={() => onVerifiedHeatmapModeChange(!verifiedHeatmapMode)}
            >
              Heatmap
            </button>
          ) : null}
          {onToggleFeed ? (
            <button
              type="button"
              className={`toolbar__segment-btn toolbar__feed-btn${feedOpen ? " is-active" : ""}`}
              onClick={onToggleFeed}
              aria-pressed={!!feedOpen}
              title="Стрічка звітів (Geo-Feed)"
            >
              <span className="toolbar__feed-icon" aria-hidden>
                ☰
              </span>
              Стрічка
            </button>
          ) : null}
        </div>
      ) : null}

      <div className="toolbar__group">
        {!loggedIn ? (
          <>
            <label>
              Email
              <input
                type="text"
                autoComplete="username"
                value={email ?? ""}
                onChange={(e) => onEmailChange?.(e.target.value)}
              />
            </label>
            <label>
              Пароль
              <input
                type="password"
                autoComplete="current-password"
                value={password ?? ""}
                onChange={(e) => onPasswordChange?.(e.target.value)}
              />
            </label>
            <button type="button" className="btn btn--primary" onClick={() => onLogin?.()}>
              Увійти
            </button>
          </>
        ) : (
          <>
            {onOpenProfile ? (
              <button type="button" className="btn btn--ghost" onClick={onOpenProfile}>
                Мій профіль
              </button>
            ) : null}
            <button type="button" className="btn btn--danger" onClick={onLogout}>
              Вийти
            </button>
            <button
              type="button"
              className={`btn btn--accent${fieldDrawMode ? " active" : ""}`}
              onClick={onToggleFieldMode}
            >
              {fieldDrawMode ? "Режим поля ✓" : "Створити поле"}
            </button>
            {fieldDrawMode ? (
              <>
                <button type="button" className="btn btn--ghost" disabled={!canUndoField} onClick={onUndoFieldPoint}>
                  Скасувати точку
                </button>
                <button type="button" className="btn btn--primary" onClick={onFinishFieldPolygon}>
                  Завершити полігон
                </button>
                <button type="button" className="btn btn--ghost" onClick={onCancelFieldDraw}>
                  Скасувати
                </button>
              </>
            ) : null}
          </>
        )}
      </div>

      <div className={`toolbar__status${statusError ? " toolbar__status--error" : ""}`}>{status}</div>
    </header>
  );
}
