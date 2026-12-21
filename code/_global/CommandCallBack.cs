// namespace: (global)
// kind: class
// source: dump.cs lines 441228-441245

public sealed class CommandCallBack : MulticastDelegate // TypeDefIndex: 8413
{
	// Methods

	// RVA: 0x11F1BD4 Offset: 0x11F1BD4 VA: 0x11F1BD4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x11F1BE4 Offset: 0x11F1BE4 VA: 0x11F1BE4 Slot: 12
	public virtual void Invoke() { }

	// RVA: 0x11F1DF0 Offset: 0x11F1DF0 VA: 0x11F1DF0 Slot: 13
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	// RVA: 0x11F1E1C Offset: 0x11F1E1C VA: 0x11F1E1C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
