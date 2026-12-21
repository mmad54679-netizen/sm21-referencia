// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 86793-86861

internal abstract class X509CertificateImpl : IDisposable // TypeDefIndex: 1059
{
	// Fields
	private byte[] cachedCertificateHash; // 0x10

	// Properties
	public abstract bool IsValid { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool get_IsValid();

	// RVA: 0x20737C8 Offset: 0x20737C8 VA: 0x20737C8
	protected void ThrowIfContextInvalid() { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract X509CertificateImpl Clone();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract string GetIssuerName(bool legacyV1Mode);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract string GetSubjectName(bool legacyV1Mode);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract byte[] GetRawCertData();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract DateTime GetValidFrom();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract DateTime GetValidUntil();

	// RVA: 0x2072F50 Offset: 0x2072F50 VA: 0x2072F50
	public byte[] GetCertHash() { }

	// RVA: -1 Offset: -1 Slot: 12
	protected abstract byte[] GetCertHash(bool lazy);

	// RVA: 0x20738AC Offset: 0x20738AC VA: 0x20738AC Slot: 2
	public override int GetHashCode() { }

	// RVA: -1 Offset: -1 Slot: 13
	public abstract bool Equals(X509CertificateImpl other, out bool result);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract byte[] GetSerialNumber();

	// RVA: -1 Offset: -1 Slot: 15
	public abstract string ToString(bool full);

	// RVA: 0x2073918 Offset: 0x2073918 VA: 0x2073918 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2073748 Offset: 0x2073748 VA: 0x2073748 Slot: 4
	public void Dispose() { }

	// RVA: 0x2073AA8 Offset: 0x2073AA8 VA: 0x2073AA8 Slot: 16
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x2073AB0 Offset: 0x2073AB0 VA: 0x2073AB0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2073B28 Offset: 0x2073B28 VA: 0x2073B28
	protected void .ctor() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
