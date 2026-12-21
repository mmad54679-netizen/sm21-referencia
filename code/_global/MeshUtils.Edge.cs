// namespace: (global)
// kind: class
// source: dump.cs lines 347353-347436

public class MeshUtils.Edge : MeshUtils.Pooled<MeshUtils.Edge> // TypeDefIndex: 5908
{
	// Fields
	internal MeshUtils.EdgePair _pair; // 0x10
	internal MeshUtils.Edge _next; // 0x20
	internal MeshUtils.Edge _Sym; // 0x28
	internal MeshUtils.Edge _Onext; // 0x30
	internal MeshUtils.Edge _Lnext; // 0x38
	internal MeshUtils.Vertex _Org; // 0x40
	internal MeshUtils.Face _Lface; // 0x48
	internal Tess.ActiveRegion _activeRegion; // 0x50
	internal int _winding; // 0x58

	// Properties
	internal MeshUtils.Face _Rface { get; set; }
	internal MeshUtils.Vertex _Dst { get; set; }
	internal MeshUtils.Edge _Oprev { get; set; }
	internal MeshUtils.Edge _Lprev { get; set; }
	internal MeshUtils.Edge _Dprev { get; set; }
	internal MeshUtils.Edge _Rprev { get; set; }
	internal MeshUtils.Edge _Dnext { get; set; }
	internal MeshUtils.Edge _Rnext { get; set; }

	// Methods

	// RVA: 0x1C21B90 Offset: 0x1C21B90 VA: 0x1C21B90
	internal MeshUtils.Face get__Rface() { }

	// RVA: 0x1C21DB0 Offset: 0x1C21DB0 VA: 0x1C21DB0
	internal void set__Rface(MeshUtils.Face value) { }

	// RVA: 0x1C20EA4 Offset: 0x1C20EA4 VA: 0x1C20EA4
	internal MeshUtils.Vertex get__Dst() { }

	// RVA: 0x1C21D94 Offset: 0x1C21D94 VA: 0x1C21D94
	internal void set__Dst(MeshUtils.Vertex value) { }

	// RVA: 0x1C21BAC Offset: 0x1C21BAC VA: 0x1C21BAC
	internal MeshUtils.Edge get__Oprev() { }

	// RVA: 0x1C222C8 Offset: 0x1C222C8 VA: 0x1C222C8
	internal void set__Oprev(MeshUtils.Edge value) { }

	// RVA: 0x1C2217C Offset: 0x1C2217C VA: 0x1C2217C
	internal MeshUtils.Edge get__Lprev() { }

	// RVA: 0x1C222E4 Offset: 0x1C222E4 VA: 0x1C222E4
	internal void set__Lprev(MeshUtils.Edge value) { }

	// RVA: 0x1C22300 Offset: 0x1C22300 VA: 0x1C22300
	internal MeshUtils.Edge get__Dprev() { }

	// RVA: 0x1C2231C Offset: 0x1C2231C VA: 0x1C2231C
	internal void set__Dprev(MeshUtils.Edge value) { }

	// RVA: 0x1C22338 Offset: 0x1C22338 VA: 0x1C22338
	internal MeshUtils.Edge get__Rprev() { }

	// RVA: 0x1C22354 Offset: 0x1C22354 VA: 0x1C22354
	internal void set__Rprev(MeshUtils.Edge value) { }

	// RVA: 0x1C22370 Offset: 0x1C22370 VA: 0x1C22370
	internal MeshUtils.Edge get__Dnext() { }

	// RVA: 0x1C22398 Offset: 0x1C22398 VA: 0x1C22398
	internal void set__Dnext(MeshUtils.Edge value) { }

	// RVA: 0x1C223C0 Offset: 0x1C223C0 VA: 0x1C223C0
	internal MeshUtils.Edge get__Rnext() { }

	// RVA: 0x1C223E8 Offset: 0x1C223E8 VA: 0x1C223E8
	internal void set__Rnext(MeshUtils.Edge value) { }

	// RVA: 0x1C22234 Offset: 0x1C22234 VA: 0x1C22234
	internal static void EnsureFirst(ref MeshUtils.Edge e) { }

	// RVA: 0x1C22410 Offset: 0x1C22410 VA: 0x1C22410 Slot: 4
	public override void Reset() { }

	// RVA: 0x1C22438 Offset: 0x1C22438 VA: 0x1C22438
	public void .ctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
