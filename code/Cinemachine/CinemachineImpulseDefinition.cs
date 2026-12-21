// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360523-360566

public class CinemachineImpulseDefinition // TypeDefIndex: 6270
{
	// Fields
	[CinemachineImpulseChannelPropertyAttribute] // RVA: 0xE0B4D4 Offset: 0xE0B4D4 VA: 0xE0B4D4
	[TooltipAttribute] // RVA: 0xE0B4D4 Offset: 0xE0B4D4 VA: 0xE0B4D4
	public int m_ImpulseChannel; // 0x10
	[HeaderAttribute] // RVA: 0xE0B520 Offset: 0xE0B520 VA: 0xE0B520
	[TooltipAttribute] // RVA: 0xE0B520 Offset: 0xE0B520 VA: 0xE0B520
	[CinemachineEmbeddedAssetPropertyAttribute] // RVA: 0xE0B520 Offset: 0xE0B520 VA: 0xE0B520
	public SignalSourceAsset m_RawSignal; // 0x18
	[TooltipAttribute] // RVA: 0xE0B594 Offset: 0xE0B594 VA: 0xE0B594
	public float m_AmplitudeGain; // 0x20
	[TooltipAttribute] // RVA: 0xE0B5CC Offset: 0xE0B5CC VA: 0xE0B5CC
	public float m_FrequencyGain; // 0x24
	[TooltipAttribute] // RVA: 0xE0B604 Offset: 0xE0B604 VA: 0xE0B604
	public CinemachineImpulseDefinition.RepeatMode m_RepeatMode; // 0x28
	[TooltipAttribute] // RVA: 0xE0B63C Offset: 0xE0B63C VA: 0xE0B63C
	public bool m_Randomize; // 0x2C
	[TooltipAttribute] // RVA: 0xE0B674 Offset: 0xE0B674 VA: 0xE0B674
	[CinemachineImpulseEnvelopePropertyAttribute] // RVA: 0xE0B674 Offset: 0xE0B674 VA: 0xE0B674
	public CinemachineImpulseManager.EnvelopeDefinition m_TimeEnvelope; // 0x30
	[HeaderAttribute] // RVA: 0xE0B6C0 Offset: 0xE0B6C0 VA: 0xE0B6C0
	[TooltipAttribute] // RVA: 0xE0B6C0 Offset: 0xE0B6C0 VA: 0xE0B6C0
	public float m_ImpactRadius; // 0x50
	[TooltipAttribute] // RVA: 0xE0B720 Offset: 0xE0B720 VA: 0xE0B720
	public CinemachineImpulseManager.ImpulseEvent.DirectionMode m_DirectionMode; // 0x54
	[TooltipAttribute] // RVA: 0xE0B758 Offset: 0xE0B758 VA: 0xE0B758
	public CinemachineImpulseManager.ImpulseEvent.DissipationMode m_DissipationMode; // 0x58
	[TooltipAttribute] // RVA: 0xE0B790 Offset: 0xE0B790 VA: 0xE0B790
	public float m_DissipationDistance; // 0x5C

	// Methods

	// RVA: 0x1E92150 Offset: 0x1E92150 VA: 0x1E92150
	public void OnValidate() { }

	// RVA: 0x1E92290 Offset: 0x1E92290 VA: 0x1E92290
	public void CreateEvent(Vector3 position, Vector3 velocity) { }

	// RVA: 0x1E927D0 Offset: 0x1E927D0 VA: 0x1E927D0
	public void .ctor() { }
}

// Namespace: 
