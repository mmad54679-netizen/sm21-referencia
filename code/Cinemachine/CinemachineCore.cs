// namespace: Cinemachine
// kind: class
// source: dump.cs lines 359193-359309

public sealed class CinemachineCore // TypeDefIndex: 6224
{
	// Fields
	public static readonly int kStreamingVersion; // 0x0
	public static readonly string kVersionString; // 0x8
	private static CinemachineCore sInstance; // 0x10
	public static bool sShowHiddenObjects; // 0x18
	public static CinemachineCore.AxisInputDelegate GetInputAxis; // 0x20
	public static float UniformDeltaTimeOverride; // 0x28
	public static CinemachineCore.GetBlendOverrideDelegate GetBlendOverride; // 0x30
	public static CinemachineBrain.BrainEvent CameraUpdatedEvent; // 0x38
	public static CinemachineBrain.BrainEvent CameraCutEvent; // 0x40
	private List<CinemachineBrain> mActiveBrains; // 0x10
	private List<CinemachineVirtualCameraBase> mActiveCameras; // 0x18
	private List<List<CinemachineVirtualCameraBase>> mAllCameras; // 0x20
	private CinemachineVirtualCameraBase mRoundRobinVcamLastFrame; // 0x28
	private static float mLastUpdateTime; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE0AA9C Offset: 0xE0AA9C VA: 0xE0AA9C
	private static int <FixedFrameCount>k__BackingField; // 0x4C
	private Dictionary<CinemachineVirtualCameraBase, CinemachineCore.UpdateStatus> mUpdateStatus; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE0AAAC Offset: 0xE0AAAC VA: 0xE0AAAC
	private CinemachineCore.UpdateFilter <CurrentUpdateFilter>k__BackingField; // 0x38

	// Properties
	public static CinemachineCore Instance { get; }
	public int BrainCount { get; }
	public int VirtualCameraCount { get; }
	private static int FixedFrameCount { get; set; }
	internal CinemachineCore.UpdateFilter CurrentUpdateFilter { get; set; }

	// Methods

	// RVA: 0x22820EC Offset: 0x22820EC VA: 0x22820EC
	public static CinemachineCore get_Instance() { }

	// RVA: 0x22907A0 Offset: 0x22907A0 VA: 0x22907A0
	public int get_BrainCount() { }

	// RVA: 0x22907F0 Offset: 0x22907F0 VA: 0x22907F0
	public CinemachineBrain GetActiveBrain(int index) { }

	// RVA: 0x2283338 Offset: 0x2283338 VA: 0x2283338
	internal void AddActiveBrain(CinemachineBrain brain) { }

	// RVA: 0x228353C Offset: 0x228353C VA: 0x228353C
	internal void RemoveActiveBrain(CinemachineBrain brain) { }

	// RVA: 0x2285CCC Offset: 0x2285CCC VA: 0x2285CCC
	public int get_VirtualCameraCount() { }

	// RVA: 0x2285D1C Offset: 0x2285D1C VA: 0x2285D1C
	public CinemachineVirtualCameraBase GetVirtualCamera(int index) { }

	// RVA: 0x2290868 Offset: 0x2290868 VA: 0x2290868
	internal void AddActiveCamera(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x2290948 Offset: 0x2290948 VA: 0x2290948
	internal void RemoveActiveCamera(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x22909B0 Offset: 0x22909B0 VA: 0x22909B0
	internal void CameraAwakened(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x2290B30 Offset: 0x2290B30 VA: 0x2290B30
	internal void CameraDestroyed(CinemachineVirtualCameraBase vcam) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CFC8 Offset: 0xE0CFC8 VA: 0xE0CFC8
	// RVA: 0x2290C38 Offset: 0x2290C38 VA: 0x2290C38
	private static int get_FixedFrameCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CFD8 Offset: 0xE0CFD8 VA: 0xE0CFD8
	// RVA: 0x2290CA0 Offset: 0x2290CA0 VA: 0x2290CA0
	private static void set_FixedFrameCount(int value) { }

	// RVA: 0x2284BE0 Offset: 0x2284BE0 VA: 0x2284BE0
	internal void UpdateAllActiveVirtualCameras(int layerMask, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x2290D0C Offset: 0x2290D0C VA: 0x2290D0C
	internal void UpdateVirtualCamera(CinemachineVirtualCameraBase vcam, Vector3 worldUp, float deltaTime) { }

	[RuntimeInitializeOnLoadMethodAttribute] // RVA: 0xE0CFE8 Offset: 0xE0CFE8 VA: 0xE0CFE8
	// RVA: 0x229124C Offset: 0x229124C VA: 0x229124C
	private static void InitializeModule() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CFF8 Offset: 0xE0CFF8 VA: 0xE0CFF8
	// RVA: 0x22912E4 Offset: 0x22912E4 VA: 0x22912E4
	internal CinemachineCore.UpdateFilter get_CurrentUpdateFilter() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D008 Offset: 0xE0D008 VA: 0xE0D008
	// RVA: 0x22912EC Offset: 0x22912EC VA: 0x22912EC
	internal void set_CurrentUpdateFilter(CinemachineCore.UpdateFilter value) { }

	// RVA: 0x229109C Offset: 0x229109C VA: 0x229109C
	private static Transform GetUpdateTarget(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x22912F4 Offset: 0x22912F4 VA: 0x22912F4
	internal UpdateTracker.UpdateClock GetVcamUpdateStatus(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x2282E8C Offset: 0x2282E8C VA: 0x2282E8C
	public bool IsLive(ICinemachineCamera vcam) { }

	// RVA: 0x22821A8 Offset: 0x22821A8 VA: 0x22821A8
	public void GenerateCameraActivationEvent(ICinemachineCamera vcam, ICinemachineCamera vcamFrom) { }

	// RVA: 0x22822B8 Offset: 0x22822B8 VA: 0x22822B8
	public void GenerateCameraCutEvent(ICinemachineCamera vcam) { }

	// RVA: 0x2291380 Offset: 0x2291380 VA: 0x2291380
	public CinemachineBrain FindPotentialTargetBrain(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x22906E0 Offset: 0x22906E0 VA: 0x22906E0
	public void .ctor() { }

	// RVA: 0x22915B0 Offset: 0x22915B0 VA: 0x22915B0
	private static void .cctor() { }
}

// Namespace: 
