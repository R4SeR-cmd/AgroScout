import { useCallback, useMemo } from "react";
import L from "leaflet";
import type { LatLngExpression, LeafletMouseEvent } from "leaflet";
import {
  CircleMarker,
  MapContainer,
  Marker,
  Polygon,
  Polyline,
  Popup,
  TileLayer,
  useMapEvents,
} from "react-leaflet";
import type { FieldDto, PostDto, PostViewMode } from "../types";
import { fieldCoordsToLeafletLatLngs, resolvePostMediaUrl } from "../api";
import { MapMoveDebounced } from "./MapMoveDebounced";
import { VerifiedClusterLayer } from "./VerifiedClusterLayer";
import { VerifiedHeatLayer } from "./VerifiedHeatLayer";

type Props = {
  fieldDraft: { lat: number; lng: number }[];
  fieldDrawMode: boolean;
  posts: PostDto[];
  fields: FieldDto[];
  postViewMode: PostViewMode;
  selectedFieldId: string | null;
  selectedPostId: string | null;
  showVerifiedClusters: boolean;
  showVerifiedHeatmap: boolean;
  postApi: string;
  onMapClick: (lat: number, lng: number) => void;
  onPostSelect?: (post: PostDto) => void;
  onNearCenterStable?: (lat: number, lng: number) => void;
  onFieldPolygonClick?: (fieldId: string) => void;
  nearDebounceMs?: number;
  nearMinMoveMeters?: number;
};

function markerIcon(kind: "scout" | "verified" | "selected") {
  const cls =
    kind === "verified"
      ? "agro-marker agro-marker--gold"
      : kind === "selected"
        ? "agro-marker agro-marker--selected"
        : "agro-marker agro-marker--scout";
  return L.divIcon({
    className: "agro-marker-wrap",
    html: `<div class="${cls}"></div>`,
    iconSize: [22, 22],
    iconAnchor: [11, 22],
  });
}

const scoutIcon = markerIcon("scout");
const verifiedIcon = markerIcon("verified");
const selectedIcon = markerIcon("selected");

function MapClickLayer({ onClick }: { onClick: (lat: number, lng: number) => void }) {
  const handler = useCallback(
    (e: LeafletMouseEvent) => {
      onClick(e.latlng.lat, e.latlng.lng);
    },
    [onClick]
  );
  useMapEvents({ click: handler });
  return null;
}

function escapeHtml(s: string) {
  return s
    .replace(/&/g, "&amp;")
    .replace(/</g, "&lt;")
    .replace(/"/g, "&quot;");
}

export function AgroMap({
  fieldDraft,
  fieldDrawMode,
  posts,
  fields,
  postViewMode,
  selectedFieldId,
  selectedPostId,
  showVerifiedClusters,
  showVerifiedHeatmap,
  postApi,
  onMapClick,
  onPostSelect,
  onNearCenterStable,
  onFieldPolygonClick,
  nearDebounceMs = 420,
  nearMinMoveMeters = 90,
}: Props) {
  const draftLine: LatLngExpression[] = fieldDraft.map((p) => [p.lat, p.lng]);

  const nearActive =
    postViewMode === "near" && !fieldDrawMode && typeof onNearCenterStable === "function";

  const { markersOnMap, verifiedForClusters, verifiedForHeat } = useMemo(() => {
    const verified = posts.filter((p) => p.isVerified);
    const unverified = posts.filter((p) => !p.isVerified);
    if (showVerifiedClusters) {
      return {
        markersOnMap: unverified,
        verifiedForClusters: verified,
        verifiedForHeat: showVerifiedHeatmap ? verified : ([] as PostDto[]),
      };
    }
    if (showVerifiedHeatmap) {
      return {
        markersOnMap: unverified,
        verifiedForClusters: [] as PostDto[],
        verifiedForHeat: verified,
      };
    }
    return {
      markersOnMap: posts,
      verifiedForClusters: [] as PostDto[],
      verifiedForHeat: [] as PostDto[],
    };
  }, [posts, showVerifiedClusters, showVerifiedHeatmap]);

  const pickIcon = (p: PostDto) => {
    if (selectedPostId === p.id) return selectedIcon;
    if (p.isVerified) return verifiedIcon;
    return scoutIcon;
  };

  return (
    <MapContainer
      center={[49.8397, 24.0297]}
      zoom={12}
      scrollWheelZoom
      style={{ height: "100%", width: "100%" }}
    >
      <TileLayer
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
        maxZoom={19}
      />

      {nearActive ? (
        <MapMoveDebounced
          active
          debounceMs={nearDebounceMs}
          minMoveMeters={nearMinMoveMeters}
          onStableCenter={onNearCenterStable!}
        />
      ) : null}

      <MapClickLayer onClick={onMapClick} />

      {showVerifiedClusters ? (
        <VerifiedClusterLayer posts={verifiedForClusters} postApi={postApi} onPostSelect={onPostSelect} />
      ) : null}

      {showVerifiedHeatmap ? <VerifiedHeatLayer posts={verifiedForHeat} /> : null}

      {markersOnMap.map((p) => {
        const img = p.imageUrl ? resolvePostMediaUrl(postApi, p.imageUrl) : "";
        return (
          <Marker
            key={p.id}
            position={[p.latitude, p.longitude]}
            icon={pickIcon(p)}
            eventHandlers={{
              click: () => onPostSelect?.(p),
            }}
          >
            <Popup>
              <strong>{escapeHtml(p.description)}</strong>
              {p.isVerified ? (
                <p className="popup-verified">Verified · довіра {p.trustScore}</p>
              ) : null}
              {img ? (
                <img
                  className="post-popup__img"
                  src={img}
                  alt=""
                  onError={(e) => {
                    (e.target as HTMLImageElement).style.display = "none";
                  }}
                />
              ) : null}
            </Popup>
          </Marker>
        );
      })}

      {fields.map((f) => {
        const latlngs = fieldCoordsToLeafletLatLngs(f.coordinates);
        if (latlngs.length < 2) return null;
        const selected = f.id === selectedFieldId;
        return (
          <Polygon
            key={f.id}
            positions={latlngs}
            bubblingMouseEvents={false}
            pathOptions={{
              color: selected ? "#f59e0b" : "#3b82f6",
              weight: selected ? 3 : 2,
              fillColor: selected ? "#fbbf24" : "#60a5fa",
              fillOpacity: selected ? 0.35 : 0.22,
            }}
            eventHandlers={{
              click: (e) => {
                e.originalEvent?.stopPropagation?.();
                const { lat, lng } = e.latlng;
                // bubblingMouseEvents=false: клік не доходить до карти — явно викликаємо onMapClick,
                // коли треба новий пост / вершина полігону (не режим «По полю»).
                if (fieldDrawMode) {
                  onMapClick(lat, lng);
                  return;
                }
                if (postViewMode === "field" && onFieldPolygonClick) {
                  onFieldPolygonClick(f.id);
                  return;
                }
                onMapClick(lat, lng);
              },
            }}
          >
            <Popup>
              <strong>{escapeHtml(f.name)}</strong>
              {postViewMode === "field" ? (
                <p className="polygon-popup__hint">Клік — показати пости в полі</p>
              ) : null}
            </Popup>
          </Polygon>
        );
      })}

      {fieldDraft.map((pt, i) => (
        <CircleMarker
          key={i}
          center={[pt.lat, pt.lng]}
          radius={6}
          pathOptions={{ color: "#16a34a", fillColor: "#22c55e", fillOpacity: 1, weight: 2 }}
        />
      ))}
      {fieldDraft.length >= 2 ? (
        <Polyline positions={draftLine} pathOptions={{ color: "#22c55e", weight: 2, dashArray: "6 6" }} />
      ) : null}
    </MapContainer>
  );
}
