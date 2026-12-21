// namespace: (global)
// kind: class
// source: dump.cs lines 441149-441166

public sealed class CommandArgsCallBack : MulticastDelegate // TypeDefIndex: 8409
{
	// Methods

	// RVA: 0x11F1800 Offset: 0x11F1800 VA: 0x11F1800
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x11F1810 Offset: 0x11F1810 VA: 0x11F1810 Slot: 12
	public virtual void Invoke(string[] args) { }

	// RVA: 0x11F1BA4 Offset: 0x11F1BA4 VA: 0x11F1BA4 Slot: 13
	public virtual IAsyncResult BeginInvoke(string[] args, AsyncCallback callback, object object) { }

	// RVA: 0x11F1BC8 Offset: 0x11F1BC8 VA: 0x11F1BC8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
