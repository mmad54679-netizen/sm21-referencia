// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310513-310598

public class DynamicResolutionHandler // TypeDefIndex: 5053
{
	// Fields
	private bool m_Enabled; // 0x10
	private float m_MinScreenFraction; // 0x14
	private float m_MaxScreenFraction; // 0x18
	private float m_CurrentFraction; // 0x1C
	private float m_PrevFraction; // 0x20
	private bool m_ForcingRes; // 0x24
	private bool m_CurrentCameraRequest; // 0x25
	private bool m_ForceSoftwareFallback; // 0x26
	private float m_PrevHWScaleWidth; // 0x28
	private float m_PrevHWScaleHeight; // 0x2C
	private Vector2Int m_LastScaledSize; // 0x30
	private DynamicResScalePolicyType m_ScalerType; // 0x38
	private Vector2Int cachedOriginalSize; // 0x3C
	[CompilerGeneratedAttribute] // RVA: 0xDF526C Offset: 0xDF526C VA: 0xDF526C
	private DynamicResUpscaleFilter <filter>k__BackingField; // 0x44
	private DynamicResolutionType type; // 0x45
	private PerformDynamicRes m_DynamicResMethod; // 0x48
	private static DynamicResolutionHandler s_Instance; // 0x0

	// Properties
	public DynamicResUpscaleFilter filter { get; set; }
	public static DynamicResolutionHandler instance { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5B0C Offset: 0xDF5B0C VA: 0xDF5B0C
	// RVA: 0x1DB6B1C Offset: 0x1DB6B1C VA: 0x1DB6B1C
	public DynamicResUpscaleFilter get_filter() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5B1C Offset: 0xDF5B1C VA: 0xDF5B1C
	// RVA: 0x1DB6B24 Offset: 0x1DB6B24 VA: 0x1DB6B24
	public void set_filter(DynamicResUpscaleFilter value) { }

	// RVA: 0x1DB6B2C Offset: 0x1DB6B2C VA: 0x1DB6B2C
	public static DynamicResolutionHandler get_instance() { }

	// RVA: 0x1DB6B94 Offset: 0x1DB6B94 VA: 0x1DB6B94
	private void .ctor() { }

	// RVA: 0x1DB6C68 Offset: 0x1DB6C68 VA: 0x1DB6C68
	private static float DefaultDynamicResMethod() { }

	// RVA: 0x1DB6C70 Offset: 0x1DB6C70 VA: 0x1DB6C70
	private void ProcessSettings(GlobalDynamicResolutionSettings settings) { }

	// RVA: 0x1DB6DA8 Offset: 0x1DB6DA8 VA: 0x1DB6DA8
	public static void SetDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = 1) { }

	// RVA: 0x1DB6E3C Offset: 0x1DB6E3C VA: 0x1DB6E3C
	public void SetCurrentCameraRequest(bool cameraRequest) { }

	// RVA: 0x1DB6E48 Offset: 0x1DB6E48 VA: 0x1DB6E48
	public void Update(GlobalDynamicResolutionSettings settings, Action OnResolutionChange) { }

	// RVA: 0x1DB7250 Offset: 0x1DB7250 VA: 0x1DB7250
	public bool SoftwareDynamicResIsEnabled() { }

	// RVA: 0x1DB7298 Offset: 0x1DB7298 VA: 0x1DB7298
	public bool HardwareDynamicResIsEnabled() { }

	// RVA: 0x1DB72C8 Offset: 0x1DB72C8 VA: 0x1DB72C8
	public bool RequestsHardwareDynamicResolution() { }

	// RVA: 0x1DB72E8 Offset: 0x1DB72E8 VA: 0x1DB72E8
	public bool DynamicResolutionEnabled() { }

	// RVA: 0x1DB7314 Offset: 0x1DB7314 VA: 0x1DB7314
	public void ForceSoftwareFallback() { }

	// RVA: 0x1DB7320 Offset: 0x1DB7320 VA: 0x1DB7320
	public Vector2Int GetScaledSize(Vector2Int size) { }

	// RVA: 0x1DB74CC Offset: 0x1DB74CC VA: 0x1DB74CC
	public float GetCurrentScale() { }

	// RVA: 0x1DB74E8 Offset: 0x1DB74E8 VA: 0x1DB74E8
	public Vector2Int GetLastScaledSize() { }

	// RVA: 0x1DB74F0 Offset: 0x1DB74F0 VA: 0x1DB74F0
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
