// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 303202-303252

public class Shadow : BaseMeshEffect // TypeDefIndex: 4835
{
	// Fields
	[SerializeField] // RVA: 0xDEB98C Offset: 0xDEB98C VA: 0xDEB98C
	private Color m_EffectColor; // 0x20
	[SerializeField] // RVA: 0xDEB99C Offset: 0xDEB99C VA: 0xDEB99C
	private Vector2 m_EffectDistance; // 0x30
	[SerializeField] // RVA: 0xDEB9AC Offset: 0xDEB9AC VA: 0xDEB9AC
	private bool m_UseGraphicAlpha; // 0x38
	private const float kMaxEffectDistance = 600;

	// Properties
	public Color effectColor { get; set; }
	public Vector2 effectDistance { get; set; }
	public bool useGraphicAlpha { get; set; }

	// Methods

	// RVA: 0x2165F5C Offset: 0x2165F5C VA: 0x2165F5C
	protected void .ctor() { }

	// RVA: 0x2172B5C Offset: 0x2172B5C VA: 0x2172B5C
	public Color get_effectColor() { }

	// RVA: 0x2172B68 Offset: 0x2172B68 VA: 0x2172B68
	public void set_effectColor(Color value) { }

	// RVA: 0x2172C4C Offset: 0x2172C4C VA: 0x2172C4C
	public Vector2 get_effectDistance() { }

	// RVA: 0x2172C54 Offset: 0x2172C54 VA: 0x2172C54
	public void set_effectDistance(Vector2 value) { }

	// RVA: 0x2172D94 Offset: 0x2172D94 VA: 0x2172D94
	public bool get_useGraphicAlpha() { }

	// RVA: 0x2172D9C Offset: 0x2172D9C VA: 0x2172D9C
	public void set_useGraphicAlpha(bool value) { }

	// RVA: 0x21661F4 Offset: 0x21661F4 VA: 0x21661F4
	protected void ApplyShadowZeroAlloc(List<UIVertex> verts, Color32 color, int start, int end, float x, float y) { }

	// RVA: 0x2172E68 Offset: 0x2172E68 VA: 0x2172E68
	protected void ApplyShadow(List<UIVertex> verts, Color32 color, int start, int end, float x, float y) { }

	// RVA: 0x2172E70 Offset: 0x2172E70 VA: 0x2172E70 Slot: 20
	public override void ModifyMesh(VertexHelper vh) { }
}

// Namespace: UnityEngine.UI.Collections
[DefaultMemberAttribute] // RVA: 0xDE9AA4 Offset: 0xDE9AA4 VA: 0xDE9AA4
