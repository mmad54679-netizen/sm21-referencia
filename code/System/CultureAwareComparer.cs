// namespace: System
// kind: class
// source: dump.cs lines 52124-52154

internal sealed class CultureAwareComparer : StringComparer // TypeDefIndex: 304
{
	// Fields
	private CompareInfo _compareInfo; // 0x10
	private bool _ignoreCase; // 0x18
	[OptionalFieldAttribute] // RVA: 0xD95D5C Offset: 0xD95D5C VA: 0xD95D5C
	private CompareOptions _options; // 0x1C

	// Methods

	// RVA: 0x21ED550 Offset: 0x21ED550 VA: 0x21ED550
	internal void .ctor(CultureInfo culture, bool ignoreCase) { }

	// RVA: 0x21ED5FC Offset: 0x21ED5FC VA: 0x21ED5FC Slot: 10
	public override int Compare(string x, string y) { }

	// RVA: 0x21ED64C Offset: 0x21ED64C VA: 0x21ED64C Slot: 11
	public override bool Equals(string x, string y) { }

	// RVA: 0x21ED6A0 Offset: 0x21ED6A0 VA: 0x21ED6A0 Slot: 12
	public override int GetHashCode(string obj) { }

	// RVA: 0x21ED744 Offset: 0x21ED744 VA: 0x21ED744 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x21ED80C Offset: 0x21ED80C VA: 0x21ED80C Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System
[Serializable]
