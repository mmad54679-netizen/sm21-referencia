// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217432-217466

public class X509Chain : IDisposable // TypeDefIndex: 2780
{
	// Fields
	private X509ChainImpl impl; // 0x10

	// Properties
	internal X509ChainImpl Impl { get; }
	public X509ChainPolicy ChainPolicy { set; }

	// Methods

	// RVA: 0x1FBB930 Offset: 0x1FBB930 VA: 0x1FBB930
	internal X509ChainImpl get_Impl() { }

	// RVA: 0x1FBB9C4 Offset: 0x1FBB9C4 VA: 0x1FBB9C4
	public void .ctor() { }

	// RVA: 0x1FBB9F4 Offset: 0x1FBB9F4 VA: 0x1FBB9F4
	public void .ctor(bool useMachineContext) { }

	// RVA: 0x1FBBA88 Offset: 0x1FBBA88 VA: 0x1FBBA88
	public void set_ChainPolicy(X509ChainPolicy value) { }

	// RVA: 0x1FBBAC8 Offset: 0x1FBBAC8 VA: 0x1FBBAC8 Slot: 4
	public void Dispose() { }

	// RVA: 0x1FBBB44 Offset: 0x1FBBB44 VA: 0x1FBBB44 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1FBBBEC Offset: 0x1FBBBEC VA: 0x1FBBBEC Slot: 1
	protected override void Finalize() { }
}

// Namespace: System.Security.Cryptography.X509Certificates
[DefaultMemberAttribute] // RVA: 0xDA397C Offset: 0xDA397C VA: 0xDA397C
