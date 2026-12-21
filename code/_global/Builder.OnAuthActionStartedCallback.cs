// namespace: (global)
// kind: class
// source: dump.cs lines 565166-565183

internal sealed class Builder.OnAuthActionStartedCallback : MulticastDelegate // TypeDefIndex: 11313
{
	// Methods

	// RVA: 0x287CAB8 Offset: 0x287CAB8 VA: 0x287CAB8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287CAC8 Offset: 0x287CAC8 VA: 0x287CAC8 Slot: 12
	public virtual void Invoke(Types.AuthOperation arg0, IntPtr arg1) { }

	// RVA: 0x287CD58 Offset: 0x287CD58 VA: 0x287CD58 Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.AuthOperation arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x287CE04 Offset: 0x287CE04 VA: 0x287CE04 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
