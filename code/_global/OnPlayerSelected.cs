// namespace: (global)
// kind: class
// source: dump.cs lines 537643-537660

public sealed class OnPlayerSelected : MulticastDelegate // TypeDefIndex: 10578
{
	// Methods

	// RVA: 0x129FE44 Offset: 0x129FE44 VA: 0x129FE44
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x129FE54 Offset: 0x129FE54 VA: 0x129FE54 Slot: 12
	public virtual void Invoke(int playerID) { }

	// RVA: 0x12A00B4 Offset: 0x12A00B4 VA: 0x12A00B4 Slot: 13
	public virtual IAsyncResult BeginInvoke(int playerID, AsyncCallback callback, object object) { }

	// RVA: 0x12A0140 Offset: 0x12A0140 VA: 0x12A0140 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
