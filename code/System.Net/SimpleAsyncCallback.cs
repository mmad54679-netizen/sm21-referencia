// namespace: System.Net
// kind: class
// source: dump.cs lines 222722-222739

internal sealed class SimpleAsyncCallback : MulticastDelegate // TypeDefIndex: 2928
{
	// Methods

	// RVA: 0x1DE9E2C Offset: 0x1DE9E2C VA: 0x1DE9E2C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DE9E3C Offset: 0x1DE9E3C VA: 0x1DE9E3C Slot: 12
	public virtual void Invoke(SimpleAsyncResult result) { }

	// RVA: 0x1DEA1D0 Offset: 0x1DEA1D0 VA: 0x1DEA1D0 Slot: 13
	public virtual IAsyncResult BeginInvoke(SimpleAsyncResult result, AsyncCallback callback, object object) { }

	// RVA: 0x1DEA1F4 Offset: 0x1DEA1F4 VA: 0x1DEA1F4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Net
