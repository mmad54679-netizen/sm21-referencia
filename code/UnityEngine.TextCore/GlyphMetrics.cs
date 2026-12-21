// namespace: UnityEngine.TextCore
// kind: struct
// source: dump.cs lines 296230-296288

public struct GlyphMetrics : IEquatable<GlyphMetrics> // TypeDefIndex: 4688
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDE70DC Offset: 0xDE70DC VA: 0xDE70DC
	[SerializeField] // RVA: 0xDE70DC Offset: 0xDE70DC VA: 0xDE70DC
	private float m_Width; // 0x0
	[SerializeField] // RVA: 0xDE7128 Offset: 0xDE7128 VA: 0xDE7128
	[NativeNameAttribute] // RVA: 0xDE7128 Offset: 0xDE7128 VA: 0xDE7128
	private float m_Height; // 0x4
	[NativeNameAttribute] // RVA: 0xDE7174 Offset: 0xDE7174 VA: 0xDE7174
	[SerializeField] // RVA: 0xDE7174 Offset: 0xDE7174 VA: 0xDE7174
	private float m_HorizontalBearingX; // 0x8
	[NativeNameAttribute] // RVA: 0xDE71C0 Offset: 0xDE71C0 VA: 0xDE71C0
	[SerializeField] // RVA: 0xDE71C0 Offset: 0xDE71C0 VA: 0xDE71C0
	private float m_HorizontalBearingY; // 0xC
	[NativeNameAttribute] // RVA: 0xDE720C Offset: 0xDE720C VA: 0xDE720C
	[SerializeField] // RVA: 0xDE720C Offset: 0xDE720C VA: 0xDE720C
	private float m_HorizontalAdvance; // 0x10

	// Properties
	public float width { get; }
	public float height { get; }
	public float horizontalBearingX { get; }
	public float horizontalBearingY { get; }
	public float horizontalAdvance { get; }

	// Methods

	// RVA: 0xF6A924 Offset: 0xF6A924 VA: 0xF6A924
	public float get_width() { }

	// RVA: 0xF6A92C Offset: 0xF6A92C VA: 0xF6A92C
	public float get_height() { }

	// RVA: 0xF6A934 Offset: 0xF6A934 VA: 0xF6A934
	public float get_horizontalBearingX() { }

	// RVA: 0xF6A93C Offset: 0xF6A93C VA: 0xF6A93C
	public float get_horizontalBearingY() { }

	// RVA: 0xF6A944 Offset: 0xF6A944 VA: 0xF6A944
	public float get_horizontalAdvance() { }

	// RVA: 0xF6A94C Offset: 0xF6A94C VA: 0xF6A94C
	public void .ctor(float width, float height, float bearingX, float bearingY, float advance) { }

	// RVA: 0xF6A95C Offset: 0xF6A95C VA: 0xF6A95C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF6A964 Offset: 0xF6A964 VA: 0xF6A964 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6A96C Offset: 0xF6A96C VA: 0xF6A96C Slot: 4
	public bool Equals(GlyphMetrics other) { }
}

// Namespace: UnityEngine.TextCore
[UsedByNativeCodeAttribute] // RVA: 0xDE68DC Offset: 0xDE68DC VA: 0xDE68DC
[Serializable]
