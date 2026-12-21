// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 279706-279782

public struct ScriptableCullingParameters : IEquatable<ScriptableCullingParameters> // TypeDefIndex: 4267
{
	// Fields
	private int m_IsOrthographic; // 0x0
	private LODParameters m_LODParameters; // 0x4
	public static readonly int maximumCullingPlaneCount; // 0x0
	[FixedBufferAttribute] // RVA: 0xDB3F34 Offset: 0xDB3F34 VA: 0xDB3F34
	internal ScriptableCullingParameters.<m_CullingPlanes>e__FixedBuffer m_CullingPlanes; // 0x20
	private int m_CullingPlaneCount; // 0xC0
	private uint m_CullingMask; // 0xC4
	private ulong m_SceneMask; // 0xC8
	public static readonly int layerCount; // 0x4
	[FixedBufferAttribute] // RVA: 0xDB3F9C Offset: 0xDB3F9C VA: 0xDB3F9C
	internal ScriptableCullingParameters.<m_LayerFarCullDistances>e__FixedBuffer m_LayerFarCullDistances; // 0xD0
	private int m_LayerCull; // 0x150
	private Matrix4x4 m_CullingMatrix; // 0x154
	private Vector3 m_Origin; // 0x194
	private float m_ShadowDistance; // 0x1A0
	private CullingOptions m_CullingOptions; // 0x1A4
	private ReflectionProbeSortingCriteria m_ReflectionProbeSortingCriteria; // 0x1A8
	private CameraProperties m_CameraProperties; // 0x1AC
	private float m_AccurateOcclusionThreshold; // 0x590
	private int m_MaximumPortalCullingJobs; // 0x594
	private Matrix4x4 m_StereoViewMatrix; // 0x598
	private Matrix4x4 m_StereoProjectionMatrix; // 0x5D8
	private float m_StereoSeparationDistance; // 0x618
	private int m_maximumVisibleLights; // 0x61C

	// Properties
	public int maximumVisibleLights { set; }
	public int cullingPlaneCount { get; }
	public bool isOrthographic { set; }
	public float shadowDistance { set; }
	public CullingOptions cullingOptions { get; set; }

	// Methods

	// RVA: 0xF548F0 Offset: 0xF548F0 VA: 0xF548F0
	public void set_maximumVisibleLights(int value) { }

	// RVA: 0xF548F8 Offset: 0xF548F8 VA: 0xF548F8
	public int get_cullingPlaneCount() { }

	// RVA: 0xF54900 Offset: 0xF54900 VA: 0xF54900
	public void set_isOrthographic(bool value) { }

	// RVA: 0xF5490C Offset: 0xF5490C VA: 0xF5490C
	public void set_shadowDistance(float value) { }

	// RVA: 0xF54914 Offset: 0xF54914 VA: 0xF54914
	public CullingOptions get_cullingOptions() { }

	// RVA: 0xF5491C Offset: 0xF5491C VA: 0xF5491C
	public void set_cullingOptions(CullingOptions value) { }

	// RVA: 0xF54924 Offset: 0xF54924 VA: 0xF54924
	public float GetLayerCullingDistance(int layerIndex) { }

	// RVA: 0xF5492C Offset: 0xF5492C VA: 0xF5492C
	public Plane GetCullingPlane(int index) { }

	// RVA: 0xF54934 Offset: 0xF54934 VA: 0xF54934 Slot: 4
	public bool Equals(ScriptableCullingParameters other) { }

	// RVA: 0xF54974 Offset: 0xF54974 VA: 0xF54974 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF5497C Offset: 0xF5497C VA: 0xF5497C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22FDD4C Offset: 0x22FDD4C VA: 0x22FDD4C
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDB136C Offset: 0xDB136C VA: 0xDB136C
[UnsafeValueTypeAttribute] // RVA: 0xDB136C Offset: 0xDB136C VA: 0xDB136C
