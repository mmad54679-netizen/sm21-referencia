// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 313375-313466

public class RTHandle // TypeDefIndex: 5128
{
	// Fields
	internal RTHandleSystem m_Owner; // 0x10
	internal RenderTexture m_RT; // 0x18
	internal Texture m_ExternalTexture; // 0x20
	internal RenderTargetIdentifier m_NameID; // 0x28
	internal bool m_EnableMSAA; // 0x50
	internal bool m_EnableRandomWrite; // 0x51
	internal bool m_EnableHWDynamicScale; // 0x52
	internal string m_Name; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xDF5388 Offset: 0xDF5388 VA: 0xDF5388
	private Vector2 <scaleFactor>k__BackingField; // 0x60
	internal ScaleFunc scaleFunc; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xDF5398 Offset: 0xDF5398 VA: 0xDF5398
	private bool <useScaling>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xDF53A8 Offset: 0xDF53A8 VA: 0xDF53A8
	private Vector2Int <referenceSize>k__BackingField; // 0x74

	// Properties
	public Vector2 scaleFactor { get; set; }
	public bool useScaling { get; set; }
	public Vector2Int referenceSize { get; set; }
	public RTHandleProperties rtHandleProperties { get; }
	public RenderTexture rt { get; }
	public RenderTargetIdentifier nameID { get; }
	public string name { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5CA0 Offset: 0xDF5CA0 VA: 0xDF5CA0
	// RVA: 0x1DBA4CC Offset: 0x1DBA4CC VA: 0x1DBA4CC
	public Vector2 get_scaleFactor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5CB0 Offset: 0xDF5CB0 VA: 0xDF5CB0
	// RVA: 0x1DBA4D4 Offset: 0x1DBA4D4 VA: 0x1DBA4D4
	internal void set_scaleFactor(Vector2 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5CC0 Offset: 0xDF5CC0 VA: 0xDF5CC0
	// RVA: 0x1DBA4DC Offset: 0x1DBA4DC VA: 0x1DBA4DC
	public bool get_useScaling() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5CD0 Offset: 0xDF5CD0 VA: 0xDF5CD0
	// RVA: 0x1DBA4E4 Offset: 0x1DBA4E4 VA: 0x1DBA4E4
	internal void set_useScaling(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5CE0 Offset: 0xDF5CE0 VA: 0xDF5CE0
	// RVA: 0x1DBA4F0 Offset: 0x1DBA4F0 VA: 0x1DBA4F0
	public Vector2Int get_referenceSize() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5CF0 Offset: 0xDF5CF0 VA: 0xDF5CF0
	// RVA: 0x1DBA4F8 Offset: 0x1DBA4F8 VA: 0x1DBA4F8
	internal void set_referenceSize(Vector2Int value) { }

	// RVA: 0x1DBA500 Offset: 0x1DBA500 VA: 0x1DBA500
	public RTHandleProperties get_rtHandleProperties() { }

	// RVA: 0x1DBA528 Offset: 0x1DBA528 VA: 0x1DBA528
	public RenderTexture get_rt() { }

	// RVA: 0x1DBA530 Offset: 0x1DBA530 VA: 0x1DBA530
	public RenderTargetIdentifier get_nameID() { }

	// RVA: 0x1DBA548 Offset: 0x1DBA548 VA: 0x1DBA548
	public string get_name() { }

	// RVA: 0x1DBA550 Offset: 0x1DBA550 VA: 0x1DBA550
	internal void .ctor(RTHandleSystem owner) { }

	// RVA: 0x1DBA57C Offset: 0x1DBA57C VA: 0x1DBA57C
	public static RenderTexture op_Implicit(RTHandle handle) { }

	// RVA: 0x1DBA594 Offset: 0x1DBA594 VA: 0x1DBA594
	public static Texture op_Implicit(RTHandle handle) { }

	// RVA: 0x1DBA620 Offset: 0x1DBA620 VA: 0x1DBA620
	public static RenderTargetIdentifier op_Implicit(RTHandle handle) { }

	// RVA: 0x1DBA648 Offset: 0x1DBA648 VA: 0x1DBA648
	internal void SetRenderTexture(RenderTexture rt) { }

	// RVA: 0x1DBA6A0 Offset: 0x1DBA6A0 VA: 0x1DBA6A0
	internal void SetTexture(Texture tex) { }

	// RVA: 0x1DBA6F8 Offset: 0x1DBA6F8 VA: 0x1DBA6F8
	public void Release() { }

	// RVA: 0x1DBA824 Offset: 0x1DBA824 VA: 0x1DBA824
	public Vector2Int GetScaledSize(Vector2Int refSize) { }
}

// Namespace: UnityEngine.Rendering
