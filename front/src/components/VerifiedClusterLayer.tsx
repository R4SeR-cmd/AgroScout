import { useEffect, useRef } from "react";
import L from "leaflet";
import { useMap } from "react-leaflet";
import type { PostDto } from "../types";
import { resolvePostMediaUrl } from "../api";

type Props = {
  posts: PostDto[];
  postApi: string;
  onPostSelect?: (post: PostDto) => void;
};

function markerIcon() {
  return L.divIcon({
    className: "agro-marker-wrap",
    html: '<div class="agro-marker agro-marker--gold"></div>',
    iconSize: [22, 22],
    iconAnchor: [11, 22],
  });
}

export function VerifiedClusterLayer({ posts, postApi, onPostSelect }: Props) {
  const map = useMap();
  const groupRef = useRef<L.MarkerClusterGroup | null>(null);

  useEffect(() => {
    const mk = L.markerClusterGroup;
    if (typeof mk !== "function") {
      console.warn(
        "[AgroScout] leaflet.markercluster не підключено (немає L.markerClusterGroup). Перезапусти `npm run dev` (очисти кеш: видали front/node_modules/.vite)."
      );
      return;
    }
    const g = mk({
      maxClusterRadius: 55,
      spiderfyOnMaxZoom: true,
      showCoverageOnHover: false,
    });
    groupRef.current = g;
    map.addLayer(g);
    return () => {
      map.removeLayer(g);
      groupRef.current = null;
    };
  }, [map]);

  useEffect(() => {
    const g = groupRef.current;
    if (!g) return;
    g.clearLayers();
    for (const p of posts) {
      const m = L.marker([p.latitude, p.longitude], { icon: markerIcon() });
      const img = p.imageUrl ? resolvePostMediaUrl(postApi, p.imageUrl) : "";
      m.bindPopup(
        `<div class="agro-cluster-popup"><strong>${escapeHtml(p.description)}</strong>` +
          (img ? `<img class="agro-cluster-popup__img" src="${escapeHtml(img)}" alt="" />` : "") +
          `</div>`
      );
      if (onPostSelect) {
        m.on("click", () => onPostSelect(p));
      }
      g.addLayer(m);
    }
  }, [posts, postApi, onPostSelect]);

  return null;
}

function escapeHtml(s: string) {
  return s
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/"/g, "&quot;")
    .replace(/'/g, "&#39;");
}
