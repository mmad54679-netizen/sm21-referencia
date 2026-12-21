// namespace: TMPro
// kind: struct
// source: dump.cs lines 390326-390383

internal struct FloatTween : ITweenValue // TypeDefIndex: 7054
{
	// Fields
	private FloatTween.FloatTweenCallback m_Target; // 0x0
	private float m_StartValue; // 0x8
	private float m_TargetValue; // 0xC
	private float m_Duration; // 0x10
	private bool m_IgnoreTimeScale; // 0x14

	// Properties
	public float startValue { get; set; }
	public float targetValue { get; set; }
	public float duration { get; set; }
	public bool ignoreTimeScale { get; set; }

	// Methods

	// RVA: 0xF3067C Offset: 0xF3067C VA: 0xF3067C
	public float get_startValue() { }

	// RVA: 0xF30684 Offset: 0xF30684 VA: 0xF30684
	public void set_startValue(float value) { }

	// RVA: 0xF3068C Offset: 0xF3068C VA: 0xF3068C
	public float get_targetValue() { }

	// RVA: 0xF30694 Offset: 0xF30694 VA: 0xF30694
	public void set_targetValue(float value) { }

	// RVA: 0xF3069C Offset: 0xF3069C VA: 0xF3069C Slot: 6
	public float get_duration() { }

	// RVA: 0xF306A4 Offset: 0xF306A4 VA: 0xF306A4
	public void set_duration(float value) { }

	// RVA: 0xF306AC Offset: 0xF306AC VA: 0xF306AC Slot: 5
	public bool get_ignoreTimeScale() { }

	// RVA: 0xF306B4 Offset: 0xF306B4 VA: 0xF306B4
	public void set_ignoreTimeScale(bool value) { }

	// RVA: 0xF306C0 Offset: 0xF306C0 VA: 0xF306C0 Slot: 4
	public void TweenValue(float floatPercentage) { }

	// RVA: 0xF306C8 Offset: 0xF306C8 VA: 0xF306C8
	public void AddOnChangedCallback(UnityAction<float> callback) { }

	// RVA: 0xF306D0 Offset: 0xF306D0 VA: 0xF306D0
	public bool GetIgnoreTimescale() { }

	// RVA: 0xF306D8 Offset: 0xF306D8 VA: 0xF306D8
	public float GetDuration() { }

	// RVA: 0xF306E0 Offset: 0xF306E0 VA: 0xF306E0 Slot: 7
	public bool ValidTarget() { }
}

// Namespace: 
