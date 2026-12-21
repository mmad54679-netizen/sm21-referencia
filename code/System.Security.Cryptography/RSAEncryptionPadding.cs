// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 82730-82807

public sealed class RSAEncryptionPadding : IEquatable<RSAEncryptionPadding> // TypeDefIndex: 954
{
	// Fields
	private static readonly RSAEncryptionPadding s_pkcs1; // 0x0
	private static readonly RSAEncryptionPadding s_oaepSHA1; // 0x8
	private static readonly RSAEncryptionPadding s_oaepSHA256; // 0x10
	private static readonly RSAEncryptionPadding s_oaepSHA384; // 0x18
	private static readonly RSAEncryptionPadding s_oaepSHA512; // 0x20
	private RSAEncryptionPaddingMode _mode; // 0x10
	private HashAlgorithmName _oaepHashAlgorithm; // 0x18

	// Properties
	public static RSAEncryptionPadding Pkcs1 { get; }
	public static RSAEncryptionPadding OaepSHA1 { get; }
	public static RSAEncryptionPadding OaepSHA256 { get; }
	public static RSAEncryptionPadding OaepSHA384 { get; }
	public static RSAEncryptionPadding OaepSHA512 { get; }
	public RSAEncryptionPaddingMode Mode { get; }
	public HashAlgorithmName OaepHashAlgorithm { get; }

	// Methods

	// RVA: 0x2490EFC Offset: 0x2490EFC VA: 0x2490EFC
	public static RSAEncryptionPadding get_Pkcs1() { }

	// RVA: 0x2490F64 Offset: 0x2490F64 VA: 0x2490F64
	public static RSAEncryptionPadding get_OaepSHA1() { }

	// RVA: 0x2490FCC Offset: 0x2490FCC VA: 0x2490FCC
	public static RSAEncryptionPadding get_OaepSHA256() { }

	// RVA: 0x2491034 Offset: 0x2491034 VA: 0x2491034
	public static RSAEncryptionPadding get_OaepSHA384() { }

	// RVA: 0x249109C Offset: 0x249109C VA: 0x249109C
	public static RSAEncryptionPadding get_OaepSHA512() { }

	// RVA: 0x2491104 Offset: 0x2491104 VA: 0x2491104
	private void .ctor(RSAEncryptionPaddingMode mode, HashAlgorithmName oaepHashAlgorithm) { }

	// RVA: 0x2491140 Offset: 0x2491140 VA: 0x2491140
	public static RSAEncryptionPadding CreateOaep(HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x2491218 Offset: 0x2491218 VA: 0x2491218
	public RSAEncryptionPaddingMode get_Mode() { }

	// RVA: 0x2491220 Offset: 0x2491220 VA: 0x2491220
	public HashAlgorithmName get_OaepHashAlgorithm() { }

	// RVA: 0x2491228 Offset: 0x2491228 VA: 0x2491228 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x24912B4 Offset: 0x24912B4 VA: 0x24912B4
	private static int CombineHashCodes(int h1, int h2) { }

	// RVA: 0x24912C0 Offset: 0x24912C0 VA: 0x24912C0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2491334 Offset: 0x2491334 VA: 0x2491334 Slot: 4
	public bool Equals(RSAEncryptionPadding other) { }

	// RVA: 0x248E7D8 Offset: 0x248E7D8 VA: 0x248E7D8
	public static bool op_Equality(RSAEncryptionPadding left, RSAEncryptionPadding right) { }

	// RVA: 0x24913E8 Offset: 0x24913E8 VA: 0x24913E8
	public static bool op_Inequality(RSAEncryptionPadding left, RSAEncryptionPadding right) { }

	// RVA: 0x2491468 Offset: 0x2491468 VA: 0x2491468 Slot: 3
	public override string ToString() { }

	// RVA: 0x24914FC Offset: 0x24914FC VA: 0x24914FC
	private static void .cctor() { }

	// RVA: 0x24915C8 Offset: 0x24915C8 VA: 0x24915C8
	internal void .ctor() { }
}

// Namespace: System.Security.Cryptography
