// namespace: (global)
// kind: class
// source: dump.cs lines 565862-565879

internal sealed class MessageListenerHelper.OnMessageReceivedCallback : MulticastDelegate // TypeDefIndex: 11349
{
	// Methods

	// RVA: 0x2883174 Offset: 0x2883174 VA: 0x2883174
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2883184 Offset: 0x2883184 VA: 0x2883184 Slot: 12
	public virtual void Invoke(long arg0, string arg1, IntPtr arg2, UIntPtr arg3, bool arg4, IntPtr arg5) { }

	// RVA: 0x2883478 Offset: 0x2883478 VA: 0x2883478 Slot: 13
	public virtual IAsyncResult BeginInvoke(long arg0, string arg1, IntPtr arg2, UIntPtr arg3, bool arg4, IntPtr arg5, AsyncCallback callback, object object) { }

	// RVA: 0x2883588 Offset: 0x2883588 VA: 0x2883588 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
