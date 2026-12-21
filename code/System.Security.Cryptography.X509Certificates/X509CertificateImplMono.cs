// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 86862-86912

internal sealed class X509CertificateImplMono : X509CertificateImpl // TypeDefIndex: 1060
{
	// Fields
	private X509Certificate x509; // 0x18

	// Properties
	public override bool IsValid { get; }

	// Methods

	// RVA: 0x2073B30 Offset: 0x2073B30 VA: 0x2073B30
	public void .ctor(X509Certificate x509) { }

	// RVA: 0x2073B5C Offset: 0x2073B5C VA: 0x2073B5C Slot: 5
	public override bool get_IsValid() { }

	// RVA: 0x2073B6C Offset: 0x2073B6C VA: 0x2073B6C Slot: 6
	public override X509CertificateImpl Clone() { }

	// RVA: 0x2073BDC Offset: 0x2073BDC VA: 0x2073BDC Slot: 7
	public override string GetIssuerName(bool legacyV1Mode) { }

	// RVA: 0x2073C9C Offset: 0x2073C9C VA: 0x2073C9C Slot: 8
	public override string GetSubjectName(bool legacyV1Mode) { }

	// RVA: 0x2073D5C Offset: 0x2073D5C VA: 0x2073D5C Slot: 9
	public override byte[] GetRawCertData() { }

	// RVA: 0x2073D90 Offset: 0x2073D90 VA: 0x2073D90 Slot: 12
	protected override byte[] GetCertHash(bool lazy) { }

	// RVA: 0x2073DE8 Offset: 0x2073DE8 VA: 0x2073DE8 Slot: 10
	public override DateTime GetValidFrom() { }

	// RVA: 0x2073E1C Offset: 0x2073E1C VA: 0x2073E1C Slot: 11
	public override DateTime GetValidUntil() { }

	// RVA: 0x2073E50 Offset: 0x2073E50 VA: 0x2073E50 Slot: 13
	public override bool Equals(X509CertificateImpl other, out bool result) { }

	// RVA: 0x2073E5C Offset: 0x2073E5C VA: 0x2073E5C Slot: 14
	public override byte[] GetSerialNumber() { }

	// RVA: 0x2073E90 Offset: 0x2073E90 VA: 0x2073E90 Slot: 15
	public override string ToString(bool full) { }

	// RVA: 0x2074084 Offset: 0x2074084 VA: 0x2074084 Slot: 16
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.Security.Cryptography.X509Certificates
