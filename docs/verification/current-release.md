# Current release

- Status — Public release verified in Super Fantasy Kingdom → Mods. [Thunderstore 0.2.10](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ProductionBottlenecks/v/0.2.10/)
- Package — `ProductionBottlenecks 0.2.10`
- Game — Release build against Super Fantasy Kingdom `0.8.070`
- ZIP filename — `ProductionBottlenecks-0.2.10.zip`
- ZIP SHA-256 — `ad12e56eec1c8b124a839f754a3c674646659eeae14df97a4b69c254f0b76a0a`
- DLL SHA-256 — `bc12333d5a70810448c7ce180eac695a035af19592d080e9d89ebd2971757b27`
- Verified on — `2026-11-29`
- Source tag — `v0.2.10` at `4de3f941b2d32129ec52e27f4d735142edf1c82e`. [GitHub tag](https://github.com/GKJ-Super-Fantasy-Kingdom/production-bottlenecks/tree/v0.2.10)

## Build and package inputs

- C# project and checks. [ProductionBottlenecks.csproj](../../ProductionBottlenecks.csproj) · [checks](../../checks) · [tests](../../tests)
- Package manifest, icon, and recipe. [thunderstore/manifest.json](../../thunderstore/manifest.json) · [thunderstore/icon.png](../../thunderstore/icon.png) · [package.py](../../package.py)
- Packaged README source. [thunderstore/README.md](../../thunderstore/README.md)
- Approved screenshots. [docs/screenshots](../../docs/screenshots)
- Working source license. [LICENSE](../../LICENSE)
- Existing release and test receipts. [docs/store-listing-verification.md](../../docs/store-listing-verification.md)

## Verification

- The approved ZIP passed exact member, manifest, icon, README, license, changelog, and assembly metadata checks. Its DLL and portable PDB matched the nine mod source files in the release changeset.
- The Release build had zero warnings. The managed fixtures passed 100 checks, and the packaged DLL passed 43 UI and configuration checks against each of game builds `0.8.069` and `0.8.070`. The owner signed off on the candidate after testing it in their mod manager profile.
- The two approved screenshots show Blocked Buildings at 1× in Human and at 1.5× in Undead. Both are from mod `0.2.9` on game build `0.8.069` with virtual controller input. They illustrate the default layout and behavior in the 0.2.10 settings release.
- The exact-version public download matched the approved ZIP and tested DLL. The public icon matched `icon.png` byte for byte. [Public ZIP](https://thunderstore.io/package/download/GKJ/ProductionBottlenecks/0.2.10/)
- The live Details showed the new settings and defaults from the packaged README. Both pinned screenshots loaded at 1920 × 1080, and the four compatibility links pointed to their expected package pages.

## Previous public release

- Verified public version `0.2.9` in Super Fantasy Kingdom → Mods. [Thunderstore listing](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ProductionBottlenecks/)
- Source tag `v0.2.9` at `cf42d545b1efd6a02acd09527b71316f4b15086b`. [GitHub tag](https://github.com/GKJ-Super-Fantasy-Kingdom/production-bottlenecks/tree/v0.2.9)
- Exact public ZIP SHA-256 `23baa12610fe0290211f0ea05c95065bb63fe5f36a058521b36ab42807c60ead`.
- Packaged DLL SHA-256 `6f7e8c73c300c9c7e03b359222e938d6f2e25116cad1cd1c16960138726cd51b`.
- An isolated source rebuild matched the public DLL after normalizing build metadata. The ZIP hash identifies the distributed archive.
