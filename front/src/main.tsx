import React from "react";
import ReactDOM from "react-dom/client";
import "leaflet/dist/leaflet.css";
import "leaflet.markercluster/dist/MarkerCluster.css";
import "leaflet.markercluster/dist/MarkerCluster.Default.css";
import L from "leaflet";
import { fixLeafletDefaultIcons } from "./leaflet-icons";
import "./index.css";

fixLeafletDefaultIcons();

/** UMD-плагіни leaflet.markercluster / leaflet.heat очікують глобальний `L` до виконання. */
const g = globalThis as typeof globalThis & { L?: typeof L };
const prevL = g.L;
g.L = L;

void Promise.all([import("leaflet.markercluster"), import("leaflet.heat")])
  .then(() => import("./App"))
  .then(({ default: App }) => {
    if (prevL === undefined) delete g.L;
    else g.L = prevL;

    ReactDOM.createRoot(document.getElementById("root")!).render(
      <React.StrictMode>
        <App />
      </React.StrictMode>
    );
  })
  .catch((err) => {
    console.error(err);
    if (prevL === undefined) delete g.L;
    else g.L = prevL;
  });
