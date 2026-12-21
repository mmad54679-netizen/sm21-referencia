// namespace: (global)
// kind: class
// source: dump.cs lines 567122-567139

internal sealed class SnapshotManager.OpenCallback : MulticastDelegate // TypeDefIndex: 11395
{
	// Methods

	// RVA: 0x2205D0C Offset: 0x2205D0C VA: 0x2205D0C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2205D1C Offset: 0x2205D1C VA: 0x2205D1C Slot: 12
	public virtual void Invoke(IntPtr arg0, IntPtr arg1) { }

	// RVA: 0x2205F98 Offset: 0x2205F98 VA: 0x2205F98 Slot: 13
	public virtual IAsyncResult BeginInvoke(IntPtr arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x2206038 Offset: 0x2206038 VA: 0x2206038 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
