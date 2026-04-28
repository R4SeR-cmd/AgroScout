import { useEffect, useRef } from "react";
import L from "leaflet";
import { useMap } from "react-leaflet";
import type { PostDto } from "../types";
import type { HeatLayer } from "leaflet.heat";

type Props = {
  posts: PostDto[];
};

/**
 * Теплова карта верифікованих постів. Інтенсивність точки пропорційна
 * до trustScore (0..1), щоб епіцентри епідемій світилися яскравіше.
 */
export function VerifiedHeatLayer({ posts }: Props) {
  const map = useMap();
  const layerRef = useRef<HeatLayer | null>(null);

  useEffect(() => {
    const heat = L.heatLayer;
    if (typeof heat !== "function") {
      console.warn(
        "[AgroScout] leaflet.heat не підключено (немає L.heatLayer). Перезапусти `npm run dev` (видали front/node_modules/.vite)."
      );
      return;
    }
    const layer = heat([], {
      radius: 32,
      blur: 22,
      minOpacity: 0.35,
      maxZoom: 17,
      gradient: {
        0.2: "#0ea5e9",
        0.4: "#22c55e",
        0.6: "#facc15",
        0.8: "#f97316",
        1.0: "#ef4444",
      },
    });
    layer.addTo(map);
    layerRef.current = layer;
    return () => {
      layer.remove();
      layerRef.current = null;
    };
  }, [map]);

  useEffect(() => {
    const layer = layerRef.current;
    if (!layer) return;
    const withMap = layer as unknown as { _map?: L.Map | null };
    if (!withMap._map) return;
    const points: Array<[number, number, number]> = posts.map((p) => [
      p.latitude,
      p.longitude,
      Math.max(0.25, Math.min(1, (p.trustScore ?? 0) / 100)),
    ]);
    layer.setLatLngs(points);
    if (!(layer as unknown as { _map?: L.Map | null })._map) return;
    try {
      layer.redraw();
    } catch {
      /* шар уже знято з карти (Strict Mode / перемикання Heatmap) */
    }
  }, [posts, map]);

  return null;
}
