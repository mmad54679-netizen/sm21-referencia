// namespace: (global)
// kind: class
// source: dump.cs lines 566082-566099

internal sealed class NearbyConnectionTypes.ConnectionResponseCallback : MulticastDelegate // TypeDefIndex: 11357
{
	// Methods

	// RVA: 0x2884F44 Offset: 0x2884F44 VA: 0x2884F44
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2884F54 Offset: 0x2884F54 VA: 0x2884F54 Slot: 12
	public virtual void Invoke(long arg0, IntPtr arg1, IntPtr arg2) { }

	// RVA: 0x28851E8 Offset: 0x28851E8 VA: 0x28851E8 Slot: 13
	public virtual IAsyncResult BeginInvoke(long arg0, IntPtr arg1, IntPtr arg2, AsyncCallback callback, object object) { }

	// RVA: 0x28852A8 Offset: 0x28852A8 VA: 0x28852A8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
