// namespace: UnityEngine.UI.CoroutineTween
// kind: struct
// source: dump.cs lines 303453-303518

internal struct ColorTween : ITweenValue // TypeDefIndex: 4838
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

	// RVA: 0xF3C8E0 Offset: 0xF3C8E0 VA: 0xF3C8E0
	public Color get_startColor() { }

	// RVA: 0xF3C8EC Offset: 0xF3C8EC VA: 0xF3C8EC
	public void set_startColor(Color value) { }

	// RVA: 0xF3C8F8 Offset: 0xF3C8F8 VA: 0xF3C8F8
	public Color get_targetColor() { }

	// RVA: 0xF3C904 Offset: 0xF3C904 VA: 0xF3C904
	public void set_targetColor(Color value) { }

	// RVA: 0xF3C910 Offset: 0xF3C910 VA: 0xF3C910
	public ColorTween.ColorTweenMode get_tweenMode() { }

	// RVA: 0xF3C918 Offset: 0xF3C918 VA: 0xF3C918
	public void set_tweenMode(ColorTween.ColorTweenMode value) { }

	// RVA: 0xF3C920 Offset: 0xF3C920 VA: 0xF3C920 Slot: 6
	public float get_duration() { }

	// RVA: 0xF3C928 Offset: 0xF3C928 VA: 0xF3C928
	public void set_duration(float value) { }

	// RVA: 0xF3C930 Offset: 0xF3C930 VA: 0xF3C930 Slot: 5
	public bool get_ignoreTimeScale() { }

	// RVA: 0xF3C938 Offset: 0xF3C938 VA: 0xF3C938
	public void set_ignoreTimeScale(bool value) { }

	// RVA: 0xF3C944 Offset: 0xF3C944 VA: 0xF3C944 Slot: 4
	public void TweenValue(float floatPercentage) { }

	// RVA: 0xF3C94C Offset: 0xF3C94C VA: 0xF3C94C
	public void AddOnChangedCallback(UnityAction<Color> callback) { }

	// RVA: 0xF3C954 Offset: 0xF3C954 VA: 0xF3C954
	public bool GetIgnoreTimescale() { }

	// RVA: 0xF3C95C Offset: 0xF3C95C VA: 0xF3C95C
	public float GetDuration() { }

	// RVA: 0xF3C964 Offset: 0xF3C964 VA: 0xF3C964 Slot: 7
	public bool ValidTarget() { }
}

// Namespace: 
