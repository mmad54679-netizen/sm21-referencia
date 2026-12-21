// namespace: (global)
// kind: class
// source: dump.cs lines 76821-76839

private sealed class OSSpecificSynchronizationContext.InvocationEntryDelegate : MulticastDelegate // TypeDefIndex: 811
{
	// Methods

	// RVA: 0x2141390 Offset: 0x2141390 VA: 0x2141390
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21418D4 Offset: 0x21418D4 VA: 0x21418D4 Slot: 12
	public virtual void Invoke(IntPtr arg) { }

	// RVA: 0x2141B30 Offset: 0x2141B30 VA: 0x2141B30 Slot: 13
	public virtual IAsyncResult BeginInvoke(IntPtr arg, AsyncCallback callback, object object) { }

	// RVA: 0x2141BBC Offset: 0x2141BBC VA: 0x2141BBC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
[AttributeUsageAttribute] // RVA: 0xD906F4 Offset: 0xD906F4 VA: 0xD906F4
