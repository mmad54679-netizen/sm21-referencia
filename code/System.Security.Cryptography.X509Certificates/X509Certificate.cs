// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 86690-86792

public class X509Certificate : IDeserializationCallback, ISerializable, IDisposable // TypeDefIndex: 1058
{
	// Fields
	private X509CertificateImpl impl; // 0x10
	private bool hideDates; // 0x18
	private string issuer_name; // 0x20
	private string subject_name; // 0x28

	// Properties
	internal X509CertificateImpl Impl { get; }
	internal bool IsValid { get; }
	public string Issuer { get; }
	public string Subject { get; }

	// Methods

	// RVA: 0x20729C4 Offset: 0x20729C4 VA: 0x20729C4
	internal void .ctor(byte[] data, bool dates) { }

	// RVA: 0x2072A28 Offset: 0x2072A28 VA: 0x2072A28
	public void .ctor(byte[] data) { }

	// RVA: 0x2072A30 Offset: 0x2072A30 VA: 0x2072A30
	internal void .ctor(X509CertificateImpl impl) { }

	// RVA: 0x2072BA8 Offset: 0x2072BA8 VA: 0x2072BA8
	public void .ctor(X509Certificate cert) { }

	// RVA: 0x2072D30 Offset: 0x2072D30 VA: 0x2072D30
	internal void ImportHandle(X509CertificateImpl impl) { }

	// RVA: 0x2072D68 Offset: 0x2072D68 VA: 0x2072D68
	internal X509CertificateImpl get_Impl() { }

	// RVA: 0x2072DFC Offset: 0x2072DFC VA: 0x2072DFC
	internal bool get_IsValid() { }

	// RVA: 0x2072E28 Offset: 0x2072E28 VA: 0x2072E28 Slot: 7
	public virtual bool Equals(X509Certificate other) { }

	// RVA: 0x2072F20 Offset: 0x2072F20 VA: 0x2072F20 Slot: 8
	public virtual byte[] GetCertHash() { }

	// RVA: 0x2072F90 Offset: 0x2072F90 VA: 0x2072F90 Slot: 9
	public virtual string GetCertHashString() { }

	// RVA: 0x20730B4 Offset: 0x20730B4 VA: 0x20730B4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x207310C Offset: 0x207310C VA: 0x207310C Slot: 10
	public virtual byte[] GetRawCertData() { }

	// RVA: 0x2073144 Offset: 0x2073144 VA: 0x2073144 Slot: 11
	public virtual byte[] GetSerialNumber() { }

	// RVA: 0x2073180 Offset: 0x2073180 VA: 0x2073180 Slot: 12
	public virtual string GetSerialNumberString() { }

	// RVA: 0x20731E8 Offset: 0x20731E8 VA: 0x20731E8 Slot: 3
	public override string ToString() { }

	// RVA: 0x20731F0 Offset: 0x20731F0 VA: 0x20731F0 Slot: 13
	public virtual string ToString(bool fVerbose) { }

	// RVA: 0x2073258 Offset: 0x2073258 VA: 0x2073258
	public void .ctor() { }

	// RVA: 0x2073260 Offset: 0x2073260 VA: 0x2073260
	public void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2073360 Offset: 0x2073360 VA: 0x2073360
	public string get_Issuer() { }

	// RVA: 0x20733AC Offset: 0x20733AC VA: 0x20733AC
	public string get_Subject() { }

	[ComVisibleAttribute] // RVA: 0xD9A96C Offset: 0xD9A96C VA: 0xD9A96C
	// RVA: 0x20733F8 Offset: 0x20733F8 VA: 0x20733F8 Slot: 0
	public override bool Equals(object obj) { }

	[ComVisibleAttribute] // RVA: 0xD9A980 Offset: 0xD9A980 VA: 0xD9A980
	[MonoTODOAttribute] // RVA: 0xD9A980 Offset: 0xD9A980 VA: 0xD9A980
	// RVA: 0x20734A0 Offset: 0x20734A0 VA: 0x20734A0 Slot: 14
	public virtual void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags) { }

	// RVA: 0x207361C Offset: 0x207361C VA: 0x207361C Slot: 4
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x2073620 Offset: 0x2073620 VA: 0x2073620 Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x20736E8 Offset: 0x20736E8 VA: 0x20736E8 Slot: 6
	public void Dispose() { }

	// RVA: 0x20736FC Offset: 0x20736FC VA: 0x20736FC Slot: 15
	protected virtual void Dispose(bool disposing) { }

	[ComVisibleAttribute] // RVA: 0xD9A9D0 Offset: 0xD9A9D0 VA: 0xD9A9D0
	// RVA: 0x2073714 Offset: 0x2073714 VA: 0x2073714 Slot: 16
	public virtual void Reset() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
