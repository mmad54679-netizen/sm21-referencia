// namespace: (global)
// kind: class
// source: dump.cs lines 565580-565597

internal sealed class GameServices.FlushCallback : MulticastDelegate // TypeDefIndex: 11337
{
	// Methods

	// RVA: 0x287FD94 Offset: 0x287FD94 VA: 0x287FD94
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287FDA4 Offset: 0x287FDA4 VA: 0x287FDA4 Slot: 12
	public virtual void Invoke(CommonErrorStatus.FlushStatus arg0, IntPtr arg1) { }

	// RVA: 0x2880034 Offset: 0x2880034 VA: 0x2880034 Slot: 13
	public virtual IAsyncResult BeginInvoke(CommonErrorStatus.FlushStatus arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x28800E0 Offset: 0x28800E0 VA: 0x28800E0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
