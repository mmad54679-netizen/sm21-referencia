// namespace: Cinemachine
// kind: struct
// source: dump.cs lines 359470-359502

public struct CinemachineInputAxisDriver // TypeDefIndex: 6232
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0ABB0 Offset: 0xE0ABB0 VA: 0xE0ABB0
	public float multiplier; // 0x0
	[TooltipAttribute] // RVA: 0xE0ABE8 Offset: 0xE0ABE8 VA: 0xE0ABE8
	public float accelTime; // 0x4
	[TooltipAttribute] // RVA: 0xE0AC20 Offset: 0xE0AC20 VA: 0xE0AC20
	public float decelTime; // 0x8
	[TooltipAttribute] // RVA: 0xE0AC58 Offset: 0xE0AC58 VA: 0xE0AC58
	public string name; // 0x10
	[NoSaveDuringPlayAttribute] // RVA: 0xE0AC90 Offset: 0xE0AC90 VA: 0xE0AC90
	[TooltipAttribute] // RVA: 0xE0AC90 Offset: 0xE0AC90 VA: 0xE0AC90
	public float inputValue; // 0x18
	private float mCurrentSpeed; // 0x1C
	private const float Epsilon = 0.0001;

	// Methods

	// RVA: 0xF49118 Offset: 0xF49118 VA: 0xF49118
	public void Validate() { }

	// RVA: 0xF49120 Offset: 0xF49120 VA: 0xF49120
	public bool Update(float deltaTime, ref AxisBase axis) { }

	// RVA: 0xF49128 Offset: 0xF49128 VA: 0xF49128
	private float ClampValue(ref AxisBase axis, float v) { }

	// RVA: 0xF4912C Offset: 0xF4912C VA: 0xF4912C
	public bool Update(float deltaTime, ref AxisState axis) { }
}

// Namespace: Cinemachine
