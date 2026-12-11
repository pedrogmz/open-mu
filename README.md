# OpenMU Project

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Codacy Badge](https://app.codacy.com/project/badge/Grade/d0f57e29e7524dadb677561389256d8b)](https://app.codacy.com/gh/MUnique/OpenMU/dashboard?utm_source=gh&utm_medium=referral&utm_content=&utm_campaign=Badge_grade)
[![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/MUnique/OpenMU)
[![Discord chat](https://img.shields.io/discord/669595902750490698?logo=discord)](https://discord.gg/2u5Agkd)

| Platform       |Build Status          |
|----------------|----------------------|
| Linux          | [![Build Status](https://github.com/MUnique/OpenMU/actions/workflows/dotnetcore.yml/badge.svg?branch=master)](https://github.com/MUnique/OpenMU/actions/workflows/dotnetcore.yml) |
| Linux (Docker) | [![Docker Build Status](https://github.com/MUnique/OpenMU/actions/workflows/docker.yml/badge.svg?branch=master)](https://hub.docker.com/r/munique/openmu)  |

| NuGet Packages |   |
|----------------|---|
| MUnique.OpenMU.Network | [![NuGet Badge](https://img.shields.io/nuget/v/MUnique.OpenMU.Network)](https://www.nuget.org/packages/MUnique.OpenMU.Network/) |
| MUnique.OpenMU.Network.Packets | [![NuGet Badge](https://img.shields.io/nuget/v/MUnique.OpenMU.Network.Packets)](https://www.nuget.org/packages/MUnique.OpenMU.Network.Packets/) |

This project aims to create an easy to use, extendable and customizable server
for a MMORPG called "MU Online".
The server supports multiple versions of the game, but the main focus is
version of Season 6 Episode 3 using the ENG (english) protocol. Additionally,
the long-term focus is on the [open source client](https://github.com/sven-n/MuMain)
which supports a slightly extended network protocol.
However, parts of the software can also be suitable for the development of
other games, even for other kind of games.

The code is a complete rewrite from scratch - it's not based on pre-existing
projects, and it's also explicitly not based on decompiled server sources or
their countless derivates.

There also exists a [blog](https://munique.net) which may contain some valuable
information about this development.

## Current project state

This project is currently under development without any release.
You can try the current state by using the available docker image, see
[Run with Docker](docs-website/docs/getting-started/docker.md).

## Documentation

The documentation lives in the [docs-website](docs-website) folder and is built
as a website with [Docusaurus](https://docusaurus.io/). The links below point to
its sources, so they work on GitHub as well.

| | |
|---|---|
| [Getting started](docs-website/docs/getting-started/requirements.md) | Requirements, ports, running with Docker or from source, connecting a game client, test accounts |
| [Deployment](docs-website/docs/deployment/overview.md) | The deployment variants, HTTPS, start parameters and environment variables |
| [Admin panel](docs-website/docs/admin-panel/overview.md) | One page per screen of the server's user interface, plus task-oriented how-tos |
| [Server features](docs-website/docs/server-features/bots.md) | Features with their own configuration, e.g. the server-side AI bots |
| [Development](docs-website/docs/development/architecture.md) | Architecture, solution structure, the plugin system, contributing |
| [Reference](docs-website/docs/reference/ports.md) | Ports and the generated packet documentation |

The code-bound technical documentation stays next to the code: see [docs](docs)
for the packet descriptions and the game mechanics, and the `Readme.md` of the
individual projects under [src](src).

To run the website locally:

```bash
cd docs-website
npm install
npm start
```

## Development notes (KryonMU fork)

This checkout is the `pedrogmz/open-mu` fork; upstream is `MUnique/OpenMU`. Fork feature
work (the new classes) targets `main`; upstream OpenMU's own convention is `master`. The
cross-repo status lives in the workspace README
(`C:\Users\Poisson\Documents\KryonMU\README.md`).

### Issue and PR tracker

`gh` defaults to upstream. Always pass `--repo pedrogmz/open-mu` for this fork's issues and
PRs; never open them upstream.

### Building in Docker (no .NET SDK on PATH)

`dotnet` on `PATH` is runtime-only. OpenMU was built in the Docker image `openmu-devsdk`
(`mcr.microsoft.com/dotnet/sdk:10.0` + Node/npm + `dotnet-ef`), mounting the repo at
`/repo`, with the named volumes `openmu-nuget` and `openmu-npm`. Node is needed because the
packets project's pre-build generates docs with `npx`. (`mu-main`'s `build-wasm.ps1` also
puts an SDK at `C:\Users\Poisson\.local\dotnet` on `PATH`; it was not tried for OpenMU.)

- **Packet XML change:** build `src/Network/Packets` without `-p:ci=true` (regenerates
  code + docs).
- **Model change:** build `EntityFramework.DesignTime` without `ci` (runs the persistence
  generators; it may need a second run because generated files appear after `csc` globbed
  the sources), then `dotnet ef migrations add` and `dotnet ef dbcontext optimize` for
  `EntityDataContext`, `AccountContext` and `TradeContext` (see `CompiledModels/Readme.md`).
- Generated files come out LF; `git add` normalizes the line-ending-only ones away.
- `tests/MUnique.OpenMU.Tests` has ~612 failures on clean `main` in this container
  (`Mock<Account>` with null `Characters` in `UnlockCharacterAtLevelBase`); compare against
  a clean worktree instead of expecting green.

### New classes (server side)

- **Items** (PR 17, stacked on protocol PR 16).
- **Skills, books and initial skills** (PR 18, stacked on 17). S22 skill numbers ≤299 are
  kept; IK 2028–2032 → 288–292, Oversting 293, Wild Breath 294, Runic Spear 295, Rune
  Phrase 296 (client `MAX_SKILLS` 650).
- **Evolution quests** (PR 19): Sebina/Marlon quests; Devin needs nothing. The `mu-main`
  side (`feat/new-classes-quests`, PR 20) maps `QUEST_CLASS_ACT::GetRequestClass`:
  GL/IK → DK column, RW → DW column. Verified in game: RW did Sebina's two quests and
  became Rune Spell Master.
- **Master trees** (PR 20, stacked on 19): ranks 1–5, master skills 540–597, buffs Obsidian
  273 / Wrath 278 / Burst 286 / Haste 287 / Illusion Blade 292 + Illusion Avatar 291,
  effects 170–174, books 12/272, 12/276, 12/87, 12/88. Burst is the RW `TreasuresOfMu`
  reward; Haste is the RSM hero-status reward. Master
  nodes for classes 31/35/39 are sent by `82af7d636`.
- **Circle Shield** (`feat/circle-shield`): skill 272, effect 175 (30 s, no stats), reward of
  the Mirage Lancer hero-status quest (S22: 'Secret of the Dark Stone', same NPC and level).
  `CircleShieldPlugIn`: a player hitting a player with the buff loses 10 AG with 40 %
  chance (configurable). Existing DBs get it with `AddCircleShieldUpdatePlugIn`; characters
  who already did the quest don't. Strengthener 703 / mastery 706 are not implemented.
- **Wrath damage fix** (PR 21, merged `2aae9cf05`; commits `c987762ce`, `20b3e7d62`): the
  buff was applied but added 0 damage because its `BaseDamageBonus` relationship reads
  `TotalStrengthAndAgility`, an attribute only the fairy elf and summoner defined. The
  grow lancer classes now define it too (`ClassGrowLancer.cs`, like `ClassFairyElf.cs`), so
  Wrath adds `(strength + agility) / 3`. `WrathIncreasesGrowLancerPhysicalDamageAsync` in
  `NewSeasonClassSkillsDataTest` was red before (expected 20, got 0) and green after. The
  other buffs were checked with `BuffsOfNewSeasonClassesIncreaseTheirAttributesAsync`
  (commit `20b3e7d62`): Obsidian (`TotalStrength` → `SkillDamageBonus`), Burst
  (`TotalEnergy` → `SkillDamageBonus`), Haste (constant 25 → `AttackSpeedAny`) and
  Illusion Blade (`TotalAgility` → `AttackSpeedAny`) all use attributes every class
  defines, so only Wrath had the bug. Illusion Avatar (291) is a damage skill, not a buff.
  All 13 `NewSeasonClass` tests pass. Rebuild/restart the server stack to feel it in game.

### Local stack

`docker compose up -d --build` in `../open-mu-browser-proxy` builds the server from
`../open-mu/src`; the `stack` image bakes `public/`, so rebuild `stack` after
`build-wasm.ps1`. Plugins disabled by default can be toggled in
`config."PlugInConfiguration"` (`IsActive`) of the local DB, then restart the `openmu`
container.

## Disclaimer Regarding Private Servers

OpenMU is an open-source project and is not affiliated with, operated by, or responsible for any publicly hosted MU Online private servers.

While anyone is welcome to use OpenMU in accordance with its license, we strongly discourage using the name **OpenMU** for private servers or their branding, as this may falsely imply an official affiliation with the project.

If you operate a server based on OpenMU, please choose a distinct name and make it clear that your server is independently operated.

Attribution such as **"Powered by OpenMU"**, preferably with a link to this repository, is appreciated but not required.

The OpenMU project and its maintainers do not endorse or assume responsibility for third-party servers or their operations.

## Licensing

This project is released under the MIT license (see LICENSE file).

## Contributions

Contributions are welcome — from developers and non-developers alike. Please
read [CONTRIBUTING.md](CONTRIBUTING.md) before you start, and don't hesitate to
ask in our [discord channel](https://discord.gg/2u5Agkd) or by submitting an
issue.
