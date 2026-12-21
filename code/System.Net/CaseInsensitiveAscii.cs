// namespace: System.Net
// kind: class
// source: dump.cs lines 219204-219232

internal class CaseInsensitiveAscii : IEqualityComparer, IComparer // TypeDefIndex: 2840
{
	// Fields
	internal static readonly CaseInsensitiveAscii StaticInstance; // 0x0
	internal static readonly byte[] AsciiToLower; // 0x8

	// Methods

	// RVA: 0x1A0C150 Offset: 0x1A0C150 VA: 0x1A0C150 Slot: 5
	public int GetHashCode(object myObject) { }

	// RVA: 0x1A0C274 Offset: 0x1A0C274 VA: 0x1A0C274 Slot: 6
	public int Compare(object firstObject, object secondObject) { }

	// RVA: 0x1A0C3F8 Offset: 0x1A0C3F8 VA: 0x1A0C3F8
	private int FastGetHashCode(string myString) { }

	// RVA: 0x1A0C500 Offset: 0x1A0C500 VA: 0x1A0C500 Slot: 4
	public bool Equals(object firstObject, object secondObject) { }

	// RVA: 0x1A0C68C Offset: 0x1A0C68C VA: 0x1A0C68C
	public void .ctor() { }

	// RVA: 0x1A0C694 Offset: 0x1A0C694 VA: 0x1A0C694
	private static void .cctor() { }
}

// Namespace: System.Net
[Serializable]
