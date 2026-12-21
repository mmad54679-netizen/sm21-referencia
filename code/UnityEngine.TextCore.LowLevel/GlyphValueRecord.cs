// namespace: UnityEngine.TextCore.LowLevel
// kind: struct
// source: dump.cs lines 296371-296419

public struct GlyphValueRecord : IEquatable<GlyphValueRecord> // TypeDefIndex: 4691
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDE73D4 Offset: 0xDE73D4 VA: 0xDE73D4
	[SerializeField] // RVA: 0xDE73D4 Offset: 0xDE73D4 VA: 0xDE73D4
	private float m_XPlacement; // 0x0
	[NativeNameAttribute] // RVA: 0xDE7420 Offset: 0xDE7420 VA: 0xDE7420
	[SerializeField] // RVA: 0xDE7420 Offset: 0xDE7420 VA: 0xDE7420
	private float m_YPlacement; // 0x4
	[NativeNameAttribute] // RVA: 0xDE746C Offset: 0xDE746C VA: 0xDE746C
	[SerializeField] // RVA: 0xDE746C Offset: 0xDE746C VA: 0xDE746C
	private float m_XAdvance; // 0x8
	[SerializeField] // RVA: 0xDE74B8 Offset: 0xDE74B8 VA: 0xDE74B8
	[NativeNameAttribute] // RVA: 0xDE74B8 Offset: 0xDE74B8 VA: 0xDE74B8
	private float m_YAdvance; // 0xC

	// Properties
	public float xPlacement { get; }
	public float yPlacement { get; }
	public float xAdvance { get; }
	public float yAdvance { get; }

	// Methods

	// RVA: 0xF6AA2C Offset: 0xF6AA2C VA: 0xF6AA2C
	public float get_xPlacement() { }

	// RVA: 0xF6AA34 Offset: 0xF6AA34 VA: 0xF6AA34
	public float get_yPlacement() { }

	// RVA: 0xF6AA3C Offset: 0xF6AA3C VA: 0xF6AA3C
	public float get_xAdvance() { }

	// RVA: 0xF6AA44 Offset: 0xF6AA44 VA: 0xF6AA44
	public float get_yAdvance() { }

	// RVA: 0xF6AA4C Offset: 0xF6AA4C VA: 0xF6AA4C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF6AA54 Offset: 0xF6AA54 VA: 0xF6AA54 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF6AA5C Offset: 0xF6AA5C VA: 0xF6AA5C Slot: 4
	public bool Equals(GlyphValueRecord other) { }
}

// Namespace: UnityEngine.TextCore.LowLevel
[UsedByNativeCodeAttribute] // RVA: 0xDE690C Offset: 0xDE690C VA: 0xDE690C
[Serializable]
