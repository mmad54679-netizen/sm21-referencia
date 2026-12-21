// namespace: (global)
// kind: struct
// source: dump.cs lines 402378-402406

public struct Oni.SolverParameters // TypeDefIndex: 7402
{
	// Fields
	[TooltipAttribute] // RVA: 0xE27E1C Offset: 0xE27E1C VA: 0xE27E1C
	public Oni.SolverParameters.Mode mode; // 0x0
	[TooltipAttribute] // RVA: 0xE27E54 Offset: 0xE27E54 VA: 0xE27E54
	public Oni.SolverParameters.Interpolation interpolation; // 0x4
	public Vector3 gravity; // 0x8
	[TooltipAttribute] // RVA: 0xE27E8C Offset: 0xE27E8C VA: 0xE27E8C
	[RangeAttribute] // RVA: 0xE27E8C Offset: 0xE27E8C VA: 0xE27E8C
	public float damping; // 0x14
	[TooltipAttribute] // RVA: 0xE27EE0 Offset: 0xE27EE0 VA: 0xE27EE0
	[RangeAttribute] // RVA: 0xE27EE0 Offset: 0xE27EE0 VA: 0xE27EE0
	public float shockPropagation; // 0x18
	[TooltipAttribute] // RVA: 0xE27F34 Offset: 0xE27F34 VA: 0xE27F34
	[RangeAttribute] // RVA: 0xE27F34 Offset: 0xE27F34 VA: 0xE27F34
	public float maxAnisotropy; // 0x1C
	[TooltipAttribute] // RVA: 0xE27F88 Offset: 0xE27F88 VA: 0xE27F88
	public float maxDepenetration; // 0x20
	[TooltipAttribute] // RVA: 0xE27FC0 Offset: 0xE27FC0 VA: 0xE27FC0
	public float sleepThreshold; // 0x24

	// Methods

	// RVA: 0xF568A8 Offset: 0xF568A8 VA: 0xF568A8
	public void .ctor(Oni.SolverParameters.Interpolation interpolation, Vector4 gravity) { }
}

// Namespace: 
