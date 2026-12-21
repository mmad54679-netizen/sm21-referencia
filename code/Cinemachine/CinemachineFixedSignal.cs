// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360480-360511

public class CinemachineFixedSignal : SignalSourceAsset // TypeDefIndex: 6268
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0B42C Offset: 0xE0B42C VA: 0xE0B42C
	public AnimationCurve m_XCurve; // 0x18
	[TooltipAttribute] // RVA: 0xE0B464 Offset: 0xE0B464 VA: 0xE0B464
	public AnimationCurve m_YCurve; // 0x20
	[TooltipAttribute] // RVA: 0xE0B49C Offset: 0xE0B49C VA: 0xE0B49C
	public AnimationCurve m_ZCurve; // 0x28

	// Properties
	public override float SignalDuration { get; }

	// Methods

	// RVA: 0x1E89514 Offset: 0x1E89514 VA: 0x1E89514 Slot: 6
	public override float get_SignalDuration() { }

	// RVA: 0x1E895C4 Offset: 0x1E895C4 VA: 0x1E895C4
	private float AxisDuration(AnimationCurve axis) { }

	// RVA: 0x1E89690 Offset: 0x1E89690 VA: 0x1E89690 Slot: 7
	public override void GetSignal(float timeSinceSignalStart, out Vector3 pos, out Quaternion rot) { }

	// RVA: 0x1E89788 Offset: 0x1E89788 VA: 0x1E89788
	private float AxisValue(AnimationCurve axis, float time) { }

	// RVA: 0x1E897E4 Offset: 0x1E897E4 VA: 0x1E897E4
	public void .ctor() { }
}

// Namespace: Cinemachine
