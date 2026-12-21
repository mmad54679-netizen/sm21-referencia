// namespace: (global)
// kind: struct
// source: dump.cs lines 360695-360737

public struct CinemachineImpulseManager.EnvelopeDefinition // TypeDefIndex: 6277
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0C554 Offset: 0xE0C554 VA: 0xE0C554
	public AnimationCurve m_AttackShape; // 0x0
	[TooltipAttribute] // RVA: 0xE0C58C Offset: 0xE0C58C VA: 0xE0C58C
	public AnimationCurve m_DecayShape; // 0x8
	[TooltipAttribute] // RVA: 0xE0C5C4 Offset: 0xE0C5C4 VA: 0xE0C5C4
	public float m_AttackTime; // 0x10
	[TooltipAttribute] // RVA: 0xE0C5FC Offset: 0xE0C5FC VA: 0xE0C5FC
	public float m_SustainTime; // 0x14
	[TooltipAttribute] // RVA: 0xE0C634 Offset: 0xE0C634 VA: 0xE0C634
	public float m_DecayTime; // 0x18
	[TooltipAttribute] // RVA: 0xE0C66C Offset: 0xE0C66C VA: 0xE0C66C
	public bool m_ScaleWithImpact; // 0x1C
	[TooltipAttribute] // RVA: 0xE0C6A4 Offset: 0xE0C6A4 VA: 0xE0C6A4
	public bool m_HoldForever; // 0x1D

	// Properties
	public float Duration { get; }

	// Methods

	// RVA: 0x1E92820 Offset: 0x1E92820 VA: 0x1E92820
	public static CinemachineImpulseManager.EnvelopeDefinition Default() { }

	// RVA: 0xF48FD4 Offset: 0xF48FD4 VA: 0xF48FD4
	public float get_Duration() { }

	// RVA: 0xF48FF8 Offset: 0xF48FF8 VA: 0xF48FF8
	public float GetValueAt(float offset) { }

	// RVA: 0xF49000 Offset: 0xF49000 VA: 0xF49000
	public void ChangeStopTime(float offset, bool forceNoDecay) { }

	// RVA: 0xF49030 Offset: 0xF49030 VA: 0xF49030
	public void Clear() { }

	// RVA: 0xF49040 Offset: 0xF49040 VA: 0xF49040
	public void Validate() { }
}

// Namespace: 
