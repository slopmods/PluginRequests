# BmEngine.ini values for plugins

Reference for the entries in `curated-plugins.json` for Batman: Arkham City. This file gets generated from the default BmEngine.ini, so don't edit it manually.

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
| `UseVsync` | Vertical Sync |
| `DetailMode` | Texture Quality |
| `MaxSmoothedFrameRate` | Framerate Limit |
| `Language` | Language |
| `AllowD3D11` | DirectX 11 Features |
| `PostProcessAAType` | Anti-Aliasing |
| `MultisampleMode` | Anti-Aliasing |
| `MaxAnisotropy` | Anisotropic Filtering |
| `AmbientOcclusion` | Ambient Occlusion |
| `TessellationAdaptivePixelsPerTriangle` | Tessellation Quality |
| `WorldDisplacementMultiplier` | Tessellation Quality |
| `HBAOGamma` | HBAO Intensity |
| `MaxShadowResolution` | Shadow Quality |
| `ShadowDepthBias` | Shadow Quality |
| `DepthOfField` | Depth of Field |
| `MotionBlur` | Motion Blur |
| `CompositeDynamicLights` | Dynamic Lighting |
| `DynamicShadows` | Dynamic Shadows |
| `Distortion` | Distortion |
| `LensFlares` | Lens Flares |
| `Bloom` | Bloom |
| `bAllowLightShafts` | Light Rays |
| `MultiViewSoftShadowLightRadius` | Shadow Softness |
| `MultiViewSoftShadowDepthBiasScale` | MVSS Coverage |
| `ShadowTexelsPerPixel` | Detail Render Distance |
| `TessellationDistance` | Detail Render Distance |
| `PhysXLevel` | Nvidia PhysX |
| `PoolSize` | Texture Memory |
| `MemoryMargin` | Texture Memory |
| `Reflections` | Reflections |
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
| `TEXTUREGROUP_CharacterSpecPower` | Texture Pack Support |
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
| `TEXTUREGROUP_Lightmap` | Texture Pack Support |
| `TEXTUREGROUP_Shadowmap` | Texture Pack Support |
| `TEXTUREGROUP_LightAndShadowMap` | Texture Pack Support |
| `TEXTUREGROUP_RenderTarget` | Texture Pack Support |
| `TEXTUREGROUP_ImageBasedReflection` | Texture Pack Support |
| `TEXTUREGROUP_World_Low` | Texture Pack Support |
| `TEXTUREGROUP_World_Hi` | Texture Pack Support |
| `TEXTUREGROUP_WorldNormalMap_Hi` | Texture Pack Support |
| `TEXTUREGROUP_WorldSpecular_Hi` | Texture Pack Support |

## Values

### [URL]

- `Protocol` = `unreal`
- `Name` = `Player`
- `Map` = `Frontend.umap`
- `LocalMap` = `Frontend.umap`
- `LocalOptions` = `?Game=BmGame.RGIFrontend`
- `TransitionMap` = `Entry`
- `MapExt` = `umap`
- `EXEName` = `BmGame.exe`
- `DebugEXEName` = `DEBUG-BmGame.exe`
- `SaveExt` = `usa`
- `Port` = `7777`
- `PeerPort` = `7778`
- `GameName` = `Batman: Arkham City`
- `GameNameShort` = `Bm`

### [Engine.Engine]

- `NetworkDevice` = `IpDrv.TcpNetDriver`
- `FallbackNetworkDevice` = `IpDrv.TcpNetDriver`
- `ConsoleClassName` = `Engine.Console`
- `GameViewportClientClassName` = `BmGame.RGFxGameViewportClient`
- `LocalPlayerClassName` = `Engine.LocalPlayer`
- `DataStoreClientClassName` = `Engine.DataStoreClient`
- `bAllowMatureLanguage` = `FALSE`
- `GameEngine` = `Engine.GameEngine`
- `EditorEngine` = `UnrealEd.EditorEngine`
- `UnrealEdEngine` = `BmEditor.BmEdEngine`
- `Client` = `WinDrv.WindowsClient`
- `Render` = `Render.Render`
- `Input` = `Engine.Input`
- `Canvas` = `Engine.Canvas`
- `TinyFontName` = `BmFonts.EngineTinyFont`
- `SmallFontName` = `BmFonts.EngineSmallFont`
- `MediumFontName` = `BmFonts.MediumFont`
- `LargeFontName` = `BmFonts.MediumFont`
- `SubtitleFontName` = `BmFonts.EngineSmallFont`
- `WireframeMaterialName` = `EngineDebugMaterials.WireframeMaterial`
- `DefaultMaterialName` = `EngineMaterials.DefaultMaterial`
- `DefaultDecalMaterialName` = `EngineMaterials.DefaultDecalMaterial`
- `DefaultTextureName` = `EngineMaterials.DefaultDiffuse`
- `EmissiveTexturedMaterialName` = `EngineMaterials.EmissiveTexturedMaterial`
- `GeomMaterialName` = `EngineDebugMaterials.GeomMaterial`
- `DefaultFogVolumeMaterialName` = `EngineMaterials.FogVolumeMaterial`
- `TickMaterialName` = `EditorMaterials.Tick_Mat`
- `CrossMaterialName` = `EditorMaterials.Cross_Mat`
- `DefaultUICaretMaterialName` = `EngineMaterials.BlinkingCaret`
- `SceneCaptureReflectActorMaterialName` = `EngineMaterials.ScreenMaterial`
- `SceneCaptureCubeActorMaterialName` = `EngineMaterials.CubeMaterial`
- `ScreenDoorNoiseTextureName` = `EngineMaterials.ScreenDoorNoiseTexture`
- `RandomAngleTextureName` = `EngineMaterials.RandomAngles`
- `RandomNormalTextureName` = `RockEngineMaterials.RockOrderedNormal`
- `RandomMirrorDiscTextureName` = `EngineMaterials.RandomMirrorDisc`
- `WeightMapPlaceholderTextureName` = `EngineMaterials.WeightMapPlaceholderTexture`
- `LightMapDensityTextureName` = `EngineMaterials.DefaultWhiteGrid`
- `LightMapDensityNormalName` = `EngineMaterials.DefaultNormal`
- `LevelColorationLitMaterialName` = `EngineDebugMaterials.LevelColorationLitMaterial`
- `LevelColorationUnlitMaterialName` = `EngineDebugMaterials.LevelColorationUnlitMaterial`
- `LightingTexelDensityName` = `EngineDebugMaterials.MAT_LevelColorationLitLightmapUVs`
- `ShadedLevelColorationUnlitMaterialName` = `EngineDebugMaterials.ShadedLevelColorationUnlitMaterial`
- `ShadedLevelColorationLitMaterialName` = `EngineDebugMaterials.ShadedLevelColorationLitMaterial`
- `RemoveSurfaceMaterialName` = `EngineMaterials.RemoveSurfaceMaterial`
- `VertexColorMaterialName` = `EngineDebugMaterials.VertexColorMaterial`
- `VertexColorViewModeMaterialName_ColorOnly` = `EngineDebugMaterials.VertexColorViewMode_ColorOnly`
- `VertexColorViewModeMaterialName_AlphaAsColor` = `EngineDebugMaterials.VertexColorViewMode_AlphaAsColor`
- `VertexColorViewModeMaterialName_RedOnly` = `EngineDebugMaterials.VertexColorViewMode_RedOnly`
- `VertexColorViewModeMaterialName_GreenOnly` = `EngineDebugMaterials.VertexColorViewMode_GreenOnly`
- `VertexColorViewModeMaterialName_BlueOnly` = `EngineDebugMaterials.VertexColorViewMode_BlueOnly`
- `HeatmapMaterialName` = `EngineDebugMaterials.HeatmapMaterial`
- `BoneWeightMaterialName` = `EngineDebugMaterials.BoneWeightMaterial`
- `TangentColorMaterialName` = `EngineDebugMaterials.TangentColorMaterial`
- `EditorBrushMaterialName` = `EngineMaterials.EditorBrushMaterial`
- `DefaultPhysMaterialName` = `DefaultPhysicalMaterial.DefaultPhysicalMaterial`
- `TextureStreamingBoundsMaterialName` = `EditorMaterials.Utilities.TextureStreamingBounds_MATInst`
- `TerrainErrorMaterialName` = `EngineDebugMaterials.MaterialError_Mat`
- `ProcBuildingSimpleMaterialName` = `EngineBuildings.ProcBuildingSimpleMaterial`
- `BuildingQuadStaticMeshName` = `EngineBuildings.BuildingQuadMesh`
- `ProcBuildingLODColorTexelsPerWorldUnit` = `0.075`
- `ProcBuildingLODLightingTexelsPerWorldUnit` = `0.015`
- `MaxProcBuildingLODColorTextureSize` = `1024`
- `MaxProcBuildingLODLightingTextureSize` = `256`
- `UseProcBuildingLODTextureCropping` = `True`
- `ForcePowerOfTwoProcBuildingLODTextures` = `True`
- `bCombineSimilarMappings` = `True`
- `MaxRMSDForCombiningMappings` = `6.0`
- `ImageReflectionTextureSize` = `1024`
- `TerrainMaterialMaxTextureCount` = `16`
- `TerrainTessellationCheckCount` = `6`
- `TerrainTessellationCheckBorder` = `2.0`
- `TerrainTessellationCheckDistance` = `4096.0`
- `BeginUPTryCount` = `200000`
- `bStaticDecalsEnabled` = `True`
- `bDynamicDecalsEnabled` = `True`
- `bForceStaticTerrain` = `False`
- `LightingOnlyBrightness` = `(R=0.25,G=0.25,B=0.25,A=1.0)`
- `MaxPixelShaderAdditiveComplexityCount` = `1400`
- `TimeBetweenPurgingPendingKillObjects` = `60`
- `bUseTextureStreaming` = `True`
- `bUseBackgroundLevelStreaming` = `True`
- `bSubtitlesEnabled` = `FALSE`
- `bSubtitlesForcedOff` = `FALSE`
- `ScoutClassName` = `BMGame.RBMScout`
- `DefaultPostProcessName` = `PostProcess.PostProcess`
- `DefaultUIScenePostProcessName` = `EngineMaterials.DefaultUIPostProcess`
- `ThumbnailSkeletalMeshPostProcessName` = `PostProcess.RockDefaultThumbnailPostProcess`
- `ThumbnailParticleSystemPostProcessName` = `PostProcess.RockDefaultThumbnailPostProcess`
- `ThumbnailMaterialPostProcessName` = `PostProcess.RockDefaultThumbnailPostProcess`
- `DefaultSoundName` = ``
- `bOnScreenKismetWarnings` = `FALSE`
- `bEnableKismetLogging` = `FALSE`
- `bAllowDebugViewmodesOnConsoles` = `FALSE`
- `CameraRotationThreshold` = `45.0`
- `CameraTranslationThreshold` = `10000`
- `PrimitiveProbablyVisibleTime` = `8.0`
- `PercentUnoccludedRequeries` = `0.125`
- `MaxOcclusionPixelsFraction` = `0.001`
- `MinTextureDensity` = `0.0`
- `IdealTextureDensity` = `13.0`
- `MaxTextureDensity` = `55.0`
- `MinLightMapDensity` = `0.0`
- `IdealLightMapDensity` = `1.0`
- `MaxLightMapDensity` = `3.0`
- `RenderLightMapDensityGrayscaleScale` = `1.0`
- `RenderLightMapDensityColorScale` = `1.0`
- `bRenderLightMapDensityGrayscale` = `true`
- `LightMapDensityVertexMappedColor` = `(R=0.65,G=0.65,B=0.25,A=1.0)`
- `LightMapDensitySelectedColor` = `(R=1.0,G=0.2,B=1.0,A=1.0)`
- `ClothingOffset` = `0.4`
- `DemoRecordingDevice` = `Engine.DemoRecDriver`
- `bPauseOnLossOfFocus` = `TRUE`
- `MaxFluidNumVerts` = `1048576`
- `FluidSimulationTimeLimit` = `30.0`
- `MaxParticleResize` = `0`
- `MaxParticleResizeWarn` = `0`
- `bCheckParticleRenderSize` = `True`
- `MaxParticleVertexMemory` = `131972`
- `NetClientTicksPerSecond` = `200`
- `MaxTrackedOcclusionIncrement` = `0.10`
- `TrackedOcclusionStepSize` = `0.10`
- `MipFadeInSpeed0` = `0.3`
- `MipFadeOutSpeed0` = `0.1`
- `MipFadeInSpeed1` = `2.0`
- `MipFadeOutSpeed1` = `1.0`
- `PhysXGpuHeapSize` = `64`
- `PhysXMeshCacheSize` = `8`
- `HACK_UseTickFrequency` = `FALSE`
- `HACK_EnableDMC` = `FALSE`
- `bShouldGenerateSimpleLightmaps` = `False`
- `bSmoothFrameRate` = `TRUE`
- `MinSmoothedFrameRate` = `22`
- `DefaultSelectedMaterialColor` = `(R=0.04,G=0.02,B=0.24,A=1.0)`
- `DefaultHoveredMaterialColor` = `(R=0.02,G=0.02,B=0.02,A=1.0)`
- `bEnableOnScreenDebugMessages` = `true`
- `AllowScreenDoorFade` = `False`
- `IgnoreSimulatedFuncWarnings` = `Tick`
- `RandomNormalTextureName2` = `RockEngineMaterials.RockOrderedNormal`
- `AtmosphericNoiseTextureName` = `PostProcess.AtmosphericNoiseSlices`
- `PostProcessNoiseTextureName` = `PostProcess.PostProcessNoise`
- `bEnableColorClear` = `TRUE`
- `AllowTargetingSM2` = `FALSE`
- `AdditionalFontNames` = `BmFonts.MediumFont`
- `PersistentDebugDataClassName` = `BMGame.RPersistentDebugData`
- `AutoInsertURL` = `BatEntry?Area=`
- `AllowShadowVolumes` = `FALSE`
- `ForceShaderModel2` = `FALSE`
- `bPhysXPatched` = `True`

### [Engine.StreamingMovies]

- `RenderPriorityPS3` = `1001`
- `SuspendGameIO` = `False`

### [Engine.ISVHacks]

- `bInitializeShadersOnDemand` = `True`
- `DisableATITextureFilterOptimizationChecks` = `True`
- `UseMinimalNVIDIADriverShaderOptimization` = `True`
- `PumpWindowMessagesWhenRenderThreadStalled` = `False`

### [Engine.GameEngine]

- `MaxDeltaTime` = `0.0416666`
- `DownloadableContentManagerClassName` = `BmGame.RDownloadableContentManager`
- `bSmoothFrameRate` = `TRUE`
- `MinSmoothedFrameRate` = `24`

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
- `bFullyCompressStartupPackages` = `FALSE`

### [Engine.PackagesToForceCookPerMap]

- `Map` = `FrontEnd`

### [Core.System]

- `MaxObjectsNotConsideredByGC` = `0`
- `SizeOfPermanentObjectPool` = `11600000`
- `StaleCacheDays` = `30`
- `MaxStaleCacheSize` = `10`
- `MaxOverallCacheSize` = `30`
- `PackageSizeSoftLimit` = `900`
- `AsyncIOBandwidthLimit` = `0`
- `CachePath` = `..\..\BmGame\Cache`
- `CacheExt` = `.uxx`
- `ScriptPaths` = `..\..\BmGame\Script`
- `FRScriptPaths` = `..\..\BmGame\ScriptFinalRelease`
- `ScreenShotPath` = `..\..\BmGame\ScreenShots`
- `SaveLocalizedCookedPackagesInSubdirectories` = `FALSE`
- `TextureFileCacheExtension` = `tfc`
- `bDisablePromptToRebuildScripts` = `FALSE`
- `SavePath` = `..\..\BmGame\Save`
- `SeekFreePCPaths` = `..\..\BmGame\CookedPCConsole`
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

### [IpDrv.TcpNetDriver]

- `AllowDownloads` = `True`
- `AllowPeerConnections` = `False`
- `AllowPeerVoice` = `False`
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

- `MemoryLoss` = `0`
- `HysteresisLimit` = `15`
- `DropMipLevelsLimit` = `12`
- `StopIncreasingLimit` = `12`
- `StopStreamingLimit` = `8`
- `MinEvictSize` = `8`
- `MinFudgeFactor` = `1`
- `FudgeFactorIncreaseRateOfChange` = `0.5`
- `FudgeFactorDecreaseRateOfChange` = `-0.4`
- `MinRequestedMipsToConsider` = `11`
- `MinTimeToGuaranteeMinMipCount` = `2`
- `MaxTimeToGuaranteeMinMipCount` = `12`
- `UseTextureFileCache` = `True`
- `LoadMapTimeLimit` = `0`
- `LightmapStreamingFactor` = `0.04`
- `ShadowmapStreamingFactor` = `0.04`
- `MaxLightmapRadius` = `2000.0`
- `AllowStreamingLightmaps` = `False`
- `TextureFileCacheBulkDataAlignment` = `1`
- `UsePriorityStreaming` = `True`
- `bAllowSwitchingStreamingSystem` = `False`
- `UseDynamicStreaming` = `True`
- `bEnableAsyncDefrag` = `False`
- `bEnableAsyncReallocation` = `False`
- `MaxDefragRelocations` = `256`
- `MaxDefragDownShift` = `128`

### [StreamByURL]

- `PostLoadPause` = `6.0`

### [UnrealEd.EditorEngine]

- `LocalPlayerClassName` = `UnrealEd.EditorPlayer`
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
- `FOVAngle` = `70.000000`
- `GodMode` = `True`
- `AutoSaveDir` = `..\..\BmGame\Autosaves`
- `InvertwidgetZAxis` = `True`
- `UseAxisIndicator` = `True`
- `MatineeCurveDetail` = `0.1`
- `Client` = `WinDrv.WindowsClient`
- `CurrentGridSz` = `4`
- `bUseMayaCameraControls` = `True`
- `bPrefabsLocked` = `True`
- `HeightMapExportClassName` = `TerrainHeightMapExporterTextT3D`
- `EditPackagesInPath` = `..\..\Development\Src`
- `bBuildReachSpecs` = `FALSE`
- `bCustomCameraAlignEmitter` = `TRUE`
- `CustomCameraAlignEmitterDistance` = `100.0`
- `bDrawSocketsInGMode` = `FALSE`
- `bSmoothFrameRate` = `FALSE`
- `MinSmoothedFrameRate` = `5`
- `EditPackagesOutPath` = `..\..\BmGame\Script`
- `FRScriptOutputPath` = `..\..\BmGame\Script`
- `InEditorGameURLOptions` = ``
- `LevelViewFOVAngle` = `90.000000`

### [UnrealEd.UnrealEdEngine]

- `AutoSaveIndex` = `0`
- `ScoutClassName` = `BMGame.RBMScout`

### [Engine.DataStoreClient]

- `PlayerDataStoreClassNames` = `Engine.UIDataStore_OnlinePlayerData`

### [DevOptions.Shaders]

- `AutoReloadChangedShaders` = `True`
- `bAllowMultiThreadedShaderCompile` = `False`
- `bAllowDistributedShaderCompile` = `False`
- `NumUnusedShaderCompilingThreads` = `1`
- `ThreadedShaderCompileThreshold` = `1`
- `MaxShaderJobBatchSize` = `30`
- `bDumpShaderPDBs` = `False`
- `bPromptToRetryFailedShaderCompiles` = `False`
- `bDebugDump` = `False`

### [DevOptions.Debug]

- `ShowSelectedLightmap` = `False`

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
- `LogTimes` = `True`

### [AnimationCompression]

- `CompressCommandletVersion` = `2	// Bump this up to trigger full recompression. Otherwise only new animations imported will be recompressed.`
- `DefaultCompressionAlgorithm` = `AnimationCompressionAlgorithm_RemoveTrivialKeys`
- `TranslationCompressionFormat` = `0`
- `RotationCompressionFormat` = `0`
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
- `LanPacketPlatformMask` = `1`
- `LanGameUniqueId` = `0x4D5707DB`

### [Engine.StaticMeshCollectionActor]

- `bCookOutStaticMeshActors` = `TRUE`
- `MaxStaticMeshComponents` = `25`

### [Engine.StaticLightCollectionActor]

- `bCookOutStaticLightActors` = `TRUE`
- `MaxLightComponents` = `100`

### [LiveSock]

- `bUseVDP` = `True`
- `bUseSecureConnections` = `false`
- `MaxDgramSockets` = `64`
- `MaxStreamSockets` = `16`
- `DefaultRecvBufsizeInK` = `256`
- `DefaultSendBufsizeInK` = `256`
- `SystemLinkPort` = `14000`

### [TaskPerfTracking]

- `bUseTaskPerfTracking` = `FALSE`

### [TaskPerfMemDatabase]

- `bUseTaskPerfMemDatabase` = `FALSE`

### [MemoryPools]

- `FLightPrimitiveInteractionInitialBlockSize` = `512`
- `FModShadowPrimitiveInteractionInitialBlockSize` = `512`

### [SystemSettings]

- `bUseMaxQualityMode` = `False`
- `StaticDecals` = `True`
- `DynamicDecals` = `True`
- `UnbatchedDecals` = `True`
- `DecalCullDistanceScale` = `1.000000`
- `DynamicLights` = `True`
- `LightEnvironmentShadows` = `True`
- `SHSecondaryLighting` = `True`
- `DirectionalLightmaps` = `True`
- `MotionBlurPause` = `True`
- `MotionBlurSkinning` = `1`
- `HBAORadius` = `2.000000`
- `HBAOAngleBias` = `10.000000`
- `HBAOBlurSharpness` = `8.000000`
- `HBAOStepSize` = `2`
- `RockAOApplyFarCull` = `0.998000`
- `FilteredDistortion` = `True`
- `DropParticleDistortion` = `False`
- `bAllowDownsampledTranslucency` = `False`
- `NVParticleDownsamplingThreshold` = `100.000000`
- `DefaultUIDepth` = `1.000000`
- `bAllowMatineeStereoConvergence` = `True`
- `SpeedTreeLeaves` = `True`
- `SpeedTreeFronds` = `True`
- `OnlyStreamInTextures` = `False`
- `FogVolumes` = `True`
- `FloatingPointRenderTargets` = `True`
- `OneFrameThreadLag` = `True`
- `UpscaleScreenPercentage` = `True`
- `AllowD3D10` = `False`
- `AllowRadialBlur` = `True`
- `AllowSubsurfaceScattering` = `False`
- `SkeletalMeshLODBias` = `0`
- `ParticleLODBias` = `0`
- `ShadowFilterQualityBias` = `0`
- `MaxMultisamples` = `1`
- `MinShadowResolution` = `16`
- `MinPreShadowResolution` = `8`
- `MaxWholeSceneDominantShadowResolution` = `1344`
- `ShadowFadeResolution` = `32`
- `PreShadowFadeResolution` = `16`
- `ShadowFadeExponent` = `1.000000`
- `ScreenPercentage` = `100.000000`
- `SceneCaptureStreamingMultiplier` = `1.000000`
- `PreShadowResolutionFactor` = `0.500000`
- `bEnableVSMShadows` = `False`
- `bEnableBranchingPCFShadows` = `False`
- `bAllowHardwareShadowFiltering` = `False`
- `bAllowBetterModulatedShadows` = `False`
- `bEnableForegroundShadowsOnWorld` = `False`
- `bEnableForegroundSelfShadowing` = `False`
- `bAllowWholeSceneDominantShadows` = `False`
- `ShadowFilterRadius` = `2.000000`
- `ShadowSlopeScaleDepthBias` = `0.000000`
- `CSMSplitPenumbraScale` = `0.500000`
- `CSMSplitSoftTransitionDistanceScale` = `4.000000`
- `CSMSplitDepthBiasScale` = `0.500000`
- `UnbuiltWholeSceneDynamicShadowRadius` = `20000.000000`
- `UnbuiltNumWholeSceneDynamicShadowCascades` = `3`
- `WholeSceneShadowUnbuiltInteractionThreshold` = `50`
- `bAllowFracturedDamage` = `True`
- `NumFracturedPartsScale` = `1.000000`
- `FractureDirectSpawnChanceScale` = `1.000000`
- `FractureRadialSpawnChanceScale` = `1.000000`
- `FractureCullDistanceScale` = `1.000000`
- `bForceCPUAccessToGPUSkinVerts` = `false`
- `bDisableSkeletalInstanceWeights` = `false`
- `ApexClothingAvgSimFrequencyWindow` = `60`
- `MobileFlashRedForUncachedShaders` = `False`
- `ApexLODResourceBudget` = `100000.000000`
- `ApexDestructionMaxChunkIslandCount` = `150`
- `ApexDestructionMaxChunkSeparationLOD` = `1.000000`
- `TEXTUREGROUP_MobileFlattened` = `(MinLODSize=1,MaxLODSize=4096,LODBias=0,MinMagFilter=Aniso,MipFilter=Point,MipGenSettings=TMGS_SimpleAverage)`
- `TEXTUREGROUP_ProcBuilding_Face` = `(MinLODSize=256,MaxLODSize=4096,LODBias=0,MinMagFilter=Aniso,MipFilter=Point,MipGenSettings=TMGS_SimpleAverage)`
- `TEXTUREGROUP_ProcBuilding_LightMap` = `(MinLODSize=256,MaxLODSize=4096,LODBias=0,MinMagFilter=Aniso,MipFilter=Point,MipGenSettings=TMGS_SimpleAverage)`
- `TEXTUREGROUP_Terrain_Heightmap` = `(MinLODSize=1,MaxLODSize=4096,LODBias=0,MinMagFilter=Aniso,MipFilter=Point,MipGenSettings=TMGS_SimpleAverage)`
- `TEXTUREGROUP_Terrain_Weightmap` = `(MinLODSize=1,MaxLODSize=4096,LODBias=0,MinMagFilter=Aniso,MipFilter=Point,MipGenSettings=TMGS_SimpleAverage)`
- `DisableLightEnvironments` = `False`
- `DisableForceDynamicLighting` = `False`
- `AmbientShadowColor` = `(R=0.0,G=0.0,B=0.0)`
- `MinShadowAngle` = `0.0`
- `DisableSphericalHarmonicLights` = `False`
- `EffectsLevel` = `3`
- `TEXTUREGROUP_ColorLookupTable` = `(MinLODSize=1,MaxLODSize=4096,LODBias=0,MinMagFilter=Aniso,MipFilter=Point,MipGenSettings=TMGS_SimpleAverage)`

### [SystemSettingsEditor]

- `TEXTUREGROUP_ProcBuilding_Face` = `(MinLODSize=2048,MaxLODSize=4096,LODBias=0,MinMagFilter=aniso,MipFilter=point)`
- `TEXTUREGROUP_ProcBuilding_LightMap` = `(MinLODSize=256,MaxLODSize=4096,LODBias=0,MinMagFilter=aniso,MipFilter=point)`

### [SystemSettingsSplitScreen2]

- `bAllowWholeSceneDominantShadows` = `False`

### [SystemSettingsMobile]

- `BasedOn` = `SystemSettings`
- `DirectionalLightmaps` = `False`
- `DynamicLights` = `False`
- `SHSecondaryLighting` = `False`
- `StaticDecals` = `True`
- `DynamicDecals` = `False`
- `UnbatchedDecals` = `False`
- `MotionBlurPause` = `FALSE`
- `FilteredDistortion` = `FALSE`
- `DropParticleDistortion` = `TRUE`
- `FloatingPointRenderTargets` = `FALSE`
- `bAllowBetterModulatedShadows` = `FALSE`

### [SystemSettingsMobileTextureBias]

- `BasedOn` = `SystemSettingsMobile`
- `TEXTUREGROUP_MobileFlattened` = `(MinLODSize=1,MaxLODSize=4096,LODBias=1,MinMagFilter=aniso,MipFilter=point)`
- `TEXTUREGROUP_ProcBuilding_Face` = `(MinLODSize=1,MaxLODSize=1024,LODBias=1,MinMagFilter=aniso,MipFilter=point)`
- `TEXTUREGROUP_ProcBuilding_LightMap` = `(MinLODSize=1,MaxLODSize=256,LODBias=1,MinMagFilter=aniso,MipFilter=point)`
- `TEXTUREGROUP_Terrain_Heightmap` = `(MinLODSize=1,MaxLODSize=4096,LODBias=1,MinMagFilter=aniso,MipFilter=point)`
- `TEXTUREGROUP_Terrain_Weightmap` = `(MinLODSize=1,MaxLODSize=4096,LODBias=1,MinMagFilter=aniso,MipFilter=point)`

### [SystemSettingsIPhone3GS]

- `BasedOn` = `SystemSettingsMobileTextureBias`
- `MobileEnableMSAA` = `True`

### [SystemSettingsIPhone4]

- `BasedOn` = `SystemSettingsMobile`
- `MobileContentScaleFactor` = `2.0`

### [SystemSettingsIPodTouch4]

- `BasedOn` = `SystemSettingsMobileTextureBias`
- `MobileContentScaleFactor` = `2.0`

### [SystemSettingsIPad]

- `BasedOn` = `SystemSettingsMobileTextureBias`
- `MobileFeatureLevel` = `1`
- `MobileFog` = `False`
- `MobileSpecular` = `False`
- `MobileBumpOffset` = `False`
- `MobileNormalMapping` = `False`
- `MobileEnvMapping` = `False`
- `MobileRimLighting` = `False`
- `MobileContentScaleFactor` = `0.9375`

### [Engine.PhysicsLODVerticalEmitter]

- `ParticlePercentage` = `100`

### [Engine.OnlineSubsystem]

- `NamedInterfaceDefs` = `(InterfaceName="RecentPlayersList",InterfaceClassName="Engine.OnlineRecentPlayersList")`
- `AsyncMinCompletionTime` = `0.0`

### [Engine.OnlineRecentPlayersList]

- `MaxRecentPlayers` = `100`
- `MaxRecentParties` = `5`

### [VoIP]

- `VolumeThreshold` = `0.2`
- `bHasVoiceEnabled` = `true`

### [FullScreenMovie]

- `bForceNoMovies` = `FALSE`
- `StartupMovies` = `Startup.swf`

### [IPDrv.WebConnection]

- `MaxValueLength` = `512`
- `MaxLineLength` = `4096`

### [IPDrv.WebServer]

- `ListenPort` = `80`
- `MaxConnections` = `18`
- `ExpirationSeconds` = `86400`
- `bEnabled` = `false`

### [IPDrv.WebResponse]

- `IncludePath` = `/Web`
- `CharSet` = `iso-8859-1`

### [AnimNotify]

- `Trail_MaxSampleRate` = `200.0`

### [Engine.UIDataStore_OnlinePlayerData]

- `PartyChatProviderClassName` = `Engine.UIDataProvider_OnlinePartyChatList`
- `ProfileSettingsClassName` = `BmGame.RProfileSettings`

### [Engine.LocalPlayer]

- `AspectRatioAxisConstraint` = `AspectRatio_MaintainXFOV`

### [MobileSupport]

- `bShouldCachePVRTCTextures` = `False`
- `bShouldFlattenMaterials` = `False`
- `FlattenedTextureResolutionBias` = `1`
- `UDKRemotePort` = `41765`
- `UDKRemotePortPIE` = `41766`

### [Engine.GameViewportClient]

- `bDebugNoGFxUI` = `FALSE`
- `bUseHardwareCursorWhenWindowed` = `TRUE`

### [Engine.ApexDestructibleActor]

- `DamageParamsObjectName` = `BmDamageMap`

### [Engine.RockMergeLevels]

- `IncludeIfAllMatch` = `OW_`
- `FarLODMerge1` = `OW_A6 OW_A7 OW_A8 OW_A9`
- `FarLODMerge2` = `OW_B2 OW_B4 OW_B7`
- `FarLODMerge3` = `OW_C1 OW_C4 OW_C6`
- `FarLODMerge4` = `OW_C2 OW_C3 OW_C7`
- `FarLODMerge5` = `OW_E3 OW_E4 OW_E6`
- `FarLODMerge6` = `OW_R1 OW_R2 OW_R3`
- `FarLODMerge7` = `OW_R5 OW_R6 OW_R7 OW_R8`
- `FarLODMerge8` = `OW_RC1 OW_RC2`
- `FarLODMerge9` = `OW_RC4 OW_RC5`
- `FarLODMerge10` = `OW_A1 OW_A2 OW_A3 OW_A4 OW_A5 OW_B0 OW_B1 OW_B3 OW_B5 OW_B6 OW_C5 OW_E1 OW_E2 OW_E5`

### [BmEditor.BmEdEngine]

- `bShowBrushMarkerPolys` = `True`
- `bAllowNearDepthOverrideInMatinee` = `False`

### [BmGameInfoSummary]

- `ClassName` = `BmGame.RGameInfo`
- `GameAcronym` = `EX`
- `MapPrefix` = `EX`
- `bIsTeamGame` = `False`
- `GameName` = `Batman`
- `Description` = `Batman`

### [Metrics]

- `bRecordMetrics` = `true`
- `bPopupQuestions` = `false`

### [OnlineSubsystemSteamworks.OnlineSubsystemSteamworks]

- `bUseVAC` = `true`
- `GameDir` = `Batman2`
- `GameVersion` = `1.1.0.0`
- `Region` = `255`
- `CurrentNotificationPosition` = `8`
- `ResetStats` = `0`

### [AppCompat]

- `MeasuredCPUScore` = `57.331200`
- `CompatLevelComposite` = `4`
- `CompatLevelCPU` = `5`
- `CompatLevelGPU` = `4`
