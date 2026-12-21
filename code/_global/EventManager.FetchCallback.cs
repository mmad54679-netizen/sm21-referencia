// namespace: (global)
// kind: class
// source: dump.cs lines 565541-565558

internal sealed class EventManager.FetchCallback : MulticastDelegate // TypeDefIndex: 11335
{
	// Methods

	// RVA: 0x287F7B4 Offset: 0x287F7B4 VA: 0x287F7B4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287F7C4 Offset: 0x287F7C4 VA: 0x287F7C4 Slot: 12
	public virtual void Invoke(IntPtr arg0, IntPtr arg1) { }

	// RVA: 0x287FA40 Offset: 0x287FA40 VA: 0x287FA40 Slot: 13
	public virtual IAsyncResult BeginInvoke(IntPtr arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x287FAE0 Offset: 0x287FAE0 VA: 0x287FAE0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
