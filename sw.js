// Service Worker for DevOps 2027 Android PWA (offline caching + fresh progress sync)
const CACHE_NAME = "devops2027-pwa-v1";
const CORE_ASSETS = [
  "./mobile.html",
  "./manifest.webmanifest",
  "./favicon.svg",
  "./icons/icon-192.png",
  "./icons/icon-512.png",
  "./viewer.html",
  "./data/week-notes.js",
  "./data/yt-resources.js",
  "./data/q-cloud-foundations.js",
  "./data/q-cicd-iac.js",
  "./data/q-containers-sec.js",
  "./data/q-obs-ai.js",
  "./data/progress-sync.js"
];

self.addEventListener("install", (event) => {
  event.waitUntil(
    caches.open(CACHE_NAME).then((cache) => cache.addAll(CORE_ASSETS)).then(() => self.skipWaiting())
  );
});

self.addEventListener("activate", (event) => {
  event.waitUntil(
    caches.keys()
      .then((keys) => Promise.all(keys.filter((k) => k !== CACHE_NAME).map((k) => caches.delete(k))))
      .then(() => self.clients.claim())
  );
});

self.addEventListener("fetch", (event) => {
  const req = event.request;
  if (req.method !== "GET") return;
  const url = new URL(req.url);

  // Never cache GitHub REST API calls (2-way sync needs live SHA & data!)
  if (url.hostname === "api.github.com") return;

  // Only cache same-origin requests
  if (url.origin !== self.location.origin) return;

  // Network-first for progress.json, HTML, Markdown & data JS so updates stay fresh
  const isDynamic =
    url.pathname.endsWith(".json") ||
    url.pathname.endsWith(".html") ||
    url.pathname.endsWith(".md") ||
    url.pathname.endsWith(".js");

  if (isDynamic) {
    event.respondWith(
      fetch(req)
        .then((res) => {
          if (res && res.status === 200) {
            const copy = res.clone();
            caches.open(CACHE_NAME).then((c) => c.put(req, copy));
          }
          return res;
        })
        .catch(() => caches.match(req))
    );
    return;
  }

  // Cache-first for icons, SVG, and diagram PNGs (super fast offline study!)
  event.respondWith(
    caches.match(req).then((hit) => {
      if (hit) return hit;
      return fetch(req).then((res) => {
        if (res && res.status === 200) {
          const copy = res.clone();
          caches.open(CACHE_NAME).then((c) => c.put(req, copy));
        }
        return res;
      });
    })
  );
});
