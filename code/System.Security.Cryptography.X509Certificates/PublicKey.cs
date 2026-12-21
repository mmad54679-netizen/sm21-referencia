// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217000-217046

public sealed class PublicKey // TypeDefIndex: 2770
{
	// Fields
	private AsymmetricAlgorithm _key; // 0x10
	private AsnEncodedData _keyValue; // 0x18
	private AsnEncodedData _params; // 0x20
	private Oid _oid; // 0x28
	private static byte[] Empty; // 0x0

	// Properties
	public AsnEncodedData EncodedKeyValue { get; }
	public AsnEncodedData EncodedParameters { get; }
	public AsymmetricAlgorithm Key { get; }
	public Oid Oid { get; }

	// Methods

	// RVA: 0x1AA47C4 Offset: 0x1AA47C4 VA: 0x1AA47C4
	internal void .ctor(X509Certificate certificate) { }

	// RVA: 0x1AA4BB4 Offset: 0x1AA4BB4 VA: 0x1AA4BB4
	public AsnEncodedData get_EncodedKeyValue() { }

	// RVA: 0x1AA4BBC Offset: 0x1AA4BBC VA: 0x1AA4BBC
	public AsnEncodedData get_EncodedParameters() { }

	// RVA: 0x1AA4BC4 Offset: 0x1AA4BC4 VA: 0x1AA4BC4
	public AsymmetricAlgorithm get_Key() { }

	// RVA: 0x1AA558C Offset: 0x1AA558C VA: 0x1AA558C
	public Oid get_Oid() { }

	// RVA: 0x1AA5594 Offset: 0x1AA5594 VA: 0x1AA5594
	private static byte[] GetUnsignedBigInteger(byte[] integer) { }

	// RVA: 0x1AA5114 Offset: 0x1AA5114 VA: 0x1AA5114
	internal static DSA DecodeDSA(byte[] rawPublicKey, byte[] rawParameters) { }

	// RVA: 0x1AA4D7C Offset: 0x1AA4D7C VA: 0x1AA4D7C
	internal static RSA DecodeRSA(byte[] rawPublicKey) { }

	// RVA: 0x1AA5640 Offset: 0x1AA5640 VA: 0x1AA5640
	private static void .cctor() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
[MonoTODOAttribute] // RVA: 0xDA389C Offset: 0xDA389C VA: 0xDA389C
