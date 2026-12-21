// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425653-425704

public abstract class Grounder : MonoBehaviour // TypeDefIndex: 7925
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2D724 Offset: 0xE2D724 VA: 0xE2D724
	[RangeAttribute] // RVA: 0xE2D724 Offset: 0xE2D724 VA: 0xE2D724
	public float weight; // 0x18
	[TooltipAttribute] // RVA: 0xE2D778 Offset: 0xE2D778 VA: 0xE2D778
	public Grounding solver; // 0x20
	public Grounder.GrounderDelegate OnPreGrounder; // 0x28
	public Grounder.GrounderDelegate OnPostGrounder; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE2D7B0 Offset: 0xE2D7B0 VA: 0xE2D7B0
	private bool <initiated>k__BackingField; // 0x38

	// Properties
	public bool initiated { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void ResetPosition();

	[CompilerGeneratedAttribute] // RVA: 0xE34FA0 Offset: 0xE34FA0 VA: 0xE34FA0
	// RVA: 0x234CE7C Offset: 0x234CE7C VA: 0x234CE7C
	public bool get_initiated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34FB0 Offset: 0xE34FB0 VA: 0xE34FB0
	// RVA: 0x234CE84 Offset: 0x234CE84 VA: 0x234CE84
	protected void set_initiated(bool value) { }

	// RVA: 0x234CE90 Offset: 0x234CE90 VA: 0x234CE90
	protected Vector3 GetSpineOffsetTarget() { }

	// RVA: 0x234D164 Offset: 0x234D164 VA: 0x234D164
	protected void LogWarning(string message) { }

	// RVA: 0x234CFD4 Offset: 0x234CFD4 VA: 0x234CFD4
	private Vector3 GetLegSpineBendVector(Grounding.Leg leg) { }

	// RVA: 0x234D198 Offset: 0x234D198 VA: 0x234D198
	private Vector3 GetLegSpineTangent(Grounding.Leg leg) { }

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract void OpenUserManual();

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract void OpenScriptReference();

	// RVA: 0x234D3A0 Offset: 0x234D3A0 VA: 0x234D3A0
	protected void .ctor() { }
}

// Namespace: 
