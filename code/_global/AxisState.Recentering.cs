// namespace: (global)
// kind: struct
// source: dump.cs lines 358455-358499

public struct AxisState.Recentering // TypeDefIndex: 6212
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0BEF4 Offset: 0xE0BEF4 VA: 0xE0BEF4
	public bool m_enabled; // 0x0
	[TooltipAttribute] // RVA: 0xE0BF2C Offset: 0xE0BF2C VA: 0xE0BF2C
	public float m_WaitTime; // 0x4
	[TooltipAttribute] // RVA: 0xE0BF64 Offset: 0xE0BF64 VA: 0xE0BF64
	public float m_RecenteringTime; // 0x8
	private float mLastAxisInputTime; // 0xC
	private float mRecenteringVelocity; // 0x10
	[SerializeField] // RVA: 0xE0BF9C Offset: 0xE0BF9C VA: 0xE0BF9C
	[HideInInspector] // RVA: 0xE0BF9C Offset: 0xE0BF9C VA: 0xE0BF9C
	[FormerlySerializedAsAttribute] // RVA: 0xE0BF9C Offset: 0xE0BF9C VA: 0xE0BF9C
	private int m_LegacyHeadingDefinition; // 0x14
	[SerializeField] // RVA: 0xE0BFF8 Offset: 0xE0BFF8 VA: 0xE0BFF8
	[HideInInspector] // RVA: 0xE0BFF8 Offset: 0xE0BFF8 VA: 0xE0BFF8
	[FormerlySerializedAsAttribute] // RVA: 0xE0BFF8 Offset: 0xE0BFF8 VA: 0xE0BFF8
	private int m_LegacyVelocityFilterStrength; // 0x18

	// Methods

	// RVA: 0xF5339C Offset: 0xF5339C VA: 0xF5339C
	public void .ctor(bool enabled, float waitTime, float recenteringTime) { }

	// RVA: 0xF533B8 Offset: 0xF533B8 VA: 0xF533B8
	public void Validate() { }

	// RVA: 0xF533C0 Offset: 0xF533C0 VA: 0xF533C0
	public void CopyStateFrom(ref AxisState.Recentering other) { }

	// RVA: 0xF533DC Offset: 0xF533DC VA: 0xF533DC
	public void CancelRecentering() { }

	// RVA: 0xF53408 Offset: 0xF53408 VA: 0xF53408
	public void RecenterNow() { }

	// RVA: 0xF53410 Offset: 0xF53410 VA: 0xF53410
	public void DoRecentering(ref AxisState axis, float deltaTime, float recenterTarget) { }

	// RVA: 0xF53418 Offset: 0xF53418 VA: 0xF53418
	internal bool LegacyUpgrade(ref int heading, ref int velocityFilter) { }
}

// Namespace: Cinemachine
