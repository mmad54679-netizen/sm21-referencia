// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217609-217630

public sealed class X509EnhancedKeyUsageExtension : X509Extension // TypeDefIndex: 2787
{
	// Fields
	private OidCollection _enhKeyUsage; // 0x28
	private AsnDecodeStatus _status; // 0x30

	// Methods

	// RVA: 0x1FBC370 Offset: 0x1FBC370 VA: 0x1FBC370
	public void .ctor(AsnEncodedData encodedEnhancedKeyUsages, bool critical) { }

	// RVA: 0x1FBC674 Offset: 0x1FBC674 VA: 0x1FBC674 Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x1FBC430 Offset: 0x1FBC430 VA: 0x1FBC430
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x1FBC810 Offset: 0x1FBC810 VA: 0x1FBC810 Slot: 5
	internal override string ToString(bool multiLine) { }
}

// Namespace: System.Security.Cryptography.X509Certificates
