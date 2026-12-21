// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2278-2352

internal sealed class PKCS1 // TypeDefIndex: 67
{
	// Fields
	private static byte[] emptySHA1; // 0x0
	private static byte[] emptySHA256; // 0x8
	private static byte[] emptySHA384; // 0x10
	private static byte[] emptySHA512; // 0x18

	// Methods

	// RVA: 0x21DD0BC Offset: 0x21DD0BC VA: 0x21DD0BC
	private static bool Compare(byte[] array1, byte[] array2) { }

	// RVA: 0x21DD138 Offset: 0x21DD138 VA: 0x21DD138
	private static byte[] xor(byte[] array1, byte[] array2) { }

	// RVA: 0x21DD214 Offset: 0x21DD214 VA: 0x21DD214
	private static byte[] GetEmptyHash(HashAlgorithm hash) { }

	// RVA: 0x21DD3E8 Offset: 0x21DD3E8 VA: 0x21DD3E8
	public static byte[] I2OSP(int x, int size) { }

	// RVA: 0x21DD490 Offset: 0x21DD490 VA: 0x21DD490
	public static byte[] I2OSP(byte[] x, int size) { }

	// RVA: 0x21DD524 Offset: 0x21DD524 VA: 0x21DD524
	public static byte[] OS2IP(byte[] x) { }

	// RVA: 0x21DD5F8 Offset: 0x21DD5F8 VA: 0x21DD5F8
	public static byte[] RSAEP(RSA rsa, byte[] m) { }

	// RVA: 0x21DD618 Offset: 0x21DD618 VA: 0x21DD618
	public static byte[] RSADP(RSA rsa, byte[] c) { }

	// RVA: 0x21DD638 Offset: 0x21DD638 VA: 0x21DD638
	public static byte[] RSASP1(RSA rsa, byte[] m) { }

	// RVA: 0x21DD658 Offset: 0x21DD658 VA: 0x21DD658
	public static byte[] RSAVP1(RSA rsa, byte[] s) { }

	// RVA: 0x21DD678 Offset: 0x21DD678 VA: 0x21DD678
	public static byte[] Encrypt_OAEP(RSA rsa, HashAlgorithm hash, RandomNumberGenerator rng, byte[] M) { }

	// RVA: 0x21DDB30 Offset: 0x21DDB30 VA: 0x21DDB30
	public static byte[] Decrypt_OAEP(RSA rsa, HashAlgorithm hash, byte[] C) { }

	// RVA: 0x21DDE40 Offset: 0x21DDE40 VA: 0x21DDE40
	public static byte[] Sign_v15(RSA rsa, HashAlgorithm hash, byte[] hashValue) { }

	// RVA: 0x21DE1FC Offset: 0x21DE1FC VA: 0x21DE1FC
	internal static byte[] Sign_v15(RSA rsa, string hashName, byte[] hashValue) { }

	// RVA: 0x21DE6D0 Offset: 0x21DE6D0 VA: 0x21DE6D0
	public static bool Verify_v15(RSA rsa, HashAlgorithm hash, byte[] hashValue, byte[] signature) { }

	// RVA: 0x21DE950 Offset: 0x21DE950 VA: 0x21DE950
	internal static bool Verify_v15(RSA rsa, string hashName, byte[] hashValue, byte[] signature) { }

	// RVA: 0x21DE760 Offset: 0x21DE760 VA: 0x21DE760
	public static bool Verify_v15(RSA rsa, HashAlgorithm hash, byte[] hashValue, byte[] signature, bool tryNonStandardEncoding) { }

	// RVA: 0x21DDF00 Offset: 0x21DDF00 VA: 0x21DDF00
	public static byte[] Encode_v15(HashAlgorithm hash, byte[] hashValue, int emLength) { }

	// RVA: 0x21DD940 Offset: 0x21DD940 VA: 0x21DD940
	public static byte[] MGF1(HashAlgorithm hash, byte[] mgfSeed, int maskLen) { }

	// RVA: 0x21DE354 Offset: 0x21DE354 VA: 0x21DE354
	internal static HashAlgorithm CreateFromName(string name) { }

	// RVA: 0x21DEABC Offset: 0x21DEABC VA: 0x21DEABC
	private static void .cctor() { }
}

// Namespace: Mono.Security.Cryptography
