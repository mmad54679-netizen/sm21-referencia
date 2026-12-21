// namespace: Obi
// kind: class
// source: dump.cs lines 407889-407934

public class ObiCollisionMaterial : ScriptableObject // TypeDefIndex: 7539
{
	// Fields
	protected ObiCollisionMaterialHandle materialHandle; // 0x18
	public float dynamicFriction; // 0x20
	public float staticFriction; // 0x24
	public float stickiness; // 0x28
	public float stickDistance; // 0x2C
	public Oni.MaterialCombineMode frictionCombine; // 0x30
	public Oni.MaterialCombineMode stickinessCombine; // 0x34
	[SpaceAttribute] // RVA: 0xE2768C Offset: 0xE2768C VA: 0xE2768C
	public bool rollingContacts; // 0x38
	[Indent] // RVA: 0xE2769C Offset: 0xE2769C VA: 0xE2769C
	[VisibleIf] // RVA: 0xE2769C Offset: 0xE2769C VA: 0xE2769C
	public float rollingFriction; // 0x3C

	// Properties
	public ObiCollisionMaterialHandle handle { get; }

	// Methods

	// RVA: 0x19877CC Offset: 0x19877CC VA: 0x19877CC
	public ObiCollisionMaterialHandle get_handle() { }

	// RVA: 0x19964A0 Offset: 0x19964A0 VA: 0x19964A0
	public void OnEnable() { }

	// RVA: 0x199659C Offset: 0x199659C VA: 0x199659C
	public void OnDisable() { }

	// RVA: 0x19965C8 Offset: 0x19965C8 VA: 0x19965C8
	public void OnValidate() { }

	// RVA: 0x19964A4 Offset: 0x19964A4 VA: 0x19964A4
	public void UpdateMaterial() { }

	// RVA: 0x199639C Offset: 0x199639C VA: 0x199639C
	protected void CreateMaterialIfNeeded() { }

	// RVA: 0x19965CC Offset: 0x19965CC VA: 0x19965CC
	public void .ctor() { }
}

// Namespace: Obi
[CreateAssetMenuAttribute] // RVA: 0xE25CD4 Offset: 0xE25CD4 VA: 0xE25CD4
[ExecuteInEditMode] // RVA: 0xE25CD4 Offset: 0xE25CD4 VA: 0xE25CD4
