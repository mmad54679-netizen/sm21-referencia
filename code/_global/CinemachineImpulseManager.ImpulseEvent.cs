// namespace: (global)
// kind: class
// source: dump.cs lines 360738-360784

public class CinemachineImpulseManager.ImpulseEvent // TypeDefIndex: 6278
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0C6DC Offset: 0xE0C6DC VA: 0xE0C6DC
	public float m_StartTime; // 0x10
	[TooltipAttribute] // RVA: 0xE0C714 Offset: 0xE0C714 VA: 0xE0C714
	public CinemachineImpulseManager.EnvelopeDefinition m_Envelope; // 0x18
	[TooltipAttribute] // RVA: 0xE0C74C Offset: 0xE0C74C VA: 0xE0C74C
	public ISignalSource6D m_SignalSource; // 0x38
	[TooltipAttribute] // RVA: 0xE0C784 Offset: 0xE0C784 VA: 0xE0C784
	public Vector3 m_Position; // 0x40
	[TooltipAttribute] // RVA: 0xE0C7BC Offset: 0xE0C7BC VA: 0xE0C7BC
	public float m_Radius; // 0x4C
	[TooltipAttribute] // RVA: 0xE0C7F4 Offset: 0xE0C7F4 VA: 0xE0C7F4
	public CinemachineImpulseManager.ImpulseEvent.DirectionMode m_DirectionMode; // 0x50
	[TooltipAttribute] // RVA: 0xE0C82C Offset: 0xE0C82C VA: 0xE0C82C
	public int m_Channel; // 0x54
	[TooltipAttribute] // RVA: 0xE0C864 Offset: 0xE0C864 VA: 0xE0C864
	public CinemachineImpulseManager.ImpulseEvent.DissipationMode m_DissipationMode; // 0x58
	[TooltipAttribute] // RVA: 0xE0C89C Offset: 0xE0C89C VA: 0xE0C89C
	public float m_DissipationDistance; // 0x5C

	// Properties
	public bool Expired { get; }

	// Methods

	// RVA: 0x1E9307C Offset: 0x1E9307C VA: 0x1E9307C
	public bool get_Expired() { }

	// RVA: 0x1E93998 Offset: 0x1E93998 VA: 0x1E93998
	public void Cancel(float time, bool forceNoDecay) { }

	// RVA: 0x1E939D0 Offset: 0x1E939D0 VA: 0x1E939D0
	public float DistanceDecay(float distance) { }

	// RVA: 0x1E931E0 Offset: 0x1E931E0 VA: 0x1E931E0
	public bool GetDecayedSignal(Vector3 listenerPosition, bool use2D, out Vector3 pos, out Quaternion rot) { }

	// RVA: 0x1E93144 Offset: 0x1E93144 VA: 0x1E93144
	public void Clear() { }

	// RVA: 0x1E93760 Offset: 0x1E93760 VA: 0x1E93760
	internal void .ctor() { }
}

// Namespace: 
