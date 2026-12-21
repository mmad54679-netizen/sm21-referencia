// namespace: UnityEngine
// kind: class
// source: dump.cs lines 289062-289143

internal class GUILayoutEntry // TypeDefIndex: 4507
{
	// Fields
	public float minWidth; // 0x10
	public float maxWidth; // 0x14
	public float minHeight; // 0x18
	public float maxHeight; // 0x1C
	public Rect rect; // 0x20
	public int stretchWidth; // 0x30
	public int stretchHeight; // 0x34
	public bool consideredForMargin; // 0x38
	private GUIStyle m_Style; // 0x40
	internal static Rect kDummyRect; // 0x0
	protected static int indent; // 0x10

	// Properties
	public GUIStyle style { get; set; }
	public virtual int marginLeft { get; }
	public virtual int marginRight { get; }
	public virtual int marginTop { get; }
	public virtual int marginBottom { get; }
	public int marginHorizontal { get; }
	public int marginVertical { get; }

	// Methods

	// RVA: 0x267AAC8 Offset: 0x267AAC8 VA: 0x267AAC8
	public GUIStyle get_style() { }

	// RVA: 0x267AAD0 Offset: 0x267AAD0 VA: 0x267AAD0
	public void set_style(GUIStyle value) { }

	// RVA: 0x267AAE0 Offset: 0x267AAE0 VA: 0x267AAE0 Slot: 4
	public virtual int get_marginLeft() { }

	// RVA: 0x267AB08 Offset: 0x267AB08 VA: 0x267AB08 Slot: 5
	public virtual int get_marginRight() { }

	// RVA: 0x267AB30 Offset: 0x267AB30 VA: 0x267AB30 Slot: 6
	public virtual int get_marginTop() { }

	// RVA: 0x267AB58 Offset: 0x267AB58 VA: 0x267AB58 Slot: 7
	public virtual int get_marginBottom() { }

	// RVA: 0x267AB80 Offset: 0x267AB80 VA: 0x267AB80
	public int get_marginHorizontal() { }

	// RVA: 0x267ABC0 Offset: 0x267ABC0 VA: 0x267ABC0
	public int get_marginVertical() { }

	// RVA: 0x267AC00 Offset: 0x267AC00 VA: 0x267AC00
	public void .ctor(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style) { }

	// RVA: 0x267AD1C Offset: 0x267AD1C VA: 0x267AD1C
	public void .ctor(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, GUIStyle _style, GUILayoutOption[] options) { }

	// RVA: 0x267AE30 Offset: 0x267AE30 VA: 0x267AE30 Slot: 8
	public virtual void CalcWidth() { }

	// RVA: 0x267AE34 Offset: 0x267AE34 VA: 0x267AE34 Slot: 9
	public virtual void CalcHeight() { }

	// RVA: 0x267AE38 Offset: 0x267AE38 VA: 0x267AE38 Slot: 10
	public virtual void SetHorizontal(float x, float width) { }

	// RVA: 0x267AE78 Offset: 0x267AE78 VA: 0x267AE78 Slot: 11
	public virtual void SetVertical(float y, float height) { }

	// RVA: 0x267AEB8 Offset: 0x267AEB8 VA: 0x267AEB8 Slot: 12
	protected virtual void ApplyStyleSettings(GUIStyle style) { }

	// RVA: 0x267B040 Offset: 0x267B040 VA: 0x267B040 Slot: 13
	public virtual void ApplyOptions(GUILayoutOption[] options) { }

	// RVA: 0x267B31C Offset: 0x267B31C VA: 0x267B31C Slot: 3
	public override string ToString() { }

	// RVA: 0x267B8C4 Offset: 0x267B8C4 VA: 0x267B8C4
	private static void .cctor() { }
}

// Namespace: UnityEngine
