// namespace: (global)
// kind: class
// source: dump.cs lines 561521-561538

internal sealed class Callbacks.ShowUICallbackInternal : MulticastDelegate // TypeDefIndex: 11202
{
	// Methods

	// RVA: 0x1DD39B0 Offset: 0x1DD39B0 VA: 0x1DD39B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DD39C0 Offset: 0x1DD39C0 VA: 0x1DD39C0 Slot: 12
	public virtual void Invoke(CommonErrorStatus.UIStatus status, IntPtr data) { }

	// RVA: 0x1DD3C50 Offset: 0x1DD3C50 VA: 0x1DD3C50 Slot: 13
	public virtual IAsyncResult BeginInvoke(CommonErrorStatus.UIStatus status, IntPtr data, AsyncCallback callback, object object) { }

	// RVA: 0x1DD3CFC Offset: 0x1DD3CFC VA: 0x1DD3CFC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
