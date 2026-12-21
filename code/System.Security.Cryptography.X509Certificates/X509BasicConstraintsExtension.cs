// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217051-217100

public sealed class X509BasicConstraintsExtension : X509Extension // TypeDefIndex: 2772
{
	// Fields
	internal const string oid = "2.5.29.19";
	internal const string friendlyName = "Basic Constraints";
	private bool _certificateAuthority; // 0x21
	private bool _hasPathLengthConstraint; // 0x22
	private int _pathLengthConstraint; // 0x24
	private AsnDecodeStatus _status; // 0x28

	// Properties
	public bool CertificateAuthority { get; }
	public bool HasPathLengthConstraint { get; }
	public int PathLengthConstraint { get; }

	// Methods

	// RVA: 0x1AA56A4 Offset: 0x1AA56A4 VA: 0x1AA56A4
	public void .ctor() { }

	// RVA: 0x1AA3134 Offset: 0x1AA3134 VA: 0x1AA3134
	public void .ctor(AsnEncodedData encodedBasicConstraints, bool critical) { }

	// RVA: 0x1AA5918 Offset: 0x1AA5918 VA: 0x1AA5918
	public void .ctor(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical) { }

	// RVA: 0x1AA5B9C Offset: 0x1AA5B9C VA: 0x1AA5B9C
	public bool get_CertificateAuthority() { }

	// RVA: 0x1AA5C2C Offset: 0x1AA5C2C VA: 0x1AA5C2C
	public bool get_HasPathLengthConstraint() { }

	// RVA: 0x1AA5CBC Offset: 0x1AA5CBC VA: 0x1AA5CBC
	public int get_PathLengthConstraint() { }

	// RVA: 0x1AA5D4C Offset: 0x1AA5D4C VA: 0x1AA5D4C Slot: 4
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	// RVA: 0x1AA5734 Offset: 0x1AA5734 VA: 0x1AA5734
	internal AsnDecodeStatus Decode(byte[] extension) { }

	// RVA: 0x1AA5A30 Offset: 0x1AA5A30 VA: 0x1AA5A30
	internal byte[] Encode() { }

	// RVA: 0x1AA5EEC Offset: 0x1AA5EEC VA: 0x1AA5EEC Slot: 5
	internal override string ToString(bool multiLine) { }
}

// Namespace: System.Security.Cryptography.X509Certificates
[Serializable]
