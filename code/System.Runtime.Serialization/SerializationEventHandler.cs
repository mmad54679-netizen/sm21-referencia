// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87020-87038

internal sealed class SerializationEventHandler : MulticastDelegate // TypeDefIndex: 1065
{
	// Methods

	// RVA: 0x1EBEB08 Offset: 0x1EBEB08 VA: 0x1EBEB08
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EBCC24 Offset: 0x1EBCC24 VA: 0x1EBCC24 Slot: 12
	public virtual void Invoke(StreamingContext context) { }

	// RVA: 0x1EBEB18 Offset: 0x1EBEB18 VA: 0x1EBEB18 Slot: 13
	public virtual IAsyncResult BeginInvoke(StreamingContext context, AsyncCallback callback, object object) { }

	// RVA: 0x1EBEBA4 Offset: 0x1EBEBA4 VA: 0x1EBEBA4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Runtime.Serialization
[ComVisibleAttribute] // RVA: 0xD917FC Offset: 0xD917FC VA: 0xD917FC
