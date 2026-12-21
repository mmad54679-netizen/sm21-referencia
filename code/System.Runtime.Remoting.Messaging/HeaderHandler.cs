// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93717-93734

public sealed class HeaderHandler : MulticastDelegate // TypeDefIndex: 1279
{
	// Methods

	// RVA: 0x1ED58E0 Offset: 0x1ED58E0 VA: 0x1ED58E0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ED58F0 Offset: 0x1ED58F0 VA: 0x1ED58F0 Slot: 12
	public virtual object Invoke(Header[] headers) { }

	// RVA: 0x1ED5C8C Offset: 0x1ED5C8C VA: 0x1ED5C8C Slot: 13
	public virtual IAsyncResult BeginInvoke(Header[] headers, AsyncCallback callback, object object) { }

	// RVA: 0x1ED5CB0 Offset: 0x1ED5CB0 VA: 0x1ED5CB0 Slot: 14
	public virtual object EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Runtime.Remoting.Messaging
