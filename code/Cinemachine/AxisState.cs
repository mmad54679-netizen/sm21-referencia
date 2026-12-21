// namespace: Cinemachine
// kind: struct
// source: dump.cs lines 358361-358443

public struct AxisState // TypeDefIndex: 6210
{
	// Fields
	[NoSaveDuringPlayAttribute] // RVA: 0xE0A51C Offset: 0xE0A51C VA: 0xE0A51C
	[TooltipAttribute] // RVA: 0xE0A51C Offset: 0xE0A51C VA: 0xE0A51C
	public float Value; // 0x0
	[TooltipAttribute] // RVA: 0xE0A568 Offset: 0xE0A568 VA: 0xE0A568
	public AxisState.SpeedMode m_SpeedMode; // 0x4
	[TooltipAttribute] // RVA: 0xE0A5A0 Offset: 0xE0A5A0 VA: 0xE0A5A0
	public float m_MaxSpeed; // 0x8
	[TooltipAttribute] // RVA: 0xE0A5D8 Offset: 0xE0A5D8 VA: 0xE0A5D8
	public float m_AccelTime; // 0xC
	[TooltipAttribute] // RVA: 0xE0A610 Offset: 0xE0A610 VA: 0xE0A610
	public float m_DecelTime; // 0x10
	[FormerlySerializedAsAttribute] // RVA: 0xE0A648 Offset: 0xE0A648 VA: 0xE0A648
	[TooltipAttribute] // RVA: 0xE0A648 Offset: 0xE0A648 VA: 0xE0A648
	public string m_InputAxisName; // 0x18
	[NoSaveDuringPlayAttribute] // RVA: 0xE0A6A8 Offset: 0xE0A6A8 VA: 0xE0A6A8
	[TooltipAttribute] // RVA: 0xE0A6A8 Offset: 0xE0A6A8 VA: 0xE0A6A8
	public float m_InputAxisValue; // 0x20
	[FormerlySerializedAsAttribute] // RVA: 0xE0A6F4 Offset: 0xE0A6F4 VA: 0xE0A6F4
	[TooltipAttribute] // RVA: 0xE0A6F4 Offset: 0xE0A6F4 VA: 0xE0A6F4
	public bool m_InvertInput; // 0x24
	[TooltipAttribute] // RVA: 0xE0A754 Offset: 0xE0A754 VA: 0xE0A754
	public float m_MinValue; // 0x28
	[TooltipAttribute] // RVA: 0xE0A78C Offset: 0xE0A78C VA: 0xE0A78C
	public float m_MaxValue; // 0x2C
	[TooltipAttribute] // RVA: 0xE0A7C4 Offset: 0xE0A7C4 VA: 0xE0A7C4
	public bool m_Wrap; // 0x30
	[TooltipAttribute] // RVA: 0xE0A7FC Offset: 0xE0A7FC VA: 0xE0A7FC
	public AxisState.Recentering m_Recentering; // 0x34
	private float mCurrentSpeed; // 0x50
	private const float Epsilon = 0.0001;
	[CompilerGeneratedAttribute] // RVA: 0xE0A834 Offset: 0xE0A834 VA: 0xE0A834
	private bool <ValueRangeLocked>k__BackingField; // 0x54
	[CompilerGeneratedAttribute] // RVA: 0xE0A844 Offset: 0xE0A844 VA: 0xE0A844
	private bool <HasRecentering>k__BackingField; // 0x55

	// Properties
	public bool ValueRangeLocked { get; set; }
	public bool HasRecentering { get; set; }

	// Methods

	// RVA: 0xF532D4 Offset: 0xF532D4 VA: 0xF532D4
	public void .ctor(float minValue, float maxValue, bool wrap, bool rangeLocked, float maxSpeed, float accelTime, float decelTime, string name, bool invert) { }

	// RVA: 0xF53340 Offset: 0xF53340 VA: 0xF53340
	public void Validate() { }

	// RVA: 0xF53348 Offset: 0xF53348 VA: 0xF53348
	public void Reset() { }

	// RVA: 0xF53354 Offset: 0xF53354 VA: 0xF53354
	public bool Update(float deltaTime) { }

	// RVA: 0xF5335C Offset: 0xF5335C VA: 0xF5335C
	private float ClampValue(float v) { }

	// RVA: 0xF53364 Offset: 0xF53364 VA: 0xF53364
	private bool MaxSpeedUpdate(float input, float deltaTime) { }

	// RVA: 0xF5336C Offset: 0xF5336C VA: 0xF5336C
	private float GetMaxSpeed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC48 Offset: 0xE0CC48 VA: 0xE0CC48
	// RVA: 0xF53374 Offset: 0xF53374 VA: 0xF53374
	public bool get_ValueRangeLocked() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC58 Offset: 0xE0CC58 VA: 0xE0CC58
	// RVA: 0xF5337C Offset: 0xF5337C VA: 0xF5337C
	public void set_ValueRangeLocked(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC68 Offset: 0xE0CC68 VA: 0xE0CC68
	// RVA: 0xF53388 Offset: 0xF53388 VA: 0xF53388
	public bool get_HasRecentering() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC78 Offset: 0xE0CC78 VA: 0xE0CC78
	// RVA: 0xF53390 Offset: 0xF53390 VA: 0xF53390
	public void set_HasRecentering(bool value) { }
}

// Namespace: 
