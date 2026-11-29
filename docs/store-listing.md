# Golden Mend: Google Play listing

Everything to paste into Play Console. Graphics are in `Store/` (regenerate with `python Tools/Store/make_store_art.py` after `Golden Mend > Capture Screen Screenshots`).

## Main store listing

**App name** (30 max, 28 used)
Golden Mend: Kintsugi Puzzle

**Short description** (80 max, 74 used)
Mend broken pottery with gold. A calm, clever puzzle of shards and seams.

**Full description** (4,000 max)

Golden Mend is a calm puzzle game inspired by kintsugi, the Japanese art of repairing broken pottery with gold.

Every level is a broken vessel glazed with a famous painting: Hokusai's Great Wave, van Gogh's Irises, Monet's Water Lilies and more. Tap the shards, find where each one belongs, and watch gold seams join the pieces back together until the picture is whole again.

HOW TO PLAY
• Tap any shard with a clear path to the top of the rack.
• A shard that touches the repaired area locks in with a gold seam.
• Others wait on your five-slot workbench and fly home as soon as a neighbour lands.
• Fill every gap to restore the vessel. Fill the workbench and you start again.

WHY YOU'LL LOVE IT
• 60 hand-made vessels, each one checked to be solvable, with cracked shards and locked slots as you progress.
• Real public-domain masterpieces from the Art Institute of Chicago and The Met.
• Relaxing to play, satisfying to master: earn up to three stars by keeping your workbench clear.
• Hard and Very Hard vessels for when you want a real challenge, marked before you start.
• Build your own museum of restored pieces and replay any of them.
• Helpful hints and boosters when you're stuck, never required.
• Plays offline, one-handed, in short sessions.

New vessels are on the way.

**App category:** Game › Puzzle
**Tags (pick up to 5):** Puzzle, Casual, Relaxing, Brain games, Single player
**Contact email:** your public support email (also goes in the privacy policy)
**Privacy policy URL:** https://muhammadsaqibshoaib.github.io/GoldenMend/privacy-policy.html (after GitHub Pages is turned on for the `docs/` folder)

## Graphics

| Asset | File | Play requirement |
|---|---|---|
| App icon | `Store/icon-512.png` | 512 × 512 PNG |
| Feature graphic | `Store/feature-graphic.png` | 1024 × 500 PNG/JPG |
| Phone screenshots | `Store/phone-1.png` … `phone-5.png` | 2–8 images, 16:9, 1080 × 1920 |

## App content answers

**Ads:** Yes, the app contains ads.

**Target audience:** 13 and over (not designed for children). Do not opt into the Families program.

**Content rating questionnaire:** Category "Game". No violence, fear, sexuality, gambling, drugs, crude humour or user interaction. Ads are present. Expected rating: Everyone / PEGI 3.

**In-app purchases:** None yet. Update the listing when Remove Ads or coin packs ship.

### Data safety

Data is **collected** and some is **shared**. All of it is **encrypted in transit**. Users **can request deletion** (by email). No account is required.

| Data type | Collected | Shared | Purpose | Optional? |
|---|---|---|---|---|
| Device or other IDs (advertising ID, app set ID, install ID) | Yes | Yes, with ad networks | Analytics, Advertising or marketing, Fraud prevention | Required |
| App interactions (levels played, boosters, ads watched) | Yes | No | Analytics | Required |
| Approximate location (country derived from IP by the SDKs) | Yes | Yes, with ad networks | Analytics, Advertising | Required |
| Diagnostics (device model, OS version, app version) | Yes | Yes, with ad networks | Analytics, Advertising | Required |

Source of truth for these answers: the GameAnalytics and Unity LevelPlay/Unity Ads Data safety guides. Check them again before submitting, because SDK updates can change what is collected.

## Release checklist

1. Create the upload keystore (outside the repository) and set `GM_KEYSTORE`, `GM_KEYSTORE_PASS`, `GM_KEY_ALIAS`.
2. Build: `Golden Mend > Build Release AAB (Google Play)` → `Builds/Android/GoldenMend.aab`.
3. Play Console: create the app, enable Play App Signing, upload the AAB to **Closed testing**.
4. Add at least 12 testers and keep the test running for 14 days (required for new personal developer accounts).
5. Fill in the store listing, app content and Data safety sections above.
6. After the 14 days, apply for production access.
