// namespace: MoodkieSecurity
// kind: class
// source: dump.cs lines 433302-433352

public sealed class MD5Core // TypeDefIndex: 8086
{
	// Methods

	// RVA: 0x1EACF54 Offset: 0x1EACF54 VA: 0x1EACF54
	private void .ctor() { }

	// RVA: 0x1EACF5C Offset: 0x1EACF5C VA: 0x1EACF5C
	public static byte[] GetHash(string input, Encoding encoding) { }

	// RVA: 0x1EAD12C Offset: 0x1EAD12C VA: 0x1EAD12C
	public static byte[] GetHash(string input) { }

	// RVA: 0x1EAD190 Offset: 0x1EAD190 VA: 0x1EAD190
	public static string GetHashString(byte[] input) { }

	// RVA: 0x1EAD27C Offset: 0x1EAD27C VA: 0x1EAD27C
	public static string GetHashString(string input, Encoding encoding) { }

	// RVA: 0x1EAD354 Offset: 0x1EAD354 VA: 0x1EAD354
	public static string GetHashString(string input) { }

	// RVA: 0x1EAD034 Offset: 0x1EAD034 VA: 0x1EAD034
	public static byte[] GetHash(byte[] input) { }

	// RVA: 0x1EADE4C Offset: 0x1EADE4C VA: 0x1EADE4C
	internal static byte[] GetHashFinalBlock(byte[] input, int ibStart, int cbSize, ABCDStruct ABCD, long len) { }

	// RVA: 0x1EAD3B8 Offset: 0x1EAD3B8 VA: 0x1EAD3B8
	internal static void GetHashBlock(byte[] input, ref ABCDStruct ABCDValue, int ibStart) { }

	// RVA: 0x1EAE204 Offset: 0x1EAE204 VA: 0x1EAE204
	private static uint r1(uint a, uint b, uint c, uint d, uint x, int s, uint t) { }

	// RVA: 0x1EAE22C Offset: 0x1EAE22C VA: 0x1EAE22C
	private static uint r2(uint a, uint b, uint c, uint d, uint x, int s, uint t) { }

	// RVA: 0x1EAE254 Offset: 0x1EAE254 VA: 0x1EAE254
	private static uint r3(uint a, uint b, uint c, uint d, uint x, int s, uint t) { }

	// RVA: 0x1EAE278 Offset: 0x1EAE278 VA: 0x1EAE278
	private static uint r4(uint a, uint b, uint c, uint d, uint x, int s, uint t) { }

	// RVA: 0x1EAE29C Offset: 0x1EAE29C VA: 0x1EAE29C
	private static uint LSR(uint i, int s) { }

	// RVA: 0x1EAE090 Offset: 0x1EAE090 VA: 0x1EAE090
	private static uint[] Converter(byte[] input, int ibStart) { }
}

// Namespace: MoodkieSecurity
