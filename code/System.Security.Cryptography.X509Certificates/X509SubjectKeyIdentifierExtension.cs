// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217756-217814

public sealed class X509SubjectKeyIdentifierExtension : X509Extension // TypeDefIndex: 2793
{
	// Fields
	internal const string oid = "2.5.29.14";
	internal const string friendlyName = "Subject Key Identifier";
	private byte[] _subjectKeyIdentifier; // 0x28
	private string _ski; // 0x30
	private AsnDecodeStatus _status; // 0x38

	// Properties
	public string SubjectKeyIdentifier { get; }

	// Methods

	// RVA: 0x1FBDBF8 Offset: 0x1FBDBF8 VA: 0x1FBDBF8
	public void .ctor() { }

	// RVA: 0x1FBDC7C Offset: 0x1FBDC7C VA: 0x1FBDC7C
	public void .ctor(AsnEncodedData encodedSubjectKeyIdentifier, bool critical) { }

	// RVA: 0x1FBDEA8 Offset: 0x1FBDEA8 VA: 0x1FBDEA8
	public void .ctor(byte[] subjectKeyIdentifier, bool critical) { }

	// RVA: 0x1FBE084 Offset: 0x1FBE084 VA: 0x1FBE084
	public void .ctor(string subjectKeyIdentifier, bool critical) { }

	// RVA: 0x1FBE2C0 Offset: 0x1FBE2C0 VA: 0x1FBE2C0
	public void .ctor(PublicKey key, bool critical) { }

	// RVA: 0x1FBE2CC Offset: 0x1FBE2CC VA: 0x1FBE2CC
	public void .ctor(PublicKey key, X509SubjectKeyIdentifierHashAlgorithm algorithm, bool critical) { }

	// RVA: 0x1FBE628 Offset: 0x1FBE628 VA: 0x1FBE628
	public string get_SubjectKeyIdentifier() { }

	// RVA: 0x1FBE6D0 Offset: 0x1FBE6D0 VA: 0x1FBE6D0 Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x1FBE86C Offset: 0x1FBE86C VA: 0x1FBE86C
	internal static byte FromHexChar(char c) { }

	// RVA: 0x1FBE8B4 Offset: 0x1FBE8B4 VA: 0x1FBE8B4
	internal static byte FromHexChars(char c1, char c2) { }

	// RVA: 0x1FBE1B8 Offset: 0x1FBE1B8 VA: 0x1FBE1B8
	internal static byte[] FromHex(string hex) { }

	// RVA: 0x1FBDD34 Offset: 0x1FBDD34 VA: 0x1FBDD34
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x1FBE008 Offset: 0x1FBE008 VA: 0x1FBE008
	internal byte[] Encode() { }

	// RVA: 0x1FBE950 Offset: 0x1FBE950 VA: 0x1FBE950 Slot: 5
	internal override string ToString(bool multiLine) { }
}

// Namespace: System.IO
[Serializable]
