import { useEffect, useRef } from "react";
import { useMap } from "react-leaflet";
import { distanceMeters } from "../mapMath";

type Props = {
  /** Якщо false — слухач не активний. */
  active: boolean;
  debounceMs: number;
  /** Не викликати колбек, якщо центр змістився менше ніж на стільки метрів від останнього успішного запиту. */
  minMoveMeters: number;
  onStableCenter: (lat: number, lng: number) => void;
};

/**
 * Після події moveend карти чекає debounceMs, потім перевіряє мінімальний зсув центру.
 * При першому монтуванні (active=true) одразу віддає поточний центр.
 */
export function MapMoveDebounced({ active, debounceMs, minMoveMeters, onStableCenter }: Props) {
  const map = useMap();
  const lastSent = useRef<{ lat: number; lng: number } | null>(null);
  const onStableCenterRef = useRef(onStableCenter);
  onStableCenterRef.current = onStableCenter;

  useEffect(() => {
    if (!active) {
      lastSent.current = null;
      return;
    }

    let debounceTimer: ReturnType<typeof setTimeout> | undefined;

    const emitIfMovedEnough = (lat: number, lng: number) => {
      const prev = lastSent.current;
      if (prev && distanceMeters(prev, { lat, lng }) < minMoveMeters) return;
      lastSent.current = { lat, lng };
      onStableCenterRef.current(lat, lng);
    };

    const c0 = map.getCenter();
    emitIfMovedEnough(c0.lat, c0.lng);

    const onMoveEnd = () => {
      if (debounceTimer) clearTimeout(debounceTimer);
      debounceTimer = setTimeout(() => {
        const c = map.getCenter();
        emitIfMovedEnough(c.lat, c.lng);
      }, debounceMs);
    };

    map.on("moveend", onMoveEnd);
    return () => {
      map.off("moveend", onMoveEnd);
      if (debounceTimer) clearTimeout(debounceTimer);
    };
  }, [active, map, debounceMs, minMoveMeters]);

  return null;
}
