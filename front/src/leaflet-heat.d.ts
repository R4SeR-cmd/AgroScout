declare module "leaflet.heat" {
  import * as L from "leaflet";

  export interface HeatLayerOptions {
    minOpacity?: number;
    maxZoom?: number;
    max?: number;
    radius?: number;
    blur?: number;
    gradient?: Record<number, string>;
  }

  export interface HeatLayer extends L.Layer {
    setOptions(options: HeatLayerOptions): this;
    addLatLng(latlng: L.LatLngExpression): this;
    setLatLngs(latlngs: L.LatLngExpression[] | Array<[number, number, number?]>): this;
    redraw(): this;
  }
}

declare module "leaflet" {
  function heatLayer(
    latlngs: Array<[number, number] | [number, number, number]>,
    options?: import("leaflet.heat").HeatLayerOptions
  ): import("leaflet.heat").HeatLayer;
}
