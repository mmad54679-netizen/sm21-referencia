// namespace: System.Threading
// kind: class
// source: dump.cs lines 76334-76351

public sealed class ContextCallback : MulticastDelegate // TypeDefIndex: 796
{
	// Methods

	// RVA: 0x213B074 Offset: 0x213B074 VA: 0x213B074
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x213D5B0 Offset: 0x213D5B0 VA: 0x213D5B0 Slot: 12
	public virtual void Invoke(object state) { }

	// RVA: 0x213D944 Offset: 0x213D944 VA: 0x213D944 Slot: 13
	public virtual IAsyncResult BeginInvoke(object state, AsyncCallback callback, object object) { }

	// RVA: 0x213D968 Offset: 0x213D968 VA: 0x213D968 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Threading
