// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 314957-315009

public class Volume : MonoBehaviour // TypeDefIndex: 5161
{
	// Fields
	[TooltipAttribute] // RVA: 0xDF5510 Offset: 0xDF5510 VA: 0xDF5510
	public bool isGlobal; // 0x18
	[TooltipAttribute] // RVA: 0xDF5548 Offset: 0xDF5548 VA: 0xDF5548
	public float priority; // 0x1C
	[TooltipAttribute] // RVA: 0xDF5580 Offset: 0xDF5580 VA: 0xDF5580
	public float blendDistance; // 0x20
	[RangeAttribute] // RVA: 0xDF55B8 Offset: 0xDF55B8 VA: 0xDF55B8
	[TooltipAttribute] // RVA: 0xDF55B8 Offset: 0xDF55B8 VA: 0xDF55B8
	public float weight; // 0x24
	public VolumeProfile sharedProfile; // 0x28
	private int m_PreviousLayer; // 0x30
	private float m_PreviousPriority; // 0x34
	private VolumeProfile m_InternalProfile; // 0x38

	// Properties
	public VolumeProfile profile { get; set; }
	internal VolumeProfile profileRef { get; }

	// Methods

	// RVA: 0x2B4A0E0 Offset: 0x2B4A0E0 VA: 0x2B4A0E0
	public VolumeProfile get_profile() { }

	// RVA: 0x2B4A2C4 Offset: 0x2B4A2C4 VA: 0x2B4A2C4
	public void set_profile(VolumeProfile value) { }

	// RVA: 0x2B4A2CC Offset: 0x2B4A2CC VA: 0x2B4A2CC
	internal VolumeProfile get_profileRef() { }

	// RVA: 0x2B4A354 Offset: 0x2B4A354 VA: 0x2B4A354
	public bool HasInstantiatedProfile() { }

	// RVA: 0x2B4A3C4 Offset: 0x2B4A3C4 VA: 0x2B4A3C4
	private void OnEnable() { }

	// RVA: 0x2B4A628 Offset: 0x2B4A628 VA: 0x2B4A628
	private void OnDisable() { }

	// RVA: 0x2B4A800 Offset: 0x2B4A800 VA: 0x2B4A800
	private void Update() { }

	// RVA: 0x2B4A8B4 Offset: 0x2B4A8B4 VA: 0x2B4A8B4
	internal void UpdateLayer() { }

	// RVA: 0x2B4AADC Offset: 0x2B4AADC VA: 0x2B4AADC
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering
[AttributeUsageAttribute] // RVA: 0xDF47CC Offset: 0xDF47CC VA: 0xDF47CC
