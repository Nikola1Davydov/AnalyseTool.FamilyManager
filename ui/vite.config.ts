import { defineConfig } from "vite";
import tailwindcss from "@tailwindcss/vite";
import vue from "@vitejs/plugin-vue";
import { fileURLToPath } from "node:url";

const path = (relative: string) => fileURLToPath(new URL(relative, import.meta.url));

// One app, two buttons: `vite build --mode manager` and `--mode palette`. Each page goes into the folder of its
// button, because a page can only load files of its own button folder.
const buttons: Record<string, string> = {
  manager: "../Families.tab/Manage.panel/Manager.pushbutton/dist",
  palette: "../Families.tab/Manage.panel/Palette.pushbutton/dist",
};

export default defineConfig(({ command, mode }) => {
  if (command === "build" && !(mode in buttons)) throw new Error("Build with --mode manager or --mode palette (npm run build does both).");
  return {
    // REQUIRED: the page loads from a virtual host, so asset paths must be relative
    base: "./",
    plugins: [vue(), tailwindcss()],
    resolve: { alias: { "@": path("./src") } },
    build: {
      outDir: path(buttons[mode] ?? "./dist"),
      emptyOutDir: true,
      // three.js alone is past the default warning limit; the files come from disk, not over a network
      chunkSizeWarningLimit: 1500,
      rollupOptions: { input: path(`./${mode}.html`) },
    },
  };
});
