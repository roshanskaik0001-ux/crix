# Build Instructions — Android & iOS

## Prerequisites
- Unity 6 (6000.0.32f1) or Unity 2022.3 LTS+
- Android: SDK API 34, NDK r23b, JDK 17
- iOS: Xcode 15+, macOS for builds
- Photon Fusion SDK (multiplayer)
- Firebase Unity SDK

## Project Setup

### 1. Open Project
```
Unity Hub → Add → c:\roshan md\CricketElite
```

### 2. Install Packages
Window → Package Manager:
- Universal RP (or HDRP for premium tier)
- Input System (enable in Player Settings → Active Input Handling: Both)
- Addressables
- TextMeshPro

### 3. Render Pipeline
**URP (recommended mobile):**
- Create URP Asset: Assets → Create → Rendering → URP Asset
- Assign in Edit → Project Settings → Graphics
- Enable HDR, MSAA 2x, Render Scale 0.85 for mid-tier devices

**HDRP (flagship devices only):**
- Set `useHDRP = true` on GameManager
- Volumetric fog, ray-traced shadows on A17 Pro / Snapdragon 8 Gen 3 tier

### 4. Firebase
1. Create Firebase project at console.firebase.google.com
2. Download `google-services.json` (Android) → `Assets/Plugins/Android/`
3. Download `GoogleService-Info.plist` (iOS) → `Assets/Plugins/iOS/`
4. Import Firebase Unity SDK (Auth, Firestore, Analytics, Crashlytics)

### 5. Photon Fusion
1. Register at photonengine.com
2. Import Fusion 2 SDK
3. Set App ID in `MultiplayerManager.fusionAppId`

## Android Build

### Player Settings
| Setting | Value |
|---------|-------|
| Package Name | com.studio.crickitelite |
| Min API | 26 (Android 8.0) |
| Target API | 34 |
| Scripting Backend | IL2CPP |
| Target Architectures | ARM64 |
| Graphics APIs | Vulkan, OpenGLES3 |

### Optimization
- Static batching: ON
- GPU Skinning: ON
- Multithreaded Rendering: ON
- Managed Stripping Level: High

### Build
```
File → Build Settings → Android → Build App Bundle (.aab)
```

Upload `.aab` to Google Play Console.

## iOS Build

### Player Settings
| Setting | Value |
|---------|-------|
| Bundle Identifier | com.studio.crickitelite |
| Target minimum iOS | 15.0 |
| Architecture | ARM64 |
| Metal API Validation | OFF (release) |

### Build
```
File → Build Settings → iOS → Build
```
Open generated Xcode project → Archive → Distribute to App Store.

### Entitlements
- Push Notifications (daily rewards)
- Game Center (leaderboards)
- Microphone (voice chat)

## Addressables Build
```
Window → Asset Management → Addressables → Groups
Build → New Build → Default Build Script
```
Include: Stadiums, PlayerModels, CommentaryAudio, UIAtlases

## CI/CD (optional)
```yaml
# GitHub Actions example
- uses: game-ci/unity-builder@v4
  with:
    targetPlatform: Android
    projectPath: CricketElite
```

## Testing Checklist
- [ ] 60 FPS on Snapdragon 778G / A15
- [ ] Gesture batting responsive < 50ms
- [ ] Multiplayer 1v1 completes without desync
- [ ] Cloud save round-trip works
- [ ] APK size < 150MB (base), < 500MB (with Addressables)
