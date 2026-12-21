// namespace: (global)
// kind: class
// source: dump.cs lines 565148-565165

internal sealed class Builder.OnLogCallback : MulticastDelegate // TypeDefIndex: 11312
{
	// Methods

	// RVA: 0x287CE10 Offset: 0x287CE10 VA: 0x287CE10
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287CE20 Offset: 0x287CE20 VA: 0x287CE20 Slot: 12
	public virtual void Invoke(Types.LogLevel arg0, string arg1, IntPtr arg2) { }

	// RVA: 0x287D0D0 Offset: 0x287D0D0 VA: 0x287D0D0 Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.LogLevel arg0, string arg1, IntPtr arg2, AsyncCallback callback, object object) { }

	// RVA: 0x287D184 Offset: 0x287D184 VA: 0x287D184 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
