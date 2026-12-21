// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215642-215659

public sealed class RefreshEventHandler : MulticastDelegate // TypeDefIndex: 2710
{
	// Methods

	// RVA: 0x2391A78 Offset: 0x2391A78 VA: 0x2391A78
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2391A88 Offset: 0x2391A88 VA: 0x2391A88 Slot: 12
	public virtual void Invoke(RefreshEventArgs e) { }

	// RVA: 0x2391E1C Offset: 0x2391E1C VA: 0x2391E1C Slot: 13
	public virtual IAsyncResult BeginInvoke(RefreshEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x2391E40 Offset: 0x2391E40 VA: 0x2391E40 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.ComponentModel
