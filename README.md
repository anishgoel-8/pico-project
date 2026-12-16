# Mise — AI kitchen copilot

Mise turns the ingredients in your kitchen into a guided cooking experience. Scan what you have, choose a recipe, and follow spatially-inspired step cards designed to stay visible while your hands are busy.

## Run locally

```bash
npm install
npm run dev
```

Set `GEMINI_API_KEY` in your environment to enable AI ingredient recognition and recipe generation through the serverless `/api/assistant` endpoint. Without a key, the app remains usable in demo mode with editable ingredient detection and curated recipes.

## Deploy

Deploy to Vercel. Add `GEMINI_API_KEY` as an environment variable for live AI. The `/api/assistant` serverless function uses the Gemini REST API; the key never reaches the browser.

## Prototype note

The spatial cooking HUD is a web-based AR-style preview. Actual world-locked holograms require a supported glasses runtime/SDK and device permissions; this prototype demonstrates the interaction and layout without claiming device-level anchoring.