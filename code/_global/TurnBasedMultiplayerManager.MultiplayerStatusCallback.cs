// namespace: (global)
// kind: class
// source: dump.cs lines 567701-567718

internal sealed class TurnBasedMultiplayerManager.MultiplayerStatusCallback : MulticastDelegate // TypeDefIndex: 11418
{
	// Methods

	// RVA: 0x220A8F8 Offset: 0x220A8F8 VA: 0x220A8F8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x220A908 Offset: 0x220A908 VA: 0x220A908 Slot: 12
	public virtual void Invoke(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1) { }

	// RVA: 0x220AB98 Offset: 0x220AB98 VA: 0x220AB98 Slot: 13
	public virtual IAsyncResult BeginInvoke(CommonErrorStatus.MultiplayerStatus arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x220AC44 Offset: 0x220AC44 VA: 0x220AC44 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
