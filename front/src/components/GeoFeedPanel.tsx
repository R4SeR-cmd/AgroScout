import { useMemo, useState } from "react";
import type { PostDto } from "../types";
import { resolvePostMediaUrl } from "../api";

type FeedFilter = "all" | "verified" | "pending";

type Props = {
  open: boolean;
  posts: PostDto[];
  postApi: string;
  selectedPostId: string | null;
  onSelect: (post: PostDto) => void;
  onClose: () => void;
};

function relativeTime(iso: string): string {
  const t = Date.parse(iso);
  if (!Number.isFinite(t)) return "";
  const diff = Date.now() - t;
  const s = Math.max(1, Math.floor(diff / 1000));
  if (s < 60) return `${s} с тому`;
  const m = Math.floor(s / 60);
  if (m < 60) return `${m} хв тому`;
  const h = Math.floor(m / 60);
  if (h < 24) return `${h} год тому`;
  const d = Math.floor(h / 24);
  if (d < 7) return `${d} д тому`;
  return new Date(t).toLocaleDateString();
}

export function GeoFeedPanel({ open, posts, postApi, selectedPostId, onSelect, onClose }: Props) {
  const [filter, setFilter] = useState<FeedFilter>("all");
  const [query, setQuery] = useState("");

  const { verifiedCount, pendingCount, filtered } = useMemo(() => {
    let verified = 0;
    let pending = 0;
    for (const p of posts) {
      if (p.isVerified) verified++;
      else pending++;
    }
    const q = query.trim().toLowerCase();
    const byFilter = posts.filter((p) => {
      if (filter === "verified" && !p.isVerified) return false;
      if (filter === "pending" && p.isVerified) return false;
      if (q && !p.description.toLowerCase().includes(q)) return false;
      return true;
    });
    byFilter.sort((a, b) => b.createdAt.localeCompare(a.createdAt));
    return { verifiedCount: verified, pendingCount: pending, filtered: byFilter };
  }, [posts, filter, query]);

  if (!open) return null;

  return (
    <aside className="geo-feed" aria-label="Геосоціальна стрічка">
      <div className="geo-feed__head">
        <div className="geo-feed__head-text">
          <p className="geo-feed__kicker">Geo-Feed</p>
          <h2 className="geo-feed__title">Стрічка звітів</h2>
        </div>
        <button
          type="button"
          className="btn btn--icon btn--ghost"
          aria-label="Згорнути стрічку"
          onClick={onClose}
        >
          <span aria-hidden>×</span>
        </button>
      </div>

      <div className="geo-feed__stats">
        <div className="geo-feed__stat">
          <span className="geo-feed__stat-num">{posts.length}</span>
          <span className="geo-feed__stat-label">Усього</span>
        </div>
        <div className="geo-feed__stat geo-feed__stat--ok">
          <span className="geo-feed__stat-num">{verifiedCount}</span>
          <span className="geo-feed__stat-label">Verified</span>
        </div>
        <div className="geo-feed__stat geo-feed__stat--warn">
          <span className="geo-feed__stat-num">{pendingCount}</span>
          <span className="geo-feed__stat-label">На перевірці</span>
        </div>
      </div>

      <div className="geo-feed__controls">
        <input
          className="geo-feed__search"
          type="search"
          placeholder="Пошук за описом…"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          aria-label="Пошук у стрічці"
        />
        <div className="geo-feed__filter" role="tablist">
          <button
            type="button"
            role="tab"
            className={`geo-feed__filter-btn${filter === "all" ? " is-active" : ""}`}
            onClick={() => setFilter("all")}
          >
            Усі
          </button>
          <button
            type="button"
            role="tab"
            className={`geo-feed__filter-btn${filter === "verified" ? " is-active" : ""}`}
            onClick={() => setFilter("verified")}
          >
            Verified
          </button>
          <button
            type="button"
            role="tab"
            className={`geo-feed__filter-btn${filter === "pending" ? " is-active" : ""}`}
            onClick={() => setFilter("pending")}
          >
            На перевірці
          </button>
        </div>
      </div>

      <div className="geo-feed__list" role="list">
        {filtered.length === 0 ? (
          <div className="geo-feed__empty">
            <p>Поки немає звітів для відображення.</p>
            <p className="geo-feed__empty-hint">Клікніть по карті, щоб створити перший пост.</p>
          </div>
        ) : (
          filtered.map((p) => {
            const img = p.imageUrl ? resolvePostMediaUrl(postApi, p.imageUrl) : "";
            const selected = p.id === selectedPostId;
            return (
              <button
                key={p.id}
                type="button"
                role="listitem"
                className={`geo-feed__card${selected ? " is-selected" : ""}${p.isVerified ? " is-verified" : ""}`}
                onClick={() => onSelect(p)}
              >
                {img ? (
                  <div className="geo-feed__thumb">
                    <img
                      src={img}
                      alt=""
                      loading="lazy"
                      onError={(e) => {
                        (e.target as HTMLImageElement).style.display = "none";
                      }}
                    />
                  </div>
                ) : (
                  <div className="geo-feed__thumb geo-feed__thumb--placeholder" aria-hidden>
                    <span>📷</span>
                  </div>
                )}
                <div className="geo-feed__body">
                  <div className="geo-feed__row">
                    <span className={`geo-feed__badge${p.isVerified ? " geo-feed__badge--ok" : ""}`}>
                      {p.isVerified ? "Verified" : "На перевірці"}
                    </span>
                    <span className="geo-feed__time">{relativeTime(p.createdAt)}</span>
                  </div>
                  <p className="geo-feed__desc">{p.description}</p>
                  <div className="geo-feed__meta">
                    <span className="geo-feed__coord" title="GPS">
                      {p.latitude.toFixed(3)}, {p.longitude.toFixed(3)}
                    </span>
                    <span
                      className="geo-feed__trust"
                      title={`Експерти: ${p.expertConfirmationCount} / 3`}
                    >
                      <span
                        className="geo-feed__trust-fill"
                        style={{ width: `${Math.min(100, Math.max(0, p.trustScore))}%` }}
                      />
                    </span>
                  </div>
                </div>
              </button>
            );
          })
        )}
      </div>
    </aside>
  );
}
