# Performance Optimization Guide

## Target: 60 FPS on mid-tier mobile (Snapdragon 778G, Apple A15)

## Rendering (URP)

### Quality Tiers
| Tier | Render Scale | Shadows | Crowd Agents | DOF |
|------|-------------|---------|--------------|-----|
| Low | 0.7 | Off | 500 | Off |
| Medium | 0.85 | 1 cascade | 2000 | Off |
| High | 1.0 | 2 cascades | 5000 | On |
| Ultra | 1.0 + MSAA4x | 4 cascades | 8000 | On |

### Stadium
- GPU Instancing for crowd (single mesh, material property blocks)
- LOD groups: Player models 3 LODs (15k / 8k / 2k tris)
- Occlusion culling baked per stadium
- Lightmaps for static geometry; 1 real-time directional light only

### Grass
- Shader Graph grass with distance fade at 40m
- No per-blade physics on mobile — baked sway animation

### Post-Processing
- Bloom: half-resolution on mobile
- Motion blur: velocity-based, skip frames on Low tier
- DOF: bokeh disabled on mobile, gaussian only

## Physics
- Fixed timestep: 0.02 (50Hz) for ball; interpolate rendering
- Sphere collider for ball (not mesh)
- Layer matrix: Ball hits Bat, Ground, Boundary only
- Disable ball rigidbody when not in play

## Scripts
- Object pooling for ball instances (max 3 active)
- `CricketAI` runs on host only in multiplayer
- Avoid `GetComponent` in Update — cache references
- Use `NativeArray` for crowd position updates (Jobs system)

## Memory
- Addressables release stadium assets on match end
- Texture compression: ASTC 6x6 (Android), ASTC 4x4 (iOS)
- Audio: Vorbis streaming for commentary, ADPCM for SFX
- Target RAM: < 1.2GB on 4GB devices

## Battery
- Cap FPS at 60 (not 120) unless Ultra tier + plugged in
- Reduce physics rate to 30Hz during menus
- Pause crowd animation when ball not in play

## Profiling Tools
```
Unity Profiler → CPU: BattingController, DeliveryGenerator
Unity Profiler → GPU: Crowd draw calls (target < 100)
Frame Debugger → shadow cascade overlap
Memory Profiler → Addressables handle leaks
```

## Android-Specific
- Vulkan preferred; fallback GLES3
- `Application.targetFrameRate = 60`
- Adaptive Performance (Samsung/Google) integration

## iOS-Specific
- Metal GPU capture for shader optimization
- Thermal throttling: drop to Medium tier after 15 min

## Load Times
- Addressables preload stadium during team selection screen
- Shader warmup collection in first launch
- Target: < 8s cold start, < 3s match load
