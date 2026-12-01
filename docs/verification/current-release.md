# Current release

- Status — Local package verified.
- Package — ProductionBottlenecks 0.2.11
- Game — Super Fantasy Kingdom 0.8.071
- ZIP filename — ProductionBottlenecks-0.2.11.zip
- ZIP SHA-256 — cdcd8f22318e0a6cf7aa23d7f4303cc6a6017509b8631e2d3696263f1011012b
- DLL SHA-256 — 3d1fa2923b7e29c4d4bf52c9193981a6b6dd0e956d4bbee56ed5bf372048d578
- Verified on — 2026-12-01
- Evidence scope — Installed game checks, package verification and managed-code equivalence with the live-tested candidate.

## Build and package inputs

- [Build project](../../ProductionBottlenecks.csproj), [package recipe](../../package.py), [manifest](../../thunderstore/manifest.json), [player guide](../../thunderstore/README.md), and [icon](../../thunderstore/icon.png).
- Source revision f9d23df9207e117d1a1b1f4874992be6eaad4b41. The package was built from an isolated clean revision against Steam build 27039786 and the BepInEx 5 loader.

## Verification

- Checked manifest, plugin name and version, archive member inventory, icon, README and license bytes.
- Compared the release DLL with the candidate. Managed signatures, method bodies, exception handlers, dependency references, and embedded resources matched after allowing for version metadata.
- The prior-version DLL loaded in the combined Human and Undead gameplay and Continue checks.
