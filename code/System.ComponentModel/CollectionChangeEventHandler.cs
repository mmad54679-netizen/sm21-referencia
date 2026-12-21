// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213715-213732

public sealed class CollectionChangeEventHandler : MulticastDelegate // TypeDefIndex: 2642
{
	// Methods

	// RVA: 0x226BD50 Offset: 0x226BD50 VA: 0x226BD50
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x226BD60 Offset: 0x226BD60 VA: 0x226BD60 Slot: 12
	public virtual void Invoke(object sender, CollectionChangeEventArgs e) { }

	// RVA: 0x226C148 Offset: 0x226C148 VA: 0x226C148 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, CollectionChangeEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x226C178 Offset: 0x226C178 VA: 0x226C178 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.ComponentModel
