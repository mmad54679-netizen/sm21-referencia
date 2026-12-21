// namespace: Cinemachine
// kind: class
// source: dump.cs lines 359065-359083

public sealed class CinemachineBlenderSettings : ScriptableObject // TypeDefIndex: 6221
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0AA64 Offset: 0xE0AA64 VA: 0xE0AA64
	public CinemachineBlenderSettings.CustomBlend[] m_CustomBlends; // 0x18
	public const string kBlendFromAnyCameraLabel = "**ANY CAMERA**";

	// Methods

	// RVA: 0x2282A1C Offset: 0x2282A1C VA: 0x2282A1C
	public CinemachineBlendDefinition GetBlendForVirtualCameras(string fromCameraName, string toCameraName, CinemachineBlendDefinition defaultBlend) { }

	// RVA: 0x2282C34 Offset: 0x2282C34 VA: 0x2282C34
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE06814 Offset: 0xE06814 VA: 0xE06814
[Serializable]
