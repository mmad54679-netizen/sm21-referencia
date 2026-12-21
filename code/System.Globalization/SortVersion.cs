// namespace: System.Globalization
// kind: class
// source: dump.cs lines 73054-73096

public sealed class SortVersion : IEquatable<SortVersion> // TypeDefIndex: 730
{
	// Fields
	private int m_NlsVersion; // 0x10
	private Guid m_SortId; // 0x14

	// Properties
	public int FullVersion { get; }
	public Guid SortId { get; }

	// Methods

	// RVA: 0x2435920 Offset: 0x2435920 VA: 0x2435920
	public int get_FullVersion() { }

	// RVA: 0x2435928 Offset: 0x2435928 VA: 0x2435928
	public Guid get_SortId() { }

	// RVA: 0x2435938 Offset: 0x2435938 VA: 0x2435938
	public void .ctor(int fullVersion, Guid sortId) { }

	// RVA: 0x243597C Offset: 0x243597C VA: 0x243597C
	internal void .ctor(int nlsVersion, int effectiveId, Guid customVersion) { }

	// RVA: 0x2435A88 Offset: 0x2435A88 VA: 0x2435A88 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2435B38 Offset: 0x2435B38 VA: 0x2435B38 Slot: 4
	public bool Equals(SortVersion other) { }

	// RVA: 0x2435C24 Offset: 0x2435C24 VA: 0x2435C24 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2435C04 Offset: 0x2435C04 VA: 0x2435C04
	public static bool op_Equality(SortVersion left, SortVersion right) { }

	// RVA: 0x2435B1C Offset: 0x2435B1C VA: 0x2435B1C
	public static bool op_Inequality(SortVersion left, SortVersion right) { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90328 Offset: 0xD90328 VA: 0xD90328
[Serializable]
