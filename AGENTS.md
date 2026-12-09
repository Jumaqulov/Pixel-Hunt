# PixelHunt Agent Rules

## Mandatory Version Bump on Every Fix or Update

Whenever you make **any** code fix, bug fix, UI/UX adjustment, visual/art update, gameplay change, or feature addition in this project, you **MUST** increment the project version as part of that same task before finishing:

1. **Choose Semantic Version (`MAJOR.MINOR.PATCH`)**:
   - **Patch (`X.Y.Z` → `X.Y.(Z+1)`)**: Bug fixes, UI/UX polish, layout/color/icon tweaks, text or asset adjustments.
   - **Minor (`X.Y.Z` → `X.(Y+1).0`)**: New features, new levels, new game mechanics, or SDK/platform integrations.
   - **Major (`X.Y.Z` → `(X+1).0.0`)**: Complete visual/architectural overhauls or breaking save/economy changes.
2. **Update All Version Files in Sync**:
   - `Unity3D/ProjectSettings/ProjectSettings.asset`: Update `bundleVersion: <new_version>` and increment `AndroidBundleVersionCode` by `+1`.
   - `README.md`: Update `# PixelHunt <new_version>` and the current release summary note.
   - `Builds/PixelHunt-QA.md`: Update `# PixelHunt <new_version>`, `productVersion: "<new_version>"`, manifest label, change summary, and exact ZIP byte size.
3. **Rebuild & Repackage When Exporting WebGL**:
   - Run `MosaicBurrow.Editor.BurrowBuild.Web` and `Tools/package_pixelhunt.py` (verified with `Tools/package_pixelhunt.py --check`) so `Builds/PixelHunt-Web/index.html` (`productVersion`), `Builds/PixelHunt-Web.zip`, and `Builds/PixelHunt-manifest.json` match `<new_version>`.
