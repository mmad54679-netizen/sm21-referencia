// namespace: UnityEngine.UI.CoroutineTween
// kind: struct
// source: dump.cs lines 303538-303595

internal struct FloatTween : ITweenValue // TypeDefIndex: 4841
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

	// RVA: 0xF3C9B0 Offset: 0xF3C9B0 VA: 0xF3C9B0
	public float get_startValue() { }

	// RVA: 0xF3C9B8 Offset: 0xF3C9B8 VA: 0xF3C9B8
	public void set_startValue(float value) { }

	// RVA: 0xF3C9C0 Offset: 0xF3C9C0 VA: 0xF3C9C0
	public float get_targetValue() { }

	// RVA: 0xF3C9C8 Offset: 0xF3C9C8 VA: 0xF3C9C8
	public void set_targetValue(float value) { }

	// RVA: 0xF3C9D0 Offset: 0xF3C9D0 VA: 0xF3C9D0 Slot: 6
	public float get_duration() { }

	// RVA: 0xF3C9D8 Offset: 0xF3C9D8 VA: 0xF3C9D8
	public void set_duration(float value) { }

	// RVA: 0xF3C9E0 Offset: 0xF3C9E0 VA: 0xF3C9E0 Slot: 5
	public bool get_ignoreTimeScale() { }

	// RVA: 0xF3C9E8 Offset: 0xF3C9E8 VA: 0xF3C9E8
	public void set_ignoreTimeScale(bool value) { }

	// RVA: 0xF3C9F4 Offset: 0xF3C9F4 VA: 0xF3C9F4 Slot: 4
	public void TweenValue(float floatPercentage) { }

	// RVA: 0xF3C9FC Offset: 0xF3C9FC VA: 0xF3C9FC
	public void AddOnChangedCallback(UnityAction<float> callback) { }

	// RVA: 0xF3CA04 Offset: 0xF3CA04 VA: 0xF3CA04
	public bool GetIgnoreTimescale() { }

	// RVA: 0xF3CA0C Offset: 0xF3CA0C VA: 0xF3CA0C
	public float GetDuration() { }

	// RVA: 0xF3CA14 Offset: 0xF3CA14 VA: 0xF3CA14 Slot: 7
	public bool ValidTarget() { }
}

// Namespace: 
