import inject from "@rollup/plugin-inject";
import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

/**
 * Ціль User.API для dev/preview proxy. За замовчуванням як у docker-compose (8080).
 * Якщо запускаєте лише `dotnet run` з launchSettings «http» (5190), задайте перед `npm run dev`:
 *   set AGROSCOUT_USER_API_PROXY=http://localhost:5190
 */
const userApiProxyTarget =
  process.env.AGROSCOUT_USER_API_PROXY?.trim() || "http://localhost:8080";

/** Спільний проксі для `vite` і `vite preview` (інакше preview дає 404 на /user-api тощо). */
const devApiProxy = {
  "/user-api": {
    target: userApiProxyTarget,
    changeOrigin: true,
    ws: true,
    rewrite: (path: string) => path.replace(/^\/user-api/, ""),
  },
  "/post-api": {
    target: "http://localhost:8081",
    changeOrigin: true,
    ws: true,
    rewrite: (path: string) => path.replace(/^\/post-api/, ""),
  },
  "/geo-api": {
    target: "http://localhost:8082",
    changeOrigin: true,
    ws: true,
    rewrite: (path: string) => path.replace(/^\/geo-api/, ""),
  },
  "/ai-api": {
    target: "http://localhost:8083",
    changeOrigin: true,
    ws: false,
    rewrite: (path: string) => path.replace(/^\/ai-api/, ""),
  },
} as const;

/** У dev/preview браузер ходить на /user-api, /post-api, /geo-api — без CORS до localhost:808x */
export default defineConfig({
  plugins: [
    /**
     * Inject має бути перед react: інакше pre-bundle deps може обійти трансформацію.
     * leaflet.markercluster / leaflet.heat — UMD з «голим» `L` у strict-функції.
     */
    inject({
      L: ["leaflet", "default"],
      // Будь-який шлях (dev: node_modules, .vite/deps, prod: chunk)
      include: [/leaflet\.markercluster/i, /leaflet\.heat/i],
    }),
    react(),
  ],
  /** Pre-bundle через esbuild без rollup inject → ReferenceError: L is not defined у dev. */
  optimizeDeps: {
    exclude: ["leaflet.markercluster", "leaflet.heat"],
  },
  resolve: {
    dedupe: ["leaflet"],
  },
  server: {
    port: 5173,
    open: true,
    proxy: { ...devApiProxy },
  },
  preview: {
    port: 4173,
    proxy: { ...devApiProxy },
  },
});
