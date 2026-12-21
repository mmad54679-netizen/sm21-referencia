// namespace: (global)
// kind: class
// source: dump.cs lines 347310-347336

public class MeshUtils.Face : MeshUtils.Pooled<MeshUtils.Face> // TypeDefIndex: 5906
{
	// Fields
	internal MeshUtils.Face _prev; // 0x10
	internal MeshUtils.Face _next; // 0x18
	internal MeshUtils.Edge _anEdge; // 0x20
	internal MeshUtils.Face _trail; // 0x28
	internal int _n; // 0x30
	internal bool _marked; // 0x34
	internal bool _inside; // 0x35

	// Properties
	internal int VertsCount { get; }

	// Methods

	// RVA: 0x1C22148 Offset: 0x1C22148 VA: 0x1C22148
	internal int get_VertsCount() { }

	// RVA: 0x1C22488 Offset: 0x1C22488 VA: 0x1C22488 Slot: 4
	public override void Reset() { }

	// RVA: 0x1C22498 Offset: 0x1C22498 VA: 0x1C22498
	public void .ctor() { }
}

// Namespace: 
