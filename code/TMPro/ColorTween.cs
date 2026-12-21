// namespace: TMPro
// kind: struct
// source: dump.cs lines 390241-390306

internal struct ColorTween : ITweenValue // TypeDefIndex: 7051
{
	// Fields
	private ColorTween.ColorTweenCallback m_Target; // 0x0
	private Color m_StartColor; // 0x8
	private Color m_TargetColor; // 0x18
	private ColorTween.ColorTweenMode m_TweenMode; // 0x28
	private float m_Duration; // 0x2C
	private bool m_IgnoreTimeScale; // 0x30

	// Properties
	public Color startColor { get; set; }
	public Color targetColor { get; set; }
	public ColorTween.ColorTweenMode tweenMode { get; set; }
	public float duration { get; set; }
	public bool ignoreTimeScale { get; set; }

	// Methods

	// RVA: 0xF30598 Offset: 0xF30598 VA: 0xF30598
	public Color get_startColor() { }

	// RVA: 0xF305A4 Offset: 0xF305A4 VA: 0xF305A4
	public void set_startColor(Color value) { }

	// RVA: 0xF305B0 Offset: 0xF305B0 VA: 0xF305B0
	public Color get_targetColor() { }

	// RVA: 0xF305BC Offset: 0xF305BC VA: 0xF305BC
	public void set_targetColor(Color value) { }

	// RVA: 0xF305C8 Offset: 0xF305C8 VA: 0xF305C8
	public ColorTween.ColorTweenMode get_tweenMode() { }

	// RVA: 0xF305D0 Offset: 0xF305D0 VA: 0xF305D0
	public void set_tweenMode(ColorTween.ColorTweenMode value) { }

	// RVA: 0xF305D8 Offset: 0xF305D8 VA: 0xF305D8 Slot: 6
	public float get_duration() { }

	// RVA: 0xF305E0 Offset: 0xF305E0 VA: 0xF305E0
	public void set_duration(float value) { }

	// RVA: 0xF305E8 Offset: 0xF305E8 VA: 0xF305E8 Slot: 5
	public bool get_ignoreTimeScale() { }

	// RVA: 0xF305F0 Offset: 0xF305F0 VA: 0xF305F0
	public void set_ignoreTimeScale(bool value) { }

	// RVA: 0xF305FC Offset: 0xF305FC VA: 0xF305FC Slot: 4
	public void TweenValue(float floatPercentage) { }

	// RVA: 0xF30604 Offset: 0xF30604 VA: 0xF30604
	public void AddOnChangedCallback(UnityAction<Color> callback) { }

	// RVA: 0xF3060C Offset: 0xF3060C VA: 0xF3060C
	public bool GetIgnoreTimescale() { }

	// RVA: 0xF30614 Offset: 0xF30614 VA: 0xF30614
	public float GetDuration() { }

	// RVA: 0xF3061C Offset: 0xF3061C VA: 0xF3061C Slot: 7
	public bool ValidTarget() { }
}

// Namespace: 
