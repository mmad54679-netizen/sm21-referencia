// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85922-86010

internal static class Utils // TypeDefIndex: 1039
{
	// Fields
	internal const int DefaultRsaProviderType = 1;
	private static RNGCryptoServiceProvider _rng; // 0x0

	// Properties
	internal static RNGCryptoServiceProvider StaticRandomNumberGenerator { get; }

	// Methods

	// RVA: 0x24A02B4 Offset: 0x24A02B4 VA: 0x24A02B4
	private static void .cctor() { }

	// RVA: 0x2493F24 Offset: 0x2493F24 VA: 0x2493F24
	internal static RNGCryptoServiceProvider get_StaticRandomNumberGenerator() { }

	// RVA: 0x249507C Offset: 0x249507C VA: 0x249507C
	internal static byte[] GenerateRandom(int keySize) { }

	// RVA: 0x249F9D4 Offset: 0x249F9D4 VA: 0x249F9D4
	internal static bool HasAlgorithm(int dwCalg, int dwKeySize) { }

	// RVA: 0x248DEC8 Offset: 0x248DEC8 VA: 0x248DEC8
	internal static string DiscardWhiteSpaces(string inputBuffer) { }

	// RVA: 0x24A02B8 Offset: 0x24A02B8 VA: 0x24A02B8
	internal static string DiscardWhiteSpaces(string inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x24A0468 Offset: 0x24A0468 VA: 0x24A0468
	internal static int ConvertByteArrayToInt(byte[] input) { }

	// RVA: 0x24A04D4 Offset: 0x24A04D4 VA: 0x24A04D4
	internal static byte[] ConvertIntToByteArray(int dwInput) { }

	// RVA: 0x24A0604 Offset: 0x24A0604 VA: 0x24A0604
	internal static void ConvertIntToByteArray(uint dwInput, ref byte[] counter) { }

	// RVA: 0x249F5C8 Offset: 0x249F5C8 VA: 0x249F5C8
	internal static byte[] FixupKeyParity(byte[] key) { }

	// RVA: 0x24A0680 Offset: 0x24A0680 VA: 0x24A0680
	internal static void DWORDFromLittleEndian(uint* x, int digits, byte* block) { }

	// RVA: 0x24A06CC Offset: 0x24A06CC VA: 0x24A06CC
	internal static void DWORDToLittleEndian(byte[] block, uint[] x, int digits) { }

	// RVA: 0x249A1A8 Offset: 0x249A1A8 VA: 0x249A1A8
	internal static void DWORDFromBigEndian(uint* x, int digits, byte* block) { }

	// RVA: 0x249A0A8 Offset: 0x249A0A8 VA: 0x249A0A8
	internal static void DWORDToBigEndian(byte[] block, uint[] x, int digits) { }

	// RVA: 0x249C170 Offset: 0x249C170 VA: 0x249C170
	internal static void QuadWordFromBigEndian(ulong* x, int digits, byte* block) { }

	// RVA: 0x249BFAC Offset: 0x249BFAC VA: 0x249BFAC
	internal static void QuadWordToBigEndian(byte[] block, ulong[] x, int digits) { }

	// RVA: 0x2494968 Offset: 0x2494968 VA: 0x2494968
	internal static byte[] Int(uint i) { }

	// RVA: 0x24921AC Offset: 0x24921AC VA: 0x24921AC
	internal static byte[] RsaOaepEncrypt(RSA rsa, HashAlgorithm hash, PKCS1MaskGenerationMethod mgf, RandomNumberGenerator rng, byte[] data) { }

	// RVA: 0x2491964 Offset: 0x2491964 VA: 0x2491964
	internal static byte[] RsaOaepDecrypt(RSA rsa, HashAlgorithm hash, PKCS1MaskGenerationMethod mgf, byte[] encryptedData) { }

	// RVA: 0x24A07CC Offset: 0x24A07CC VA: 0x24A07CC
	internal static byte[] RsaPkcs1Padding(RSA rsa, byte[] oid, byte[] hash) { }

	// RVA: 0x24A0A84 Offset: 0x24A0A84 VA: 0x24A0A84
	internal static bool CompareBigIntArrays(byte[] lhs, byte[] rhs) { }

	// RVA: 0x24A0BB4 Offset: 0x24A0BB4 VA: 0x24A0BB4
	internal static HashAlgorithmName OidToHashAlgorithmName(string oid) { }

	// RVA: 0x2491B0C Offset: 0x2491B0C VA: 0x2491B0C
	internal static bool DoesRsaKeyOverride(RSA rsaKey, string methodName, Type[] parameterTypes) { }

	// RVA: 0x24A0CC8 Offset: 0x24A0CC8 VA: 0x24A0CC8
	private static bool DoesRsaKeyOverrideSlowPath(Type t, string methodName, Type[] parameterTypes) { }

	// RVA: 0x24A0DA8 Offset: 0x24A0DA8 VA: 0x24A0DA8
	internal static bool _ProduceLegacyHmacValues() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD916A0 Offset: 0xD916A0 VA: 0xD916A0
