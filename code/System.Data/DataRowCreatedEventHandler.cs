// namespace: System.Data
// kind: class
// source: dump.cs lines 322564-322581

internal sealed class DataRowCreatedEventHandler : MulticastDelegate // TypeDefIndex: 5336
{
	// Methods

	// RVA: 0x1813378 Offset: 0x1813378 VA: 0x1813378
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1813388 Offset: 0x1813388 VA: 0x1813388 Slot: 12
	public virtual void Invoke(object sender, DataRow r) { }

	// RVA: 0x1813770 Offset: 0x1813770 VA: 0x1813770 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, DataRow r, AsyncCallback callback, object object) { }

	// RVA: 0x18137A0 Offset: 0x18137A0 VA: 0x18137A0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Data
