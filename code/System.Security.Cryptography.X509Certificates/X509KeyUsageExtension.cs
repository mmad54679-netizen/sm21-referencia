// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217713-217755

public sealed class X509KeyUsageExtension : X509Extension // TypeDefIndex: 2792
{
	// Fields
	internal const string oid = "2.5.29.15";
	internal const string friendlyName = "Key Usage";
	internal const X509KeyUsageFlags all = 33023;
	private X509KeyUsageFlags _keyUsages; // 0x24
	private AsnDecodeStatus _status; // 0x28

	// Properties
	public X509KeyUsageFlags KeyUsages { get; }

	// Methods

	// RVA: 0x1FBCFE4 Offset: 0x1FBCFE4 VA: 0x1FBCFE4
	public void .ctor() { }

	// RVA: 0x1FBD068 Offset: 0x1FBD068 VA: 0x1FBD068
	public void .ctor(AsnEncodedData encodedKeyUsage, bool critical) { }

	// RVA: 0x1FBD2F4 Offset: 0x1FBD2F4 VA: 0x1FBD2F4
	public void .ctor(X509KeyUsageFlags keyUsages, bool critical) { }

	// RVA: 0x1FBD534 Offset: 0x1FBD534 VA: 0x1FBD534
	public X509KeyUsageFlags get_KeyUsages() { }

	// RVA: 0x1FBD5C4 Offset: 0x1FBD5C4 VA: 0x1FBD5C4 Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x1FBD3B4 Offset: 0x1FBD3B4 VA: 0x1FBD3B4
	internal X509KeyUsageFlags GetValidFlags(X509KeyUsageFlags flags) { }

	// RVA: 0x1FBD120 Offset: 0x1FBD120 VA: 0x1FBD120
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x1FBD3C4 Offset: 0x1FBD3C4 VA: 0x1FBD3C4
	internal byte[] Encode() { }

	// RVA: 0x1FBD760 Offset: 0x1FBD760 VA: 0x1FBD760 Slot: 5
	internal override string ToString(bool multiLine) { }
}

// Namespace: System.Security.Cryptography.X509Certificates
