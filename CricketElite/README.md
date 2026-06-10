# CricketElite

AAA-quality mobile cricket simulation built with **Unity 6 + URP/HDRP**, featuring realistic batting/bowling/fielding mechanics, career progression, and esports-ready multiplayer.

> **Note:** This repository provides production-grade **architecture, core gameplay systems, and integration scaffolding**. A full commercial release (stadium art, motion-captured animations, licensed commentary, 100+ player models) requires a dedicated art/audio team and 18–36 months of production. All systems below are implemented as extensible C# foundations.

## Project Structure

```
CricketElite/
├── Assets/
│   └── Scripts/
│       ├── Core/           # GameManager, events, service locator, enums
│       ├── Batting/        # 360° shots, timing, power meter, collision physics
│       ├── Bowling/        # All delivery types, pitch, stamina
│       ├── Fielding/       # Catches, run-outs, stumpings, ball tracking
│       ├── AI/             # Adaptive AI, field placement, learning model
│       ├── Match/          # Match controller, scorecard, innings logic
│       ├── Career/         # Player creation, training, injuries, sponsorships
│       ├── Multiplayer/    # Photon Fusion scaffold, anti-cheat, leaderboards
│       ├── Weather/        # Sun, rain, dew, wind, day/night
│       ├── Commentary/     # Dynamic ball-by-ball engine
│       ├── Economy/        # Coins, gems, season pass, achievements
│       ├── Stadium/        # Stadium loading, crowd, fireworks
│       ├── UI/             # MVC views, HUD, main menu
│       ├── Input/          # Gesture batting, footwork toggle
│       └── Data/           # ScriptableObjects, save system
├── Database/               # Firebase schema
├── Docs/                   # Architecture, build, performance guides
└── Packages/               # Unity package manifest
```

## Game Modes (12)
Quick Match · T20 League · ODI World Cup · Test Championship · Career · Online Multiplayer · Practice Nets · Challenge · Super Over · Tournament Creator · Franchise Auction

## Core Systems

### Batting
- 360° gesture shot selection (cover drive, pull, helicopter, sweep, etc.)
- Timing windows with skill-based modifiers
- Front/back foot toggle
- Shot power meter with optimal zone
- Edge detection and sweet-spot physics

### Bowling
- Fast, swing, reverse swing, seam, all spin variations
- Yorker, bouncer, slower ball
- Dynamic pitch wear and weather influence
- Bowling stamina drain per over

### Fielding
- Real-time pursuit, diving catches, relay throws
- Direct-hit run-outs and stumpings
- AI-driven field placement

### Career
- Create player → local → district → state → domestic → international
- Training, injuries, sponsorships, social media, captaincy

### Multiplayer
- Ranked/casual 1v1, 2v2, spectator, clans
- Anti-cheat validation, replays, voice chat hooks
- See `Docs/MULTIPLAYER_ARCHITECTURE.md`

## Quick Start

1. Open in **Unity 6** (6000.0.32f1)
2. Install URP, Input System, Addressables, TextMeshPro
3. Create a `GameConfig` asset: Right-click → CricketElite → Game Config
4. Add `GameManager` prefab to bootstrap scene
5. Import Photon Fusion + Firebase SDKs for online features
6. See `Docs/BUILD_INSTRUCTIONS.md` for Android/iOS builds

## Architecture Pattern

**MVC + Service Locator + Event Bus**

| Layer | Responsibility |
|-------|---------------|
| Model | `PlayerStats`, `Scorecard`, `PitchSimulator`, `SaveDataManager` |
| View | `MatchHUDView`, `MainMenuView`, `UIManager` |
| Controller | `MatchController`, `BattingController`, `BowlingController` |
| Events | `GameEvents` static bus for decoupled communication |
| Services | `ServiceLocator` for runtime DI |

## External Dependencies

| Package | Purpose |
|---------|---------|
| Unity URP/HDRP | Rendering |
| Unity Input System | Gesture controls |
| Unity Addressables | Stadium/asset streaming |
| Photon Fusion 2 | Multiplayer netcode |
| Firebase Unity SDK | Auth, cloud saves, leaderboards, analytics |
| Photon Voice 2 | In-match voice chat |
| TextMeshPro | UI text |

## Documentation

- [Multiplayer Architecture](Docs/MULTIPLAYER_ARCHITECTURE.md)
- [Android & iOS Build Instructions](Docs/BUILD_INSTRUCTIONS.md)
- [Performance Optimization Guide](Docs/PERFORMANCE_OPTIMIZATION.md)
- [Firebase Schema](Database/firebase-schema.json)

## Production Roadmap

| Phase | Duration | Deliverables |
|-------|----------|-------------|
| 1 — Core Loop | 3 months | Batting/bowling playable in one stadium |
| 2 — Content | 6 months | 8 stadiums, 50 players, career mode |
| 3 — Online | 4 months | Fusion multiplayer, ranked, leaderboards |
| 4 — Polish | 6 months | Motion capture, commentary VO, season pass |
| 5 — Launch | 2 months | Soft launch, optimization, live ops |

## License

Prototype architecture for development purposes.
