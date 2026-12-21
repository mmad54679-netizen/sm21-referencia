// namespace: (global)
// kind: struct
// source: dump.cs lines 402426-402445

public struct Oni.ConstraintParameters // TypeDefIndex: 7405
{
	// Fields
	[TooltipAttribute] // RVA: 0xE27FF8 Offset: 0xE27FF8 VA: 0xE27FF8
	public Oni.ConstraintParameters.EvaluationOrder evaluationOrder; // 0x0
	[TooltipAttribute] // RVA: 0xE28030 Offset: 0xE28030 VA: 0xE28030
	public int iterations; // 0x4
	[TooltipAttribute] // RVA: 0xE28068 Offset: 0xE28068 VA: 0xE28068
	[RangeAttribute] // RVA: 0xE28068 Offset: 0xE28068 VA: 0xE28068
	public float SORFactor; // 0x8
	[TooltipAttribute] // RVA: 0xE280C0 Offset: 0xE280C0 VA: 0xE280C0
	public bool enabled; // 0xC

	// Methods

	// RVA: 0xF56814 Offset: 0xF56814 VA: 0xF56814
	public void .ctor(bool enabled, Oni.ConstraintParameters.EvaluationOrder order, int iterations) { }
}

// Namespace: 
