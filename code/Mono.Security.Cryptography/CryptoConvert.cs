// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 1971-2024

internal sealed class CryptoConvert // TypeDefIndex: 60
{
	// Methods

	// RVA: 0x21D5DB0 Offset: 0x21D5DB0 VA: 0x21D5DB0
	private static int ToInt32LE(byte[] bytes, int offset) { }

	// RVA: 0x21D5E30 Offset: 0x21D5E30 VA: 0x21D5E30
	private static uint ToUInt32LE(byte[] bytes, int offset) { }

	// RVA: 0x21D5EB0 Offset: 0x21D5EB0 VA: 0x21D5EB0
	private static byte[] GetBytesLE(int val) { }

	// RVA: 0x21D5F54 Offset: 0x21D5F54 VA: 0x21D5F54
	private static byte[] Trim(byte[] array) { }

	// RVA: 0x21D6024 Offset: 0x21D6024 VA: 0x21D6024
	public static RSA FromCapiPrivateKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x21D65CC Offset: 0x21D65CC VA: 0x21D65CC
	public static DSA FromCapiPrivateKeyBlobDSA(byte[] blob, int offset) { }

	// RVA: 0x21D6A54 Offset: 0x21D6A54 VA: 0x21D6A54
	public static byte[] ToCapiPrivateKeyBlob(RSA rsa) { }

	// RVA: 0x21D6E18 Offset: 0x21D6E18 VA: 0x21D6E18
	public static byte[] ToCapiPrivateKeyBlob(DSA dsa) { }

	// RVA: 0x21D70E8 Offset: 0x21D70E8 VA: 0x21D70E8
	public static RSA FromCapiPublicKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x21D7520 Offset: 0x21D7520 VA: 0x21D7520
	public static DSA FromCapiPublicKeyBlobDSA(byte[] blob, int offset) { }

	// RVA: 0x21D79B0 Offset: 0x21D79B0 VA: 0x21D79B0
	public static byte[] ToCapiPublicKeyBlob(RSA rsa) { }

	// RVA: 0x21D7BE0 Offset: 0x21D7BE0 VA: 0x21D7BE0
	public static byte[] ToCapiPublicKeyBlob(DSA dsa) { }

	// RVA: 0x21D7EC4 Offset: 0x21D7EC4 VA: 0x21D7EC4
	public static RSA FromCapiKeyBlob(byte[] blob) { }

	// RVA: 0x21D7ECC Offset: 0x21D7ECC VA: 0x21D7ECC
	public static RSA FromCapiKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x21D802C Offset: 0x21D802C VA: 0x21D802C
	public static DSA FromCapiKeyBlobDSA(byte[] blob) { }

	// RVA: 0x21D8034 Offset: 0x21D8034 VA: 0x21D8034
	public static DSA FromCapiKeyBlobDSA(byte[] blob, int offset) { }
}

// Namespace: Mono.Security.Cryptography
