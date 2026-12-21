// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217392-217431

internal class X509CertificateImplCollection : IDisposable // TypeDefIndex: 2779
{
	// Fields
	private List<X509CertificateImpl> list; // 0x10

	// Properties
	public int Count { get; }
	public X509CertificateImpl Item { get; }

	// Methods

	// RVA: 0x1FBB300 Offset: 0x1FBB300 VA: 0x1FBB300
	public void .ctor() { }

	// RVA: 0x1FBB374 Offset: 0x1FBB374 VA: 0x1FBB374
	private void .ctor(X509CertificateImplCollection other) { }

	// RVA: 0x1FBB4DC Offset: 0x1FBB4DC VA: 0x1FBB4DC
	public int get_Count() { }

	// RVA: 0x1FBB52C Offset: 0x1FBB52C VA: 0x1FBB52C
	public X509CertificateImpl get_Item(int index) { }

	// RVA: 0x1FBB5A4 Offset: 0x1FBB5A4 VA: 0x1FBB5A4
	public void Add(X509CertificateImpl impl, bool takeOwnership) { }

	// RVA: 0x1FBB62C Offset: 0x1FBB62C VA: 0x1FBB62C
	public X509CertificateImplCollection Clone() { }

	// RVA: 0x1FBB68C Offset: 0x1FBB68C VA: 0x1FBB68C Slot: 4
	public void Dispose() { }

	// RVA: 0x1FBB708 Offset: 0x1FBB708 VA: 0x1FBB708 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1FBB8BC Offset: 0x1FBB8BC VA: 0x1FBB8BC Slot: 1
	protected override void Finalize() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
