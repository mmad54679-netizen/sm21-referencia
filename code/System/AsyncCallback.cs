// namespace: System
// kind: class
// source: dump.cs lines 44225-44244

public sealed class AsyncCallback : MulticastDelegate // TypeDefIndex: 173
{
	// Methods

	// RVA: 0x1FF86E8 Offset: 0x1FF86E8 VA: 0x1FF86E8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1FF86F8 Offset: 0x1FF86F8 VA: 0x1FF86F8 Slot: 12
	public virtual void Invoke(IAsyncResult ar) { }

	// RVA: 0x1FF8A8C Offset: 0x1FF8A8C VA: 0x1FF8A8C Slot: 13
	public virtual IAsyncResult BeginInvoke(IAsyncResult ar, AsyncCallback callback, object object) { }

	// RVA: 0x1FF8AB0 Offset: 0x1FF8AB0 VA: 0x1FF8AB0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System
[AttributeUsageAttribute] // RVA: 0xD8D854 Offset: 0xD8D854 VA: 0xD8D854
[Serializable]
