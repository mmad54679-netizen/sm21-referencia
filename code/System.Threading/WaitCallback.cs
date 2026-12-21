// namespace: System.Threading
// kind: class
// source: dump.cs lines 77218-77236

public sealed class WaitCallback : MulticastDelegate // TypeDefIndex: 822
{
	// Methods

	// RVA: 0x19ABAC4 Offset: 0x19ABAC4 VA: 0x19ABAC4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x19BC680 Offset: 0x19BC680 VA: 0x19BC680 Slot: 12
	public virtual void Invoke(object state) { }

	// RVA: 0x19BCA14 Offset: 0x19BCA14 VA: 0x19BCA14 Slot: 13
	public virtual IAsyncResult BeginInvoke(object state, AsyncCallback callback, object object) { }

	// RVA: 0x19BCA38 Offset: 0x19BCA38 VA: 0x19BCA38 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD907F4 Offset: 0xD907F4 VA: 0xD907F4
