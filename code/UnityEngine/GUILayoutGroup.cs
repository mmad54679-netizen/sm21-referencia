// namespace: UnityEngine
// kind: class
// source: dump.cs lines 289165-289246

internal class GUILayoutGroup : GUILayoutEntry // TypeDefIndex: 4509
{
	// Fields
	public List<GUILayoutEntry> entries; // 0x48
	public bool isVertical; // 0x50
	public bool resetCoords; // 0x51
	public float spacing; // 0x54
	public bool sameSize; // 0x58
	public bool isWindow; // 0x59
	public int windowID; // 0x5C
	private int m_Cursor; // 0x60
	protected int m_StretchableCountX; // 0x64
	protected int m_StretchableCountY; // 0x68
	protected bool m_UserSpecifiedWidth; // 0x6C
	protected bool m_UserSpecifiedHeight; // 0x6D
	protected float m_ChildMinWidth; // 0x70
	protected float m_ChildMaxWidth; // 0x74
	protected float m_ChildMinHeight; // 0x78
	protected float m_ChildMaxHeight; // 0x7C
	protected int m_MarginLeft; // 0x80
	protected int m_MarginRight; // 0x84
	protected int m_MarginTop; // 0x88
	protected int m_MarginBottom; // 0x8C

	// Properties
	public override int marginLeft { get; }
	public override int marginRight { get; }
	public override int marginTop { get; }
	public override int marginBottom { get; }

	// Methods

	// RVA: 0x267B94C Offset: 0x267B94C VA: 0x267B94C Slot: 4
	public override int get_marginLeft() { }

	// RVA: 0x267B954 Offset: 0x267B954 VA: 0x267B954 Slot: 5
	public override int get_marginRight() { }

	// RVA: 0x267B95C Offset: 0x267B95C VA: 0x267B95C Slot: 6
	public override int get_marginTop() { }

	// RVA: 0x267B964 Offset: 0x267B964 VA: 0x267B964 Slot: 7
	public override int get_marginBottom() { }

	// RVA: 0x267B96C Offset: 0x267B96C VA: 0x267B96C
	public void .ctor() { }

	// RVA: 0x267BA64 Offset: 0x267BA64 VA: 0x267BA64 Slot: 13
	public override void ApplyOptions(GUILayoutOption[] options) { }

	// RVA: 0x267BB94 Offset: 0x267BB94 VA: 0x267BB94 Slot: 12
	protected override void ApplyStyleSettings(GUIStyle style) { }

	// RVA: 0x267BC0C Offset: 0x267BC0C VA: 0x267BC0C
	public void ResetCursor() { }

	// RVA: 0x267BC14 Offset: 0x267BC14 VA: 0x267BC14
	public GUILayoutEntry GetNext() { }

	// RVA: 0x267BEA0 Offset: 0x267BEA0 VA: 0x267BEA0
	public Rect GetLast() { }

	// RVA: 0x267C1E8 Offset: 0x267C1E8 VA: 0x267C1E8
	public void Add(GUILayoutEntry e) { }

	// RVA: 0x267C250 Offset: 0x267C250 VA: 0x267C250 Slot: 8
	public override void CalcWidth() { }

	// RVA: 0x267CA14 Offset: 0x267CA14 VA: 0x267CA14 Slot: 10
	public override void SetHorizontal(float x, float width) { }

	// RVA: 0x267D31C Offset: 0x267D31C VA: 0x267D31C Slot: 9
	public override void CalcHeight() { }

	// RVA: 0x267D9C4 Offset: 0x267D9C4 VA: 0x267D9C4 Slot: 11
	public override void SetVertical(float y, float height) { }

	// RVA: 0x267E2C8 Offset: 0x267E2C8 VA: 0x267E2C8 Slot: 3
	public override string ToString() { }
}

// Namespace: UnityEngine
