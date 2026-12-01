# Current release

- Status — Local package verified.
- Package — AmayaWithoutCooldown 0.1.6
- Game — Super Fantasy Kingdom 0.8.071
- ZIP filename — AmayaWithoutCooldown-0.1.6.zip
- ZIP SHA-256 — d4cf4bab1ba7e6c25a82cdfaaa8100f86bff6026335622dc9879536a4d7a8e5e
- DLL SHA-256 — 44da70a8e02d22385baed9a6237e4bf95a2cc16aaa8ea6e81a58440fdb73acac
- Verified on — 2026-12-01
- Evidence scope — Installed game checks, package verification and managed-code equivalence with the live-tested candidate.

## Build and package inputs

- [Build project](../../AmayaWithoutCooldown.csproj), [package recipe](../../package.py), [manifest](../../thunderstore/manifest.json), [player guide](../../thunderstore/README.md), and [icon](../../thunderstore/icon.png).
- Source revision 3d2942566315686376a7885e429d89e4e46c8da1. The package was built from an isolated clean revision against Steam build 27039786 and the BepInEx 5 loader.

## Verification

- Checked manifest, plugin name and version, archive member inventory, icon, README and license bytes.
- Compared the release DLL with the candidate. Managed signatures, method bodies, exception handlers, dependency references, and embedded resources matched after allowing for version metadata.
- The prior-version DLL loaded in the combined Human and Undead gameplay and Continue checks.
