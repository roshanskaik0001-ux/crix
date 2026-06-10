# Multiplayer Architecture — CricketElite

## Stack
| Layer | Technology |
|-------|------------|
| Netcode | Photon Fusion 2 (Shared/Client-Server) |
| Backend | Firebase (Auth, Firestore, Cloud Functions) |
| Matchmaking | Firebase Cloud Functions + Fusion Lobby |
| Anti-cheat | Server-authoritative ball physics + timing validation |
| Voice | Photon Voice 2 |
| Replays | Serialized ball events → Firebase Cloud Storage |

## Topology

```
┌─────────────┐     ┌──────────────┐     ┌─────────────┐
│  Client A   │────▶│ Fusion Cloud │◀────│  Client B   │
│ (Batsman)   │     │   Runner     │     │  (Bowler)   │
└──────┬──────┘     └──────┬───────┘     └──────┬──────┘
       │                   │                     │
       └───────────────────┼─────────────────────┘
                           ▼
                  ┌─────────────────┐
                  │ Firebase        │
                  │ - Auth          │
                  │ - Leaderboards  │
                  │ - Match History │
                  └─────────────────┘
```

## Game Modes

### Ranked 1v1
- Host = bowler for odd overs, roles swap each innings
- MMR ±25 on result
- Server validates: timing delta, runs per ball, delivery speed

### Casual 1v1 / Friend Match
- Direct room code via Fusion Session Lobby
- No MMR impact

### 2v2 Team
- 2 batsmen rotate strike, 2 fielders control fielding zones
- Shared team MMR

### Spectator
- Read-only NetworkBehaviour sync
- 30-second delayed stream for ranked anti-ghosting

## Networked State (Fusion `[Networked]` properties)

```csharp
[Networked] int Runs { get; set; }
[Networked] int Wickets { get; set; }
[Networked] int Balls { get; set; }
[Networked] Vector3 BallPosition { get; set; }
[Networked] Vector3 BallVelocity { get; set; }
[Networked] int CurrentBowlerIndex { get; set; }
[Networked] NetworkBool IsBallInPlay { get; set; }
```

## Authority Model
| Action | Authority |
|--------|-----------|
| Bowl release | Bowler client → server validates |
| Shot input | Batsman client → server simulates outcome |
| Fielding | AI host + human override for nearest fielder |
| Score update | Server only |
| Wicket decision | Server only |

## Match Flow
1. Client calls `MultiplayerManager.Connect(Ranked1v1)`
2. Cloud Function pairs players by MMR bracket (±200)
3. Fusion room created, both clients load `Stadium_T20` via Addressables
4. `NetworkMatchController` spawns on host
5. Ball-by-ball sync at 20Hz, input at 60Hz
6. Match end → `SubmitMatchResult()` → Firebase leaderboard update

## Anti-Cheat
- `AntiCheatValidator` checks timing < 20ms (bot detection)
- Server re-simulates ball physics from inputs
- Hash comparison on score events
- Report system → Cloud Function review queue

## Integration Steps
1. Import Photon Fusion SDK from Photon dashboard
2. Add `FUSION_WEAVER` to scripting define symbols
3. Create `NetworkProjectConfig` asset
4. Implement `NetworkMatchController : NetworkBehaviour`
5. Replace stub in `MultiplayerManager.Connect()`
