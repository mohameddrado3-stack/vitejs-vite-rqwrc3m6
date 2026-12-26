import { readdir, readFile } from 'node:fs/promises';
import path from 'node:path';

const root = path.resolve('UnityProject');
const errors = [];
const files = [];

async function walk(directory) {
  let entries;
  try { entries = await readdir(directory, { withFileTypes: true }); }
  catch { return; }
  for (const entry of entries) {
    const fullPath = path.join(directory, entry.name);
    if (entry.isDirectory()) await walk(fullPath);
    else if (entry.isFile() && entry.name.endsWith('.cs')) files.push(fullPath);
  }
}

function checkDelimiters(source, file) {
  const expected = { ')': '(', ']': '[', '}': '{' };
  const stack = [];
  let state = 'code';
  let escaped = false;

  for (let i = 0; i < source.length; i++) {
    const c = source[i];
    const next = source[i + 1];

    if (state === 'line') { if (c === '\n') state = 'code'; continue; }
    if (state === 'block') {
      if (c === '*' && next === '/') { state = 'code'; i++; }
      continue;
    }
    if (state === 'string' || state === 'char') {
      if (escaped) { escaped = false; continue; }
      if (c === '\\') { escaped = true; continue; }
      if ((state === 'string' && c === '"') || (state === 'char' && c === "'")) state = 'code';
      continue;
    }

    if (c === '/' && next === '/') { state = 'line'; i++; continue; }
    if (c === '/' && next === '*') { state = 'block'; i++; continue; }
    if (c === '"') { state = 'string'; continue; }
    if (c === "'") { state = 'char'; continue; }
    if ('([{'.includes(c)) stack.push({ value: c, index: i });
    else if (')]}'.includes(c)) {
      const top = stack.pop();
      if (!top || top.value !== expected[c]) {
        errors.push(path.relative(process.cwd(), file) + ': unexpected ' + c + ' at ' + i);
        return;
      }
    }
  }

  if (state === 'block' || state === 'string' || state === 'char')
    errors.push(path.relative(process.cwd(), file) + ': unterminated comment or literal');
  if (stack.length)
    errors.push(path.relative(process.cwd(), file) + ': unclosed delimiter ' + stack[stack.length - 1].value);
}

try {
  const manifest = JSON.parse(await readFile(path.join(root, 'Packages/manifest.json'), 'utf8'));
  const deps = manifest.dependencies || {};
  for (const name of ['com.unity.inputsystem', 'com.unity.render-pipelines.universal', 'com.unity.ugui'])
    if (!deps[name]) errors.push('Missing Unity package dependency: ' + name);
  if (deps['com.unity.inputsystem'] !== '1.20.2')
    errors.push('Input System package must be pinned to 1.20.2.');
  if (deps['com.unity.render-pipelines.universal'] !== '17.7.0')
    errors.push('URP package must be pinned to 17.7.0.');
  const vrmPackages = {
    'com.vrmc.gltf': 'https://github.com/vrm-c/UniVRM.git?path=/Packages/UniGLTF#v0.131.4',
    'com.vrmc.univrm': 'https://github.com/vrm-c/UniVRM.git?path=/Packages/VRM#v0.131.4',
    'com.vrmc.vrm': 'https://github.com/vrm-c/UniVRM.git?path=/Packages/VRM10#v0.131.4'
  };
  for (const [name, expected] of Object.entries(vrmPackages))
    if (deps[name] !== expected) errors.push(name + ' must be pinned to UniVRM v0.131.4.');
} catch (error) {
  errors.push('Invalid Unity package manifest: ' + error.message);
}

try {
  const version = await readFile(path.join(root, 'ProjectSettings/ProjectVersion.txt'), 'utf8');
  if (!/^m_EditorVersion:\s*6000\.7\.0f1\s*$/m.test(version))
    errors.push('Unity Editor must be pinned to 6000.7.0f1.');
} catch {
  errors.push('Unity ProjectVersion.txt is missing.');
}

await walk(path.join(root, 'Assets'));
for (const file of files) {
  const source = await readFile(file, 'utf8');
  checkDelimiters(source, file);
  const relative = path.relative(root, file).split(path.sep).join('/');
  if (!relative.startsWith('Assets/THE_SHADE/Editor/') && /\busing\s+UnityEditor\b/.test(source))
    errors.push(relative + ': UnityEditor namespace is referenced by runtime code.');
  if (/\bNotImplementedException\b/.test(source))
    errors.push(relative + ': NotImplementedException remains in source.');
}

const requiredFiles = [
  'Assets/THE_SHADE/Scripts/Player/VrmHeroRuntimeLoader.cs',
  'Assets/THE_SHADE/Editor/HeroCharacterImportWizard.cs',
  'Assets/THE_SHADE/Editor/CharacterPackInstaller.cs',
  'Assets/THE_SHADE/Scripts/Player/CharacterAnimatorBridge.cs',
  'Assets/THE_SHADE/Scripts/Player/Vrm10BlinkDriver.cs',
  'Assets/THE_SHADE/Scripts/Player/CharacterAnimationEventRelay.cs',
  'Assets/THE_SHADE/Scripts/Performance/LandscapeOrientationLock.cs',
  'Assets/THE_SHADE/Scripts/Camera/OrbitCameraRig.cs',
  'Assets/THE_SHADE/Scripts/Boot/DrownedObservatoryRuntimeBuilder.cs',
  'Assets/THE_SHADE/Scripts/UI/MobileGameHUD.cs',
  'Assets/THE_SHADE/Editor/DrownedObservatorySceneInstaller.cs',
  'Assets/THE_SHADE/Editor/AltarRuinsTexturePostprocessor.cs',
  'Assets/THE_SHADE/Scripts/Puzzle/ShadowPuzzleReceiver.cs',
  'Assets/THE_SHADE/Editor/SceneQualityValidator.cs',
  'Assets/THE_SHADE/Editor/AndroidBuildGuard.cs',
  'Assets/THE_SHADE/Editor/AndroidProjectConfigurator.cs',
  'Assets/THE_SHADE/Editor/RuntimeVrmAnimatorBuilder.cs',
  'Assets/THE_SHADE/Editor/AndroidReleaseReadinessGate.cs',
  'Assets/THE_SHADE/Scripts/Player/VrmNpcRuntimeLoader.cs',
  'Assets/THE_SHADE/Scripts/World/StoryNpcInteraction.cs',
  'Assets/THE_SHADE/Scripts/World/RegionExitTrigger.cs',
  'Assets/THE_SHADE/Scripts/Audio/FootstepAudio.cs',
  'Assets/THE_SHADE/Scripts/Audio/ProceduralSoundLibrary.cs',
  'Assets/THE_SHADE/Scripts/World/ProceduralStoneSurfaceFactory.cs',
  'Assets/THE_SHADE/Scripts/Input/MobileInputState.cs',
  'Assets/THE_SHADE/Scripts/Input/PlayerInputRouter.cs',
  'Assets/THE_SHADE/Scripts/Player/ThirdPersonMotor.cs',
  'Assets/THE_SHADE/Scripts/Performance/PerformanceDiagnosticsOverlay.cs'
];

for (const relative of requiredFiles) {
  try {
    const source = await readFile(path.join(root, relative), 'utf8');
    if (relative.endsWith('VrmHeroRuntimeLoader.cs')) {
      for (const token of ['canLoadVrm0X: true', 'UrpVrm10MaterialDescriptorGenerator', 'targetVisualHeight', 'StreamingAssets'])
        if (!source.includes(token)) errors.push(relative + ': missing VRM/URP/scale integration token ' + token);
    }
    if (relative.endsWith('AndroidBuildGuard.cs') && !source.includes('UIOrientation.Landscape'))
      errors.push(relative + ': landscape orientation build guard is missing.');
    if (relative.endsWith('AndroidProjectConfigurator.cs') && !source.includes('UIOrientation.LandscapeLeft'))
      errors.push(relative + ': landscape orientation default is missing.');
    if (relative.endsWith('AndroidProjectConfigurator.cs')
      && (!source.includes('allowedAutorotateToPortrait = false')
        || !source.includes('allowedAutorotateToPortraitUpsideDown = false')))
      errors.push(relative + ': portrait autorotation must be explicitly disabled.');
    if (relative.endsWith('AndroidBuildGuard.cs')
      && (!source.includes('allowedAutorotateToPortrait') || !source.includes('allowedAutorotateToPortraitUpsideDown')))
      errors.push(relative + ': portrait autorotation validation is incomplete.');
    if (relative.endsWith('CharacterAnimatorBridge.cs') && (!source.includes('OnAnimatorIK') || !source.includes('RaycastNonAlloc')))
      errors.push(relative + ': grounded foot IK implementation is incomplete.');
    if (relative.endsWith('Vrm10BlinkDriver.cs')
      && (!source.includes('ExpressionPreset.blink') || !source.includes('SetWeight') || !source.includes('OnDisable')))
      errors.push(relative + ': natural VRM blink expression driver is incomplete.');
    if (relative.endsWith('CharacterAnimationEventRelay.cs')
      && (!source.includes('AnimationEvent_LeftFootstep') || !source.includes('AnimationEvent_RightFootstep')
        || !source.includes('GetComponentInParent<FootstepAudio>')))
      errors.push(relative + ': Animator footstep event relay is incomplete.');
    if (relative.endsWith('LandscapeOrientationLock.cs')
      && (!source.includes('RuntimeInitializeOnLoadMethod') || !source.includes('ScreenOrientation.AutoRotation')
        || !source.includes('Screen.autorotateToPortrait = false')))
      errors.push(relative + ': runtime landscape orientation lock is incomplete.');
    if (relative.endsWith('OrbitCameraRig.cs') && !source.includes('TryResolveTransitionPath'))
      errors.push(relative + ': camera transition collision sweep is missing.');
    if (relative.endsWith('DrownedObservatoryRuntimeBuilder.cs')) {
      const required = [
        'RuntimeInitializeOnLoadMethod',
        'BuildPlayableRegion()',
        'BuildEnvironment()',
        'BuildPuzzleLight()',
        'BuildShadowReceiver()',
        'BuildPlayer()',
        'BuildConsole()',
        'BuildGate()',
        'MobileGameHUD',
        'ConfigureReceivers',
        'ConvertImportedMaterials',
        'TrySpawnImportedPrefab',
        'eventSystem.GetComponent<InputSystemUIInputModule>()',
        'canvas.GetComponent<GraphicRaycaster>()'
      ];
      for (const token of required)
        if (!source.includes(token)) errors.push(relative + ': missing playable-region integration token ' + token);
    }
    if (relative.endsWith('AltarRuinsTexturePostprocessor.cs')
      && (!source.includes('ASTC_6x6')
        || !source.includes('ASTC_8x8')
        || !source.includes('streamingMipmaps = true')
        || !source.includes('SetPlatformTextureSettings(android)')
        || !source.includes('maxTextureSize = Mathf.Min(android.maxTextureSize')))
      errors.push(relative + ': Android texture import policy must preserve desktop sources and apply ASTC/streaming limits only to Android.');
    if (relative.endsWith('MobileInputState.cs')
      && (!source.includes('RotateLight(int step)')
        || !source.includes('ConsumeLightRotation()')))
      errors.push(relative + ': mobile input state must provide buffered light rotation.');
    if (relative.endsWith('PlayerInputRouter.cs')
      && (!source.includes('keyboard.qKey.wasPressedThisFrame')
        || !source.includes('keyboard.eKey.wasPressedThisFrame')
        || !source.includes('keyboard.fKey.wasPressedThisFrame')
        || !source.includes('ConsumeLightRotation()')))
      errors.push(relative + ': desktop light controls Q/E and F interaction are not wired.');
    if (relative.endsWith('ThirdPersonMotor.cs')
      && (!source.includes('event Action<int> LightRotationRequested')
        || !source.includes('LightRotationRequested?.Invoke(lightRotationStep)')))
      errors.push(relative + ': player motor must forward light rotation input to the active puzzle.');
    if (relative.endsWith('DrownedObservatoryRuntimeBuilder.cs')
      && (!source.includes('playerMotor.LightRotationRequested += RotatePuzzleLight')
        || !source.includes('lightNeedle.localRotation')
        || !source.includes('HandlePuzzleSolved()')
        || !source.includes('OBJECTIVE: Restore the First Seal')
        || !source.includes('Quaternion.Euler(18f, 50f, 0f)')
        || !source.includes('hud.SetShadowProgress(receiver.ShadowCoverage, receiver.RequiredShadowCoverage, receiver.IsActive)')
        || !source.includes('lightNeedle.localRotation = Quaternion.Euler(0f, initialLightYaw, 0f)')
        || !source.includes('triggerBody.isKinematic = true')))
      errors.push(relative + ': first mission must start unsolved, show live shadow progress, align the console dial, and use a reliable exit trigger.');
    if (relative.endsWith('MobileGameHUD.cs')) {
      const required = [
        'EnhancedTouchSupport.Enable()',
        'Touch.activeTouches',
        'MobileInputState.MoveAxis',
        'MobileInputState.AddLookDelta',
        'MobileInputState.PressJump()',
        'MobileInputState.PressInteract()',
        'MobileInputState.SetSprintHeld(true)',
        'ApplyPinch()',
        'BuildVisualHierarchy()',
        'CreateTouchButton(',
        'UpdateJoystickVisual()',
        'CanvasScaler',
        'Screen.safeArea'
      ];
      for (const token of required)
        if (!source.includes(token)) errors.push(relative + ': missing multitouch HUD token ' + token);
    }
    if (relative.endsWith('CharacterPackInstaller.cs')) {
      const required = [
        'ZipArchiveMode.Read',
        'Assets/StreamingAssets/Characters',
        'IsValidVrm(byte[] bytes',
        '0x4E4F534A',
        'VRMC_vrm',
        'CharacterCatalog.json',
        'SHA256.Create()',
        'ValidateInstalledFiles()',
        'CharacterBackups'
      ];
      for (const token of required)
        if (!source.includes(token)) errors.push(relative + ': safe VRM ZIP import and integrity validation are incomplete (' + token + ').');
    }
    if (relative.endsWith('AndroidReleaseReadinessGate.cs')) {
      const required = [
        'IPreprocessBuildWithReport',
        'OnPreprocessBuild(BuildReport report)',
        'BuildOptions.Development',
        'BuildFailedException',
        'PlayerSettings.GetScriptingBackend',
        'AndroidArchitecture.ARM64',
        'UIOrientation.LandscapeLeft',
        'UniversalRenderPipelineAsset',
        'Alloy.vrm',
        'Digital.vrm',
        'Altered.vrm',
        'Xzander.vrm',
        'Altar Ruins Free package is not imported'
      ];
      for (const token of required)
        if (!source.includes(token)) errors.push(relative + ': Android Release readiness gate is incomplete (' + token + ').');
    }
    if (relative.endsWith('DrownedObservatorySceneInstaller.cs')
      && (!source.includes('BuildProfile.GetActiveBuildProfile()')
        || !source.includes('activeProfile.overrideGlobalScenes')
        || !source.includes('activeProfile.scenes = profileScenes.ToArray()')))
      errors.push(relative + ': first-region scene must be added to active Build Profile overrides when enabled.');
    if (relative.endsWith('AndroidReleaseReadinessGate.cs')
      && (!source.includes('profile.GetScenesForBuild()')
        || !source.includes('HasAssignedHeroAnimatorController()')
        || !source.includes('heroAnimatorController')))
      errors.push(relative + ': release gate must inspect active-profile scenes and the actual hero controller assignment.');
    if (relative.endsWith('VrmNpcRuntimeLoader.cs')
      && (!source.includes('ProceduralHumanoidMotion')
        || !source.includes('idleMotion.Configure(npcAnimator, null)')
        || !source.includes('npcAnimator.avatar.isValid')))
      errors.push(relative + ': loaded story NPCs must receive a safe Humanoid idle fallback.');
    if (relative.endsWith('DrownedObservatorySceneInstaller.cs')) {
      const required = [
        '[InitializeOnLoad]',
        'Assets/Scenes/DrownedObservatory.unity',
        'EditorBuildSettings.scenes',
        'EnsureUrpConfigured()',
        'Bind Imported Altar Ruins Prefabs',
        'AssetDatabase.FindAssets("t:Prefab")',
        'eventSystem.GetComponent<InputSystemUIInputModule>()',
        'canvas.GetComponent<GraphicRaycaster>()'
      ];
      for (const token of required)
        if (!source.includes(token)) errors.push(relative + ': missing scene installer token ' + token);
    }
    if (relative.endsWith('AndroidProjectConfigurator.cs')
      && (!source.includes('BuildProfile.GetActiveComponent<PlayerSettings>()')
        || !source.includes('activeInputHandler.intValue = 1')
        || source.includes('s_GlobalPlayerSettings')
        || source.includes('m_PlayerSettings')
        || source.includes('System.Reflection')))
      errors.push(relative + ': Unity 6 Input System configuration must use the public active Build Profile PlayerSettings API.');
    if (relative.endsWith('ThirdPersonMotor.cs')
      && (!source.includes('event Action InteractPressed')
        || !source.includes('InteractPressed?.Invoke()')
        || !source.includes('ConfigureCameraRig')))
      errors.push(relative + ': player interaction and generated camera wiring are incomplete.');
    if (relative.endsWith('ShadowPuzzleSequence.cs')
      && (!source.includes('ConfigureReceivers')
        || !source.includes('PuzzleSolved?.Invoke()')
        || !source.includes('public bool IsSolved')))
      errors.push(relative + ': runtime puzzle receiver binding and completion signal are incomplete.');
    if (relative.endsWith('ShadowPuzzleSequence.cs')
      && (!source.includes('receivers[i]?.ResetState()')
        || source.includes('ResetReceiverState')))
      errors.push(relative + ': puzzle reset must call the receiver ResetState API, not a stale method name.');
    if (relative.endsWith('ShadowPuzzleReceiver.cs')
      && !source.includes('public void ResetState()'))
      errors.push(relative + ': the receiver reset API required by ShadowPuzzleSequence is missing.');

    if (relative.endsWith('ShadowPuzzleReceiver.cs')
      && (!source.includes('ShadowCoverage <= releaseShadowCoverage')
        || !source.includes('-puzzleLight.transform.forward')
        || !source.includes('Physics.Raycast(')
        || !source.includes('lastHitCount / (float)lastSampleCount')
        || !source.includes('stableActivationSeconds')))
      errors.push(relative + ': shadow receiver must sample the actual directional-light ray, calculate coverage and apply activation/release stability.');
    if (relative.endsWith('SceneQualityValidator.cs')
      && (source.includes('serializedReceiver.FindProperty')
        || !source.includes('serialized.FindProperty("shadowCasterLayers")')))
      errors.push(relative + ': shadow caster layer validation must use the declared SerializedObject.');
    if (relative.endsWith('SceneQualityValidator.cs')
      && (!source.includes('ShadowPuzzleSequence[] sequences')
        || !source.includes('visible shadows are disabled on the puzzle light.')
        || !source.includes('errors.Add(path + ": visible shadows are disabled on the puzzle light.")')))
      errors.push(relative + ': scene validator must gate puzzle sequence wiring and visible shadow casting.');
    if (relative.endsWith('VrmHeroRuntimeLoader.cs')
      && (!source.includes('new Uri(fullPath).AbsoluteUri') || !source.includes('StartsWith("jar:"')))
      errors.push(relative + ': StreamingAssets URI handling is incomplete for Android/editor paths.');
    if (relative.endsWith('VrmHeroRuntimeLoader.cs')
      && (!source.includes('public event Action<GameObject> CharacterLoaded')
        || !source.includes('CharacterLoaded?.Invoke(loadedVrm.gameObject)')))
      errors.push(relative + ': runtime VRM loading must expose a success event for replacing the fallback hero.');
    if (relative.endsWith('VrmHeroRuntimeLoader.cs')
      && (!source.includes('SetAllowMissingAssetFallback')
        || !source.includes('allowMissingAssetFallback')
        || !source.includes('Debug.LogWarning(message')))
      errors.push(relative + ': absent optional VRM files must preserve the fallback hero without logging an expected startup error.');

    if (relative.endsWith('DrownedObservatoryRuntimeBuilder.cs')
      && (!source.includes('VrmHeroRuntimeLoader.HeroCharacterAsset.Alloy')
        || !source.includes('heroLoader.CharacterLoaded += _ => visual.SetActive(false)')
        || !source.includes('heroLoader.SetAllowMissingAssetFallback(true)')
        || !source.includes('heroLoader.LoadCharacterNow()')
        || !source.includes('ApplyRecommendedForCurrentDevice')
        || !source.includes('ConvertedMaterialCache')))
      errors.push(relative + ': generated scene must wire the selected VRM, keep fallback visible on load failure, and apply mobile quality/material caching.');
    if (relative.endsWith('DrownedObservatorySceneInstaller.cs')
      && (!source.includes('EditorApplication.delayCall += EnsurePlayableSceneExists')
        || !source.includes('EditorBuildSettings.scenes = buildScenes.ToArray()')
        || !source.includes('EditorApplication.delayCall += EnsurePlayableSceneExists;')))
      errors.push(relative + ': scene bootstrap must retry after imports and register the generated scene for builds.');
    if (relative.endsWith('AndroidProjectConfigurator.cs')
      && (!source.includes('BuildProfile.GetActiveComponent<PlayerSettings>()')
        || !source.includes('activeInputHandler.intValue = 1')
        || source.includes('System.Reflection')))
      errors.push(relative + ': Input System backend must be enabled through the public Unity 6 active PlayerSettings API.');

    if (relative.endsWith('DrownedObservatoryRuntimeBuilder.cs')
      && (!source.includes('private VrmHeroRuntimeLoader heroLoader;')
        || source.includes('VrmHeroRuntimeLoader heroLoader = playerRoot.AddComponent<VrmHeroRuntimeLoader>()')
        || !source.includes('LoadStoryNpcAssetsSequentially()')))
      errors.push(relative + ': shared hero loader field must be available to sequential NPC loading.');
    if (relative.endsWith('DrownedObservatoryRuntimeBuilder.cs')
      && (!source.includes('private VrmHeroRuntimeLoader heroLoader;')
        || !source.includes('heroLoader.LoadCharacterNow()')
        || !source.includes('LoadStoryNpcAssetsSequentially()')
        || !source.includes('while (heroLoader != null && heroLoader.IsLoading)')
        || !source.includes('private void BuildStoryNpcs()')
        || !source.includes('NPC_Digital_Archivist')
        || !source.includes('NPC_Altered_Cartographer')
        || !source.includes('NPC_Xzander_Sentinel')
        || !source.includes('NPC_Surya_Stargazer')
        || !source.includes('Characters/Optional/Surya.vrm')
        || !source.includes('THE STARGAZER')
        || !source.includes('VrmNpcRuntimeLoader')
        || !source.includes('StoryNpcInteraction')
        || source.includes('SerializedNpcConfiguration')
        || !source.includes('BuildExitRelic()')
        || !source.includes('HandleRegionExit(ThirdPersonMotor motor)')
        || !source.includes('PerformanceDiagnosticsOverlay')
        || !source.includes('bodyCollider.enabled = false')
        || !source.includes('loader.NpcLoaded += _ =>')
        || !source.includes('interaction.enabled = true')))
      errors.push(relative + ': NPC placement, dialogue, and first-seal recovery flow are incomplete.');
    if (relative.endsWith('VrmNpcRuntimeLoader.cs')
      && (!source.includes('public bool IsLoading => loading')
        || !source.includes('public void LoadNpcNow()')
        || !source.includes('loadOnStart = false')
        || !source.includes('canLoadVrm0X: true')
        || !source.includes('UrpVrm10MaterialDescriptorGenerator')
        || !source.includes('public void Configure(string relativePath')
        || !source.includes('optional character file not found')
        || !source.includes('NpcLoaded?.Invoke')))
      errors.push(relative + ': runtime NPC VRM loader is missing configuration, URP migration, or safe optional-file handling.');
    if (relative.endsWith('StoryNpcInteraction.cs')
      && (!source.includes('playerMotor.InteractPressed += TrySpeak')
        || !source.includes('playerMotor.InteractPressed -= TrySpeak')
        || !source.includes('Quaternion.Slerp')
        || !source.includes('hud.SetStatus')))
      errors.push(relative + ': NPC proximity dialogue and look-at wiring are incomplete.');
    if (relative.endsWith('RegionExitTrigger.cs')
      && (!source.includes('BoxCollider')
        || !source.includes('trigger.isTrigger = true')
        || !source.includes('GetComponentInParent<ThirdPersonMotor>')
        || !source.includes('PlayerEntered?.Invoke')))
      errors.push(relative + ': first-seal exit trigger must only activate for the player motor.');
    if (relative.endsWith('RuntimeVrmAnimatorBuilder.cs')) {
      const required = [
        'THE_SHADE_Locomotion_1D',
        'blendParameter = "MoveSpeed"',
        'Jump Start',
        'Fall Loop',
        'Landing',
        'AnimatorControllerParameterType.Trigger',
        'layers[0].iKPass = true',
        'heroAnimatorController',
        'EditorSceneManager.SaveScene',
        'Auto-detect imported Humanoid locomotion clips',
        'ModelImporterAnimationType.Human',
        'clip.legacy',
        'children[3].timeScale = 1.22f',
        'BlendTreeType.Simple1D',
        'sprint != null ? sprint : run',
        'if (sprint == null)'
      ];
      for (const token of required)
        if (!source.includes(token)) errors.push(relative + ': runtime VRM Animator controller generation is incomplete (' + token + ').');
    }
    if (relative.endsWith('FootstepAudio.cs')
      && (!source.includes('UpdateMovement(float horizontalSpeed')
        || !source.includes('distanceSinceStep')
        || !source.includes('ProceduralSoundLibrary.StoneFootstep')
        || !source.includes('lastPlaybackTime')))
      errors.push(relative + ': distance-based grounded footsteps and fallback sound are incomplete.');
    if (relative.endsWith('ProceduralSoundLibrary.cs')
      && (!source.includes('CreateStoneFootstep')
        || !source.includes('CreateLightClick')
        || !source.includes('CreateSealChime')
        || !source.includes('CreateGateRumble')))
      errors.push(relative + ': gameplay audio feedback library is incomplete.');
    if (relative.endsWith('PerformanceDiagnosticsOverlay.cs')
      && (!source.includes('UNITY_EDITOR || DEVELOPMENT_BUILD')
        || !source.includes('Profiler.GetTotalAllocatedMemoryLong')
        || !source.includes('SystemInfo.graphicsDeviceName')
        || !source.includes('Keyboard.current.f3Key.wasPressedThisFrame')))
      errors.push(relative + ': development diagnostics must report frame time, memory and GPU and allow F3 toggling.');
    if (relative.endsWith('ProceduralStoneSurfaceFactory.cs')
      && (!source.includes('Mathf.PerlinNoise')
        || !source.includes('Texture2D')
        || !source.includes('SetTexture("_BumpMap"')
        || !source.includes('Apply(true, true)')))
      errors.push(relative + ': procedural PBR stone albedo/normal surface generation is incomplete.');
    if (relative.endsWith('RuntimeVrmAnimatorBuilder.cs')
      && (!source.includes('ModelImporterAnimationType.Human')
        || !source.includes('clip.legacy')
        || !source.includes('layers[0].iKPass = true')))
      errors.push(relative + ': Runtime VRM Animator must reject Generic/Legacy FBX clips and enable IK Pass.');

    if (relative.endsWith('MobileGameHUD.cs')
      && (!source.includes('GetLightRotateLeftRect()')
        || !source.includes('GetLightRotateRightRect()')
        || !source.includes('MobileInputState.RotateLight(-1)')
        || !source.includes('MobileInputState.RotateLight(1)')
        || source.includes('Input.touchSupported')
        || source.includes('UnityEngine.Input.')))
      errors.push(relative + ': mobile light rotation or Input System-only implementation is incomplete.');
    if (relative.endsWith('MobileInputState.cs')
      && (!source.includes('RotateLight(int step)')
        || !source.includes('ConsumeLightRotation()')))
      errors.push(relative + ': buffered light rotation input is incomplete.');
    if (relative.endsWith('PlayerInputRouter.cs')
      && (!source.includes('keyboard.qKey.wasPressedThisFrame')
        || !source.includes('keyboard.eKey.wasPressedThisFrame')
        || !source.includes('keyboard.fKey.wasPressedThisFrame')
        || !source.includes('ConsumeLightRotation()')))
      errors.push(relative + ': Q/E light rotation and F interaction are not wired.');
    if (relative.endsWith('ThirdPersonMotor.cs')
      && (!source.includes('event Action<int> LightRotationRequested')
        || !source.includes('LightRotationRequested?.Invoke(lightRotationStep)')
        || !source.includes('ConfigureFootstepAudio')
        || !source.includes('UpdateMovement(horizontalVelocity.magnitude')))
      errors.push(relative + ': player motor light requests and footstep updates are incomplete.');
    if (relative.endsWith('VrmHeroRuntimeLoader.cs')
      && (!source.includes('SetAnimatorController(RuntimeAnimatorController controller)')
        || !source.includes('motor.ConfigureFootstepAudio(footsteps)')))
      errors.push(relative + ': runtime hero loader does not accept the generated controller/footstep binding.');
    if (relative.endsWith('DrownedObservatorySceneInstaller.cs')
      && (!source.includes('NewSceneMode.Additive')
        || !source.includes('CloseScene(generatedScene, true)')
        || source.includes('NewSceneSetup.EmptyScene, NewSceneMode.Single')))
      errors.push(relative + ': automatic scene generation must not replace the currently open scene.');

    if (relative.endsWith('CharacterAnimatorBridge.cs')
      && (!source.includes('Transform characterRoot') || !source.includes('currentIkWeight')))
      errors.push(relative + ': foot IK must ignore only the player hierarchy and blend its weight smoothly.');
  } catch {
    errors.push('Required production file is missing: ' + relative);
  }
}

if (files.length === 0) errors.push('No Unity C# files were found.');
if (errors.length) {
  console.error('Unity source structural audit failed:');
  for (const error of errors) console.error('- ' + error);
  process.exit(1);
}

console.log('Unity source structural audit passed for ' + files.length + ' C# files. This check does not replace Unity Editor compilation or device testing.');
