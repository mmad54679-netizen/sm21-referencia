// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217519-217546

internal abstract class X509ChainImpl : IDisposable // TypeDefIndex: 2783
{
	// Properties
	public abstract bool IsValid { get; }
	public abstract X509ChainPolicy ChainPolicy { set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool get_IsValid();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void set_ChainPolicy(X509ChainPolicy value);

	// RVA: 0x1FBBB70 Offset: 0x1FBBB70 VA: 0x1FBBB70 Slot: 4
	public void Dispose() { }

	// RVA: 0x1FBC080 Offset: 0x1FBC080 VA: 0x1FBC080 Slot: 7
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1FBC084 Offset: 0x1FBC084 VA: 0x1FBC084 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1FBC0F8 Offset: 0x1FBC0F8 VA: 0x1FBC0F8
	protected void .ctor() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
