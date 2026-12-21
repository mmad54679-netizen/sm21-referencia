// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 581263-581305

public class RadarFill : MaskableGraphic // TypeDefIndex: 11736
{
	// Fields
	private Material mCachedMaterial; // 0xC0
	private Vector3[] mPath; // 0xC8
	private Rect mPathRect; // 0xD0

	// Properties
	public override Material material { get; set; }

	// Methods

	// RVA: 0x15E703C Offset: 0x15E703C VA: 0x15E703C
	public void .ctor() { }

	// RVA: 0x15E7044 Offset: 0x15E7044 VA: 0x15E7044
	internal void SetPath(Vector3[] path, float radius) { }

	// RVA: 0x15E70D4 Offset: 0x15E70D4 VA: 0x15E70D4 Slot: 40
	protected override void UpdateMaterial() { }

	// RVA: 0x15E713C Offset: 0x15E713C VA: 0x15E713C Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x15E71B4 Offset: 0x15E71B4 VA: 0x15E71B4 Slot: 32
	public override Material get_material() { }

	// RVA: 0x15E71BC Offset: 0x15E71BC VA: 0x15E71BC Slot: 33
	public override void set_material(Material value) { }

	// RVA: 0x15E72C4 Offset: 0x15E72C4 VA: 0x15E72C4
	private Vector2 InterpolateInViewRect(Vector3 position) { }

	[IteratorStateMachineAttribute] // RVA: 0xE65610 Offset: 0xE65610 VA: 0xE65610
	// RVA: 0x15E7358 Offset: 0x15E7358 VA: 0x15E7358
	private IEnumerable<UIVertex> getVerices() { }

	// RVA: 0x15E7410 Offset: 0x15E7410 VA: 0x15E7410 Slot: 44
	protected override void OnPopulateMesh(VertexHelper vh) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D4E8 Offset: 0xE3D4E8 VA: 0xE3D4E8
