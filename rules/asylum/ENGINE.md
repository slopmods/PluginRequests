# BmEngine.ini values for plugins

Reference for the entries in `curated-plugins.json` for Batman: Arkham Asylum. This file gets generated from the default BmEngine.ini, so don't edit it manually.

```json
"engine": {
  "SystemSettings": { "SkeletalMeshLODBias": -1, "UnbatchedDecals": false },
  "TextureStreaming": { "HysteresisLimit": 20 }
}
```

- All changes get reverted when the plugin is uninstalled.
- Changes get written with APPLY SETTINGS or START GAME.
- The section is always required because some names exist in multiple sections.
- The type has to stay the same: numbers have to stay numbers, True/False has to stay True/False and values in brackets need their brackets.
- If multiple plugins modify the same value, the first one in alphabetical order is used.
- Values that were edited manually get restored as well.
- Many of these don't do anything in the released game, e.g. the ones for the editor. This only lists what's in the file, not what works.
- Not included: lists (names that appear multiple times in a section, e.g. `Suppress`), `IniVersion` and `Configuration` (the game would recreate the file), the name of the settings folder and developer databases.
- Launcher versions from before December 2026 ignore this.

## Used by launcher settings

Use `settings` or `textureGroups` for these (see `SETTINGS.md`), so the launcher displays the correct values:

| Line | Setting |
|---|---|
| `ResX` | Resolution |
| `ResY` | Resolution |
| `Fullscreen` | Fullscreen |
| `Borderless` | Fullscreen |
| `bSmoothFrameRate` | always on |
| `UseVsync` | Vertical Sync |
| `DetailMode` | Texture Quality |
| `MaxSmoothedFrameRate` | Framerate Limit |
| `Language` | Language |
| `MaxMultisamples` | Anti-Aliasing |
| `MaxAnisotropy` | Anisotropic Filtering |
| `AmbientOcclusion` | Ambient Occlusion |
| `MaxShadowResolution` | Shadow Quality |
| `ShadowFilterRadius` | Shadow Quality |
| `ShadowDepthBias` | Shadow Coverage |
| `DepthOfField` | Depth of Field |
| `MotionBlur` | Motion Blur |
| `FogVolumes` | Fog Volumes |
| `DynamicShadows` | Dynamic Shadows |
| `Distortion` | Distortion |
| `LensFlares` | Lens Flares |
| `Bloom` | Bloom |
| `DisableSphericalHarmonicLights` | SH Lighting |
| `PhysXLevel` | PhysX |
| `PoolSize` | Texture Memory |
| `PP_DesaturationMultiplier` | Saturation |
| `PP_HighlightsMultiplier` | Highlights |
| `PP_MidTonesMultiplier` | Midtones |
| `PP_ShadowsMultiplier` | Shadows |
| `TEXTUREGROUP_World` | Texture Pack Support |
| `TEXTUREGROUP_WorldNormalMap` | Texture Pack Support |
| `TEXTUREGROUP_WorldSpecular` | Texture Pack Support |
| `TEXTUREGROUP_Character` | Texture Pack Support |
| `TEXTUREGROUP_CharacterNormalMap` | Texture Pack Support |
| `TEXTUREGROUP_CharacterSpecular` | Texture Pack Support |
| `TEXTUREGROUP_Weapon` | Texture Pack Support |
| `TEXTUREGROUP_WeaponNormalMap` | Texture Pack Support |
| `TEXTUREGROUP_WeaponSpecular` | Texture Pack Support |
| `TEXTUREGROUP_Vehicle` | Texture Pack Support |
| `TEXTUREGROUP_VehicleNormalMap` | Texture Pack Support |
| `TEXTUREGROUP_VehicleSpecular` | Texture Pack Support |
| `TEXTUREGROUP_Cinematic` | Texture Pack Support |
| `TEXTUREGROUP_Effects` | Texture Pack Support |
| `TEXTUREGROUP_EffectsNotFiltered` | Texture Pack Support |
| `TEXTUREGROUP_Skybox` | Texture Pack Support |
| `TEXTUREGROUP_UI` | Texture Pack Support |
| `TEXTUREGROUP_LightAndShadowMap` | Texture Pack Support |
| `TEXTUREGROUP_RenderTarget` | Texture Pack Support |
| `TEXTUREGROUP_Weapon3P` | Texture Pack Support |
| `TEXTUREGROUP_Weapon3PNormalMap` | Texture Pack Support |
| `TEXTUREGROUP_Weapon3PSpecular` | Texture Pack Support |
| `TEXTUREGROUP_World_Hi` | Texture Pack Support |
| `TEXTUREGROUP_WorldNormalMap_Hi` | Texture Pack Support |
| `TEXTUREGROUP_WorldSpecular_Hi` | Texture Pack Support |
| `TEXTUREGROUP_Effects_Hi` | Texture Pack Support |

## Values

### [URL]

- `Protocol` = `unreal`
- `Name` = `Player`
- `Map` = `Boot.umap`
- `LocalMap` = `Boot.umap`
- `TransitionMap` = `Entry`
- `MapExt` = `umap`
- `EXEName` = `BmGame.exe`
- `DebugEXEName` = `DEBUG-BmGame.exe`
- `SaveExt` = `usa`
- `Port` = `7777`
- `GameName` = `Batman`
- `GameNameShort` = `Bm`

### [Engine.Engine]

- `NetworkDevice` = `IpDrv.TcpNetDriver`
- `ConsoleClassName` = `Engine.Console`
- `GameViewportClientClassName` = `BmGame.RGFxGameViewportClient`
- `LocalPlayerClassName` = `Engine.LocalPlayer`
- `DataStoreClientClassName` = `Engine.DataStoreClient`
- `StorageDeviceManagerClassName` = `Engine.StorageDeviceManager`
- `bAllowMatureLanguage` = `TRUE`
- `GameEngine` = `Engine.GameEngine`
- `EditorEngine` = `Editor.EditorEngine`
- `UnrealEdEngine` = `BmEditor.BmEdEngine`
- `Client` = `WinDrv.WindowsClient`
- `Render` = `Render.Render`
- `Input` = `Engine.Input`
- `Canvas` = `Engine.Canvas`
- `TinyFontName` = `BmFonts.EngineTinyFont`
- `SmallFontName` = `BmFonts.EngineSmallFont`
- `MediumFontName` = `BmFonts.MediumFont`
- `LargeFontName` = `BmFonts.MediumFont`
- `SubtitleFontName` = `BmFonts.SmallFont`
- `WireframeMaterialName` = `EngineMaterials.WireframeMaterial`
- `DefaultMaterialName` = `EngineMaterials.DefaultMaterial`
- `DefaultDecalMaterialName` = `EngineMaterials.DefaultDecalMaterial`
- `DefaultTextureName` = `EngineMaterials.DefaultDiffuse`
- `EmissiveTexturedMaterialName` = `EngineMaterials.EmissiveTexturedMaterial`
- `GeomMaterialName` = `EngineMaterials.GeomMaterial`
- `DefaultFogVolumeMaterialName` = `EngineMaterials.FogVolumeMaterial`
- `TickMaterialName` = `EditorMaterials.Tick_Mat`
- `CrossMaterialName` = `EditorMaterials.Cross_Mat`
- `DefaultUICaretMaterialName` = `EngineMaterials.BlinkingCaret`
- `SceneCaptureReflectActorMaterialName` = `EngineMaterials.ScreenMaterial`
- `SceneCaptureCubeActorMaterialName` = `EngineMaterials.CubeMaterial`
- `RandomAngleTextureName` = `EngineMaterials.RandomAngles`
- `RandomNormalTextureName` = `EngineMaterials.RandomNormal`
- `WeightMapPlaceholderTextureName` = `EngineMaterials.WeightMapPlaceholderTexture`
- `LevelColorationLitMaterialName` = `EngineMaterials.LevelColorationLitMaterial`
- `LevelColorationUnlitMaterialName` = `EngineMaterials.LevelColorationUnlitMaterial`
- `ShadedLevelColorationUnlitMaterialName` = `EngineMaterials.ShadedLevelColorationUnlitMaterial`
- `ShadedLevelColorationLitMaterialName` = `EngineMaterials.ShadedLevelColorationLitMaterial`
- `RemoveSurfaceMaterialName` = `EngineMaterials.RemoveSurfaceMaterial`
- `VertexColorMaterialName` = `EngineMaterials.VertexColorMaterial`
- `EditorBrushMaterialName` = `EngineMaterials.EditorBrushMaterial`
- `DefaultPhysMaterialName` = `DefaultPhysicalMaterial.DefaultPhysicalMaterial`
- `TextureStreamingBoundsMaterialName` = `EditorMaterials.Utilities.TextureStreamingBounds_MATInst`
- `TerrainCollisionMaterialName` = `EngineMaterials.TerrainCollisionMaterial`
- `TerrainErrorMaterialName` = `EngineMaterials.MaterialError_Mat`
- `TerrainMaterialMaxTextureCount` = `16`
- `TerrainTessellationCheckCount` = `6`
- `TerrainTessellationCheckBorder` = `2.0`
- `TerrainTessellationCheckDistance` = `4096.000000`
- `BeginUPTryCount` = `200000`
- `bStaticDecalsEnabled` = `True`
- `bDynamicDecalsEnabled` = `True`
- `bForceStaticTerrain` = `False`
- `bUsePixelShaderComplexity` = `True`
- `bUseAdditiveComplexity` = `True`
- `MaxPixelShaderAdditiveComplexityCount` = `300.000000`
- `MaxPixelShaderOpaqueComplexityCount` = `100.000000`
- `MaxVertexShaderComplexityCount` = `100.000000`
- `TimeBetweenPurgingPendingKillObjects` = `60`
- `bUseSound` = `True`
- `bUseTextureStreaming` = `True`
- `bUseBackgroundLevelStreaming` = `True`
- `bSubtitlesEnabled` = `FALSE`
- `bSubtitlesForcedOff` = `FALSE`
- `ScoutClassName` = `BMGame.RBMScout`
- `DefaultPostProcessName` = `PostProcess.PostProcess`
- `DefaultUIScenePostProcessName` = `EngineMaterials.DefaultUIPostProcess`
- `ThumbnailSkeletalMeshPostProcessName` = `EngineMaterials.DefaultThumbnailPostProcess`
- `ThumbnailParticleSystemPostProcessName` = `EngineMaterials.DefaultThumbnailPostProcess`
- `ThumbnailMaterialPostProcessName` = `EngineMaterials.DefaultThumbnailPostProcess`
- `DefaultSoundName` = ``
- `bOnScreenKismetWarnings` = `FALSE`
- `bEnableKismetLogging` = `FALSE`
- `AllowShadowVolumes` = `FALSE`
- `CameraRotationThreshold` = `45.0`
- `CameraTranslationThreshold` = `10000`
- `PrimitiveProbablyVisibleTime` = `8.0`
- `PercentUnoccludedRequeries` = `0.125`
- `MaxOcclusionPixelsFraction` = `0.001`
- `MinTextureDensity` = `0.000000`
- `IdealTextureDensity` = `13.000000`
- `MaxTextureDensity` = `55.000000`
- `bPhysXuseGRB` = `False`
- `PhysXgrbSpacing` = `10.000000`
- `DemoRecordingDevice` = `Engine.DemoRecDriver`
- `bPauseOnLossOfFocus` = `TRUE`
- `MaxFluidNumVerts` = `1048576`
- `FluidSimulationTimeLimit` = `30.0`
- `MaxParticleResize` = `0`
- `MaxParticleResizeWarn` = `0`
- `bCheckParticleRenderSize` = `True`
- `MaxParticleVertexMemory` = `131972`
- `NetClientTicksPerSecond` = `200.000000`
- `LensFlareMaxOcclusionIncrement` = `0.150000`
- `LensFlareOcclusionStepSize` = `0.050000`
- `MipLevelFadingInRate` = `0.3`
- `MipLevelFadingOutRate` = `0.1`
- `PhysXGpuHeapSize` = `128`
- `PhysXMeshCacheSize` = `8`
- `bEnableColorClear` = `TRUE`
- `AdditionalFontNames` = `BmFonts.MediumFont`
- `DefaultOnlineSubsystemName` = `OnlineSubsystemSteamworks.OnlineSubsystemSteamworks`
- `AutoInsertURL` = `BatEntry?Area=`
- `MinShadowResolution` = `32`
- `ForceShaderModel2` = `FALSE`
- `bPhysXPatched` = `True`
- `bUseInvertedLeftStick` = `False`
- `DynamicCoverMeshComponentName` = ``

### [Engine.StreamingMovies]

- `RenderPriorityPS3` = `1001`
- `SuspendGameIO` = `False`

### [Engine.ISVHacks]

- `bInitializeShadersOnDemand` = `True`
- `DisableATITextureFilterOptimizationChecks` = `True`
- `UseMinimalNVIDIADriverShaderOptimization` = `True`
- `PumpWindowMessagesWhenRenderThreadStalled` = `False`

### [Engine.GameEngine]

- `MinSmoothedFrameRate` = `24.000000`
- `MaxDeltaTime` = `0.041667`
- `PendingLevelPlayerControllerClassName` = ``
- `bClearAnimSetLinkupCachesOnLoadMap` = `False`
- `LocalPlayerClassName` = `Engine.LocalPlayer`
- `bUseSound` = `True`
- `bUseTextureStreaming` = `True`
- `bUseBackgroundLevelStreaming` = `True`
- `bSubtitlesEnabled` = `False`
- `bSubtitlesForcedOff` = `False`
- `bForceStaticTerrain` = `False`
- `bForceCPUSkinning` = `False`
- `bUsePostProcessEffects` = `False`
- `bOnScreenKismetWarnings` = `False`
- `bEnableKismetLogging` = `False`
- `bAllowMatureLanguage` = `False`
- `bRenderTerrainCollisionAsOverlay` = `False`
- `bPauseOnLossOfFocus` = `True`
- `bDisplayDebugAudio` = `False`
- `bDisplayDebugAI` = `False`
- `bDisplayDebugAnim` = `False`
- `bDisplayDebugPlayer` = `False`
- `bDisplayDebugEngine` = `False`
- `bDisplayDebugBoss` = `False`
- `bEnablePerfMemDump` = `False`
- `DefaultPostProcessName` = `PostProcess.PostProcess`
- `ThumbnailSkeletalMeshPostProcessName` = `EngineMaterials.DefaultThumbnailPostProcess`
- `ThumbnailParticleSystemPostProcessName` = `EngineMaterials.DefaultThumbnailPostProcess`
- `ThumbnailMaterialPostProcessName` = `EngineMaterials.DefaultThumbnailPostProcess`
- `DefaultUIScenePostProcessName` = `EngineMaterials.DefaultUIPostProcess`
- `TimeBetweenPurgingPendingKillObjects` = `60.000000`
- `ScoutClassName` = `BMGame.RBMScout`
- `MeshLODRange` = `0.000000`
- `CameraRotationThreshold` = `45.000000`
- `CameraTranslationThreshold` = `10000.000000`
- `PrimitiveProbablyVisibleTime` = `8.000000`
- `PercentUnoccludedRequeries` = `0.125000`
- `MaxOcclusionPixelsFraction` = `0.001000`
- `MaxFluidNumVerts` = `1048576`
- `FluidSimulationTimeLimit` = `30.000000`
- `MaxParticleResize` = `0`
- `MaxParticleResizeWarn` = `0`
- `MaxParticleVertexMemory` = `131972`
- `BeginUPTryCount` = `200000`

### [Engine.DemoRecDriver]

- `AllowDownloads` = `True`
- `DemoSpectatorClass` = `Engine.PlayerController`
- `MaxClientRate` = `25000`
- `ConnectionTimeout` = `15.0`
- `InitialConnectTimeout` = `30.0`
- `AckTimeout` = `1.0`
- `KeepAliveTime` = `1.0`
- `SimLatency` = `0`
- `RelevantTimeout` = `5.0`
- `SpawnPrioritySeconds` = `1.0`
- `ServerTravelPause` = `4.0`
- `NetServerMaxTickRate` = `30`
- `LanServerMaxTickRate` = `30`
- `MaxRewindPoints` = `30`
- `RewindPointInterval` = `1.0`
- `NumRecentRewindPoints` = `7`

### [Engine.StartupPackages]

- `bSerializeStartupPackagesFromMemory` = `TRUE`
- `bSerializeStartupPackagesFromMemoryCompressed` = `FALSE`
- `bFullyCompressStartupPackages` = `FALSE`

### [Core.System]

- `MaxObjectsNotConsideredByGC` = `0`
- `SizeOfPermanentObjectPool` = `11200000`
- `StaleCacheDays` = `30`
- `MaxStaleCacheSize` = `10`
- `MaxOverallCacheSize` = `30`
- `PackageSizeSoftLimit` = `900`
- `AsyncIOBandwidthLimit` = `0`
- `CachePath` = `..\BmGame\Cache`
- `CacheExt` = `.uxx`
- `ScriptPaths` = `..\BmGame\Script`
- `FRScriptPaths` = `..\BmGame\ScriptFinalRelease`
- `ScreenShotPath` = `..\BmGame\ScreenShots`
- `TextureFileCacheExtension` = `tfc`
- `SavePath` = `..\BmGame\Save`
- `SeekFreePCPaths` = `..\BmGame\CookedPC`
- `SeekFreePCExtensions` = `xxx`

### [Engine.Client]

- `DisplayGamma` = `2.0`
- `MinDesiredFrameRate` = `35.000000`
- `InitialButtonRepeatDelay` = `0.2`
- `ButtonRepeatDelay` = `0.1`
- `DisplayGammaMin` = `1.3`
- `DisplayGammaMax` = `3.3`
- `DisplayGammaReferenceBrightness` = `0.67f;`

### [WinDrv.WindowsClient]

- `AudioDeviceClass` = `FMODAudio.FMODAudioDevice`
- `MinAllowableResolutionX` = `0`
- `MinAllowableResolutionY` = `0`
- `MaxAllowableResolutionX` = `0`
- `MaxAllowableResolutionY` = `0`
- `MinAllowableRefreshRate` = `0`
- `MaxAllowableRefreshRate` = `0`
- `ParanoidDeviceLostChecking` = `1`
- `AllowJoystickInput` = `1`

### [Engine.Player]

- `ConfiguredInternetSpeed` = `10000`
- `ConfiguredLanSpeed` = `20000`

### [ALAudio.ALAudioDevice]

- `MaxChannels` = `32`
- `CommonAudioPoolSize` = `0`
- `UseEffectsProcessing` = `1`
- `MinOggVorbisDurationGame` = `5`
- `MinOggVorbisDurationEditor` = `4`
- `DeviceName` = `Generic Software`

### [IpDrv.TcpNetDriver]

- `AllowDownloads` = `True`
- `ConnectionTimeout` = `30.0`
- `InitialConnectTimeout` = `200.0`
- `AckTimeout` = `1.0`
- `KeepAliveTime` = `0.2`
- `MaxClientRate` = `15000`
- `MaxInternetClientRate` = `10000`
- `RelevantTimeout` = `5.0`
- `SpawnPrioritySeconds` = `1.0`
- `ServerTravelPause` = `4.0`
- `NetServerMaxTickRate` = `30`
- `LanServerMaxTickRate` = `35`
- `NetConnectionClassName` = `IpDrv.TcpipConnection`

### [IpServer.UdpServerQuery]

- `GameName` = `ut`

### [IpDrv.UdpBeacon]

- `DoBeacon` = `True`
- `BeaconTime` = `0.50`
- `BeaconTimeout` = `5.0`
- `BeaconProduct` = `ut`
- `ServerBeaconPort` = `8777`
- `BeaconPort` = `9777`

### [TextureStreaming]

- `HysteresisLimit` = `15`
- `DropMipLevelsLimit` = `12`
- `StopIncreasingLimit` = `9`
- `StopStreamingLimit` = `6`
- `MinEvictSize` = `12`
- `MinFudgeFactor` = `0.5`
- `FudgeFactorIncreaseRateOfChange` = `0.5`
- `FudgeFactorDecreaseRateOfChange` = `-0.4`
- `MinRequestedMipsToConsider` = `11`
- `MinTimeToGuaranteeMinMipCount` = `2`
- `MaxTimeToGuaranteeMinMipCount` = `12`
- `UseTextureFileCache` = `True`

### [StreamByURL]

- `PostLoadPause` = `6.0`

### [Editor.EditorEngine]

- `LocalPlayerClassName` = `Editor.EditorPlayer`
- `bUseSound` = `True`
- `bSubtitlesEnabled` = `True`
- `GridEnabled` = `True`
- `SnapScaleEnabled` = `True`
- `ScaleGridSize` = `5`
- `SnapVertices` = `False`
- `SnapDistance` = `10.000000`
- `GridSize` = `(X=16.000000,Y=16.000000,Z=16.000000)`
- `RotGridEnabled` = `True`
- `RotGridSize` = `(Pitch=1024,Yaw=1024,Roll=1024)`
- `GameCommandLine` = `-log`
- `FOVAngle` = `45.000000`
- `GodMode` = `True`
- `AutoSaveDir` = `..\BmGame\Content\Maps\Autosaves`
- `InvertWidgetZAxis` = `True`
- `UseAxisIndicator` = `True`
- `MatineeCurveDetail` = `0.1`
- `Client` = `WinDrv.WindowsClient`
- `CurrentGridSz` = `4`
- `bUseMayaCameraControls` = `True`
- `bPrefabsLocked` = `True`
- `HeightMapExportClassName` = `TerrainHeightMapExporterTextT3D`
- `EditPackagesInPath` = `..\Development\Src`
- `InEditorGameURLOptions` = ``
- `EditPackagesOutPath` = `..\BmGame\Script`
- `FRScriptOutputPath` = `..\BmGame\Script`
- `LevelViewFOVAngle` = `60.000000`

### [UnrealEd.UnrealEdEngine]

- `AutoSaveIndex` = `0`
- `ScoutClassName` = `BMGame.RBMScout`

### [Engine.UIDataStore_SessionSettings]

- `SessionSettingsProviderClassNames` = `Engine.SessionSettingsProvider_GameInfo`

### [DevOptions.Shaders]

- `AutoReloadChangedShaders` = `True`
- `bAllowMultiThreadedShaderCompile` = `True`
- `NumUnusedShaderCompilingThreads` = `1`
- `ThreadedShaderCompileThreshold` = `1`
- `bDumpShaderPDBs` = `False`

### [StatNotifyProviders]

- `BinaryFileStatNotifyProvider` = `true`
- `XmlStatNotifyProvider` = `false`
- `CsvStatNotifyProvider` = `false`
- `StatsNotifyProvider_UDP` = `true`
- `PIXNamedCounterProvider` = `false`

### [StatNotifyProviders.StatNotifyProvider_UDP]

- `ListenPort` = `13000`

### [RemoteControl]

- `SuppressRemoteControlAtStartup` = `False`

### [LogFiles]

- `PurgeLogsDays` = `3`

### [AnimationCompression]

- `DefaultCompressionAlgorithm` = `AnimationCompressionAlgorithm_RemoveTrivialKeys`
- `TranslationCompressionFormat` = `0`
- `RotationCompressionFormat` = `6`
- `AlternativeCompressionThreshold` = `1000.f`
- `ForceRecompression` = `False`
- `bOnlyCheckForMissingSkeletalMeshes` = `False`

### [IpDrv.OnlineSubsystemCommonImpl]

- `MaxLocalTalkers` = `1`
- `MaxRemoteTalkers` = `16`
- `bIsUsingSpeechRecognition` = `false`

### [IpDrv.OnlineGameInterfaceImpl]

- `LanAnnouncePort` = `14001`
- `LanQueryTimeout` = `5.0`

### [Engine.StaticMeshCollectionActor]

- `bCookOutStaticMeshActors` = `TRUE`
- `MaxStaticMeshComponents` = `100`

### [Engine.StaticLightCollectionActor]

- `bCookOutStaticLightActors` = `TRUE`
- `MaxLightComponents` = `100`

### [LiveSock]

- `bUseVDP` = `True`
- `bUseSecureConnections` = `true`
- `MaxDgramSockets` = `64`
- `MaxStreamSockets` = `16`
- `DefaultRecvBufsizeInK` = `256`
- `DefaultSendBufsizeInK` = `256`

### [TaskPerfTracking]

- `bUseTaskPerfTracking` = `FALSE`

### [TaskPerfMemDatabase]

- `bUseTaskPerfMemDatabase` = `FALSE`

### [MemoryPools]

- `FLightPrimitiveInteractionInitialBlockSize` = `1024`
- `FModShadowPrimitiveInteractionInitialBlockSize` = `1024`

### [SystemSettings]

- `StaticDecals` = `True`
- `DynamicDecals` = `True`
- `UnbatchedDecals` = `True`
- `DecalCullDistanceScale` = `1.000000`
- `DynamicLights` = `True`
- `SmokeShadows` = `True`
- `bDownsampleParticles` = `True`
- `ShadowedParticleDownsampleFactor` = `4`
- `ShadowedParticleDepthThreshold` = `100.000000`
- `UnshadowedParticleDownsampleFactor` = `2`
- `UnshadowedParticleDepthThreshold` = `100.000000`
- `LightEnvironmentShadows` = `True`
- `CompositeDynamicLights` = `False`
- `DirectionalLightmaps` = `True`
- `Trioviz` = `True`
- `TriovizDMapDownsampleFactor` = `2`
- `TriovizToggle` = `False`
- `TriovizDebug` = `False`
- `TriovizColorCorrectionGame` = `True`
- `TriovizColorCorrectionUI` = `True`
- `TriovizMenu` = `False`
- `TriovizStat` = `False`
- `UseHighQualityBloom` = `True`
- `DropParticleDistortion` = `True`
- `SpeedTreeLeaves` = `True`
- `SpeedTreeFronds` = `True`
- `OnlyStreamInTextures` = `False`
- `FloatingPointRenderTargets` = `True`
- `OneFrameThreadLag` = `True`
- `UpscaleScreenPercentage` = `True`
- `AllowD3D10` = `True`
- `SkeletalMeshLODBias` = `0`
- `ParticleLODBias` = `0`
- `ShadowFilterQualityBias` = `0`
- `Stereo` = `False`
- `MinShadowResolution` = `32`
- `ShadowFadeResolution` = `45`
- `ShadowFadeExponent` = `1.000000`
- `ScreenPercentage` = `100.000000`
- `SceneCaptureStreamingMultiplier` = `1.000000`
- `FoliageDrawRadiusMultiplier` = `1.000000`
- `ShadowTexelsPerPixel` = `1.273240`
- `bEnableVSMShadows` = `False`
- `bEnableBranchingPCFShadows` = `False`
- `bAllowBetterModulatedShadows` = `True`
- `bEnableForegroundShadowsOnWorld` = `False`
- `bEnableForegroundSelfShadowing` = `False`
- `ShadowSlopeScaleDepthBias` = `10.000000`
- `ShadowVolumeLightRadiusThreshold` = `1000.000000`
- `ShadowVolumePrimitiveScreenSpacePercentageThreshold` = `0.250000`
- `bAllowFracturedDamage` = `True`
- `NumFracturedPartsScale` = `1.000000`
- `FractureDirectSpawnChanceScale` = `1.000000`
- `FractureRadialSpawnChanceScale` = `1.000000`
- `FractureCullDistanceScale` = `1.000000`
- `bForceCPUAccessToGPUSkinVerts` = `false`
- `bDisableSkeletalInstanceWeights` = `false`
- `EffectsLevel` = `3`

### [SystemSettingsEditor]

- `bEnableForegroundSelfShadowing` = `False`

### [Engine.PhysicsLODVerticalEmitter]

- `ParticlePercentage` = `100`

### [Engine.OnlineRecentPlayersList]

- `MaxRecentPlayers` = `100`
- `MaxRecentParties` = `5`

### [VoIP]

- `VolumeThreshold` = `0.2`
- `bHasVoiceEnabled` = `true`

### [FullScreenMovie]

- `SkippableMovies` = `Attract`

### [FMODAudio.FMODAudioDevice]

- `MaxChannels` = `200`
- `UseEffectsProcessing` = `True`
- `EnableMIDIMixing` = `False`

### [Engine.UIDataStore_OnlinePlayerData]

- `ProfileSettingsClassName` = `BmGame.RProfileSettings`

### [BmGameInfoSummary]

- `ClassName` = `BmGame.RGameInfo`
- `GameAcronym` = `EX`
- `MapPrefix` = `EX`
- `bIsTeamGame` = `False`
- `GameName` = `Batman`
- `Description` = `Batman`

### [OnlineSubsystemLive.OnlineSubsystemLive]

- `CurrentNotificationPosition` = `NNP_TopRight`

### [Metrics]

- `bRecordMetrics` = `false`
- `bPopupQuestions` = `false`

### [AppCompat]

- `MeasuredCPUScore` = `167.312805`
- `CompatLevelComposite` = `4`
- `CompatLevelCPU` = `5`
- `CompatLevelGPU` = `4`
