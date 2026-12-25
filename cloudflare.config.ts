// The Worker that serves dist/. No package.json brings cf here (npx runs it), so this does not import cf/config.
export default {
  worker: {
    name: "aba-games-unofficial-ports",
    compatibilityDate: "2026-09-22",
    workersDev: true,
    previewUrls: true,
  },
};
