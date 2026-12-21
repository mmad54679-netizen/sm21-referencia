// namespace: System.Resources
// kind: class
// source: dump.cs lines 61317-61361

internal sealed class FastResourceComparer : IComparer, IEqualityComparer, IComparer<string>, IEqualityComparer<string> // TypeDefIndex: 481
{
	// Fields
	internal static readonly FastResourceComparer Default; // 0x0

	// Methods

	// RVA: 0x23E653C Offset: 0x23E653C VA: 0x23E653C Slot: 6
	public int GetHashCode(object key) { }

	// RVA: 0x23E6644 Offset: 0x23E6644 VA: 0x23E6644 Slot: 9
	public int GetHashCode(string key) { }

	// RVA: 0x23E65CC Offset: 0x23E65CC VA: 0x23E65CC
	internal static int HashFunction(string key) { }

	// RVA: 0x23E66A8 Offset: 0x23E66A8 VA: 0x23E66A8 Slot: 4
	public int Compare(object a, object b) { }

	// RVA: 0x23E6758 Offset: 0x23E6758 VA: 0x23E6758 Slot: 7
	public int Compare(string a, string b) { }

	// RVA: 0x23E6768 Offset: 0x23E6768 VA: 0x23E6768 Slot: 8
	public bool Equals(string a, string b) { }

	// RVA: 0x23E6778 Offset: 0x23E6778 VA: 0x23E6778 Slot: 5
	public bool Equals(object a, object b) { }

	// RVA: 0x23E6828 Offset: 0x23E6828 VA: 0x23E6828
	public static int CompareOrdinal(string a, byte[] bytes, int bCharLength) { }

	// RVA: 0x23E68E8 Offset: 0x23E68E8 VA: 0x23E68E8
	public static int CompareOrdinal(byte[] bytes, int aCharLength, string b) { }

	// RVA: 0x23E696C Offset: 0x23E696C VA: 0x23E696C
	internal static int CompareOrdinal(byte* a, int byteLen, string b) { }

	// RVA: 0x23E6A0C Offset: 0x23E6A0C VA: 0x23E6A0C
	public void .ctor() { }

	// RVA: 0x23E6A14 Offset: 0x23E6A14 VA: 0x23E6A14
	private static void .cctor() { }
}

// Namespace: System.Resources
