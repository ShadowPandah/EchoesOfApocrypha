# Echoes of Apocrypha

**Keep a weather overhaul's visuals and restore USSEP's silence on one Apocrypha weather.** This AI-generated Synthesis patcher removes a specific unwanted sound entry when a later weather override has brought it back. If the winning weather already has an empty sound list, it does nothing.

## Requirements and scope

Use Skyrim Special Edition with Dragonborn and an enabled Unofficial Skyrim Special Edition Patch. The reference donor was USSEP 4.3.6c. The code checks that the installed donor explicitly empties the target weather's sound list and leaves the neighboring weather without a USSEP override. No particular weather overhaul is required. [Unofficial Skyrim Special Edition Patch](https://www.nexusmods.com/skyrimspecialedition/mods/266)

The target is WTHR `034CFB:Dragonborn.esm`. Only a single default-type entry pointing to `0FB625:Dragonborn.esm` qualifies for removal. The neighboring weather `01DFF5:Dragonborn.esm` is checked before an edit and stays untouched. A different or additional sound stops the run. The patcher also stops if a plugin supplies a sound descriptor for the formerly unresolved reference. The generated override preserves the winning colors, fog, clouds, sky textures, transitions and other weather fields.

## Use

1. In xEdit inspect the two weather records. If the winning target already has the empty list, your current setup already contains the correction.
2. Add this repository by URL to a Skyrim SE Synthesis group and select `EchoesOfApocrypha/EchoesOfApocrypha.csproj`, or open `EchoesOfApocrypha.sln` in a local checkout. Its historical registry classification is **Exclude**, so use the direct Git URL. Place it after patchers that edit these weathers.
3. Run on a staging profile and inspect the resulting WTHR in xEdit. Check audio and weather visuals in Apocrypha in your own setup. Rebuilding a group twice should leave the same selected field value.

## Build and verification

With the .NET 9 SDK, run `dotnet build EchoesOfApocrypha.sln -c Release`. The project pins Synthesis 0.35.5 and Mutagen Skyrim 0.53.1. The Release build and help command passed. An isolated weather fixture confirmed removal of the known entry, preservation of the visual winner, a second pass without extra records, and rejection of competing sounds and a resolved descriptor. This version uses the enabled load order and the current group. An in-game audio result has not been verified.

## Contributors

- [ShadowPandah](https://github.com/ShadowPandah) chose the compatibility goals and maintains this project.
- [OpenAI Codex](https://github.com/codex) contributed the AI-generated implementation, documentation and checks.

The linked mods and upstream tools belong to their respective authors.
