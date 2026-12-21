// namespace: (global)
// kind: class
// source: dump.cs lines 565826-565843

internal sealed class LeaderboardManager.ShowUICallback : MulticastDelegate // TypeDefIndex: 11347
{
	// Methods

	// RVA: 0x2882884 Offset: 0x2882884 VA: 0x2882884
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2882894 Offset: 0x2882894 VA: 0x2882894 Slot: 12
	public virtual void Invoke(CommonErrorStatus.UIStatus arg0, IntPtr arg1) { }

	// RVA: 0x2882B24 Offset: 0x2882B24 VA: 0x2882B24 Slot: 13
	public virtual IAsyncResult BeginInvoke(CommonErrorStatus.UIStatus arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x2882BD0 Offset: 0x2882BD0 VA: 0x2882BD0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
