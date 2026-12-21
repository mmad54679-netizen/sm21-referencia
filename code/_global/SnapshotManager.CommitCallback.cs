// namespace: (global)
// kind: class
// source: dump.cs lines 567140-567157

internal sealed class SnapshotManager.CommitCallback : MulticastDelegate // TypeDefIndex: 11396
{
	// Methods

	// RVA: 0x220569C Offset: 0x220569C VA: 0x220569C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x22056AC Offset: 0x22056AC VA: 0x22056AC Slot: 12
	public virtual void Invoke(IntPtr arg0, IntPtr arg1) { }

	// RVA: 0x2205928 Offset: 0x2205928 VA: 0x2205928 Slot: 13
	public virtual IAsyncResult BeginInvoke(IntPtr arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x22059C8 Offset: 0x22059C8 VA: 0x22059C8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
