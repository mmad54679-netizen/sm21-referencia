// namespace: System
// kind: class
// source: dump.cs lines 211384-211401

internal sealed class IOAsyncCallback : MulticastDelegate // TypeDefIndex: 2582
{
	// Methods

	// RVA: 0x23A444C Offset: 0x23A444C VA: 0x23A444C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x23A445C Offset: 0x23A445C VA: 0x23A445C Slot: 12
	public virtual void Invoke(IOAsyncResult ioares) { }

	// RVA: 0x23A47F0 Offset: 0x23A47F0 VA: 0x23A47F0 Slot: 13
	public virtual IAsyncResult BeginInvoke(IOAsyncResult ioares, AsyncCallback callback, object object) { }

	// RVA: 0x23A4814 Offset: 0x23A4814 VA: 0x23A4814 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System
