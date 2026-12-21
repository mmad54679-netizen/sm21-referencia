// namespace: System.Xml
// kind: class
// source: dump.cs lines 178277-178301

internal class SecureStringHasher : IEqualityComparer<string> // TypeDefIndex: 1838
{
	// Fields
	private static SecureStringHasher.HashCodeOfStringDelegate hashCodeDelegate; // 0x0
	private int hashCodeRandomizer; // 0x10

	// Methods

	// RVA: 0x1B12F94 Offset: 0x1B12F94 VA: 0x1B12F94
	public void .ctor() { }

	// RVA: 0x1B12FC4 Offset: 0x1B12FC4 VA: 0x1B12FC4 Slot: 4
	public bool Equals(string x, string y) { }

	// RVA: 0x1B12FDC Offset: 0x1B12FDC VA: 0x1B12FDC Slot: 5
	public int GetHashCode(string key) { }

	// RVA: 0x1B135DC Offset: 0x1B135DC VA: 0x1B135DC
	private static int GetHashCodeOfString(string key, int sLen, long additionalEntropy) { }

	// RVA: 0x1B13074 Offset: 0x1B13074 VA: 0x1B13074
	private static SecureStringHasher.HashCodeOfStringDelegate GetHashCodeDelegate() { }
}

// Namespace: 
