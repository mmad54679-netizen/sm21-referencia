// namespace: System
// kind: class
// source: dump.cs lines 57158-57176

public sealed class ResolveEventHandler : MulticastDelegate // TypeDefIndex: 387
{
	// Methods

	// RVA: 0x23E6100 Offset: 0x23E6100 VA: 0x23E6100
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x23E6110 Offset: 0x23E6110 VA: 0x23E6110 Slot: 12
	public virtual Assembly Invoke(object sender, ResolveEventArgs args) { }

	// RVA: 0x23E6500 Offset: 0x23E6500 VA: 0x23E6500 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, ResolveEventArgs args, AsyncCallback callback, object object) { }

	// RVA: 0x23E6530 Offset: 0x23E6530 VA: 0x23E6530 Slot: 14
	public virtual Assembly EndInvoke(IAsyncResult result) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E88C Offset: 0xD8E88C VA: 0xD8E88C
