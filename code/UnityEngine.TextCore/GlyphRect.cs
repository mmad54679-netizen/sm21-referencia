// namespace: UnityEngine.TextCore
// kind: struct
// source: dump.cs lines 296170-296229

public struct GlyphRect : IEquatable<GlyphRect> // TypeDefIndex: 4687
{
	// Fields
	[SerializeField] // RVA: 0xDE6FAC Offset: 0xDE6FAC VA: 0xDE6FAC
	[NativeNameAttribute] // RVA: 0xDE6FAC Offset: 0xDE6FAC VA: 0xDE6FAC
	private int m_X; // 0x0
	[SerializeField] // RVA: 0xDE6FF8 Offset: 0xDE6FF8 VA: 0xDE6FF8
	[NativeNameAttribute] // RVA: 0xDE6FF8 Offset: 0xDE6FF8 VA: 0xDE6FF8
	private int m_Y; // 0x4
	[NativeNameAttribute] // RVA: 0xDE7044 Offset: 0xDE7044 VA: 0xDE7044
	[SerializeField] // RVA: 0xDE7044 Offset: 0xDE7044 VA: 0xDE7044
	private int m_Width; // 0x8
	[SerializeField] // RVA: 0xDE7090 Offset: 0xDE7090 VA: 0xDE7090
	[NativeNameAttribute] // RVA: 0xDE7090 Offset: 0xDE7090 VA: 0xDE7090
	private int m_Height; // 0xC
	private static readonly GlyphRect s_ZeroGlyphRect; // 0x0

	// Properties
	public int x { get; }
	public int y { get; }
	public int width { get; }
	public int height { get; }
	public static GlyphRect zero { get; }

	// Methods

	// RVA: 0xF6A9A4 Offset: 0xF6A9A4 VA: 0xF6A9A4
	public int get_x() { }

	// RVA: 0xF6A9AC Offset: 0xF6A9AC VA: 0xF6A9AC
	public int get_y() { }

	// RVA: 0xF6A9B4 Offset: 0xF6A9B4 VA: 0xF6A9B4
	public int get_width() { }

	// RVA: 0xF6A9BC Offset: 0xF6A9BC VA: 0xF6A9BC
	public int get_height() { }

	// RVA: 0x2BA5520 Offset: 0x2BA5520 VA: 0x2BA5520
	public static GlyphRect get_zero() { }

	// RVA: 0xF6A9C4 Offset: 0xF6A9C4 VA: 0xF6A9C4
	public void .ctor(int x, int y, int width, int height) { }

	// RVA: 0xF6A9D0 Offset: 0xF6A9D0 VA: 0xF6A9D0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF6A9D8 Offset: 0xF6A9D8 VA: 0xF6A9D8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6A9E0 Offset: 0xF6A9E0 VA: 0xF6A9E0 Slot: 4
	public bool Equals(GlyphRect other) { }

	// RVA: 0x2BA5734 Offset: 0x2BA5734 VA: 0x2BA5734
	private static void .cctor() { }
}

// Namespace: UnityEngine.TextCore
[UsedByNativeCodeAttribute] // RVA: 0xDE68CC Offset: 0xDE68CC VA: 0xDE68CC
[Serializable]
