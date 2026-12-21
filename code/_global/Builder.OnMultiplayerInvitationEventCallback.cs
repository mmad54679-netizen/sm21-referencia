// namespace: (global)
// kind: class
// source: dump.cs lines 565202-565219

internal sealed class Builder.OnMultiplayerInvitationEventCallback : MulticastDelegate // TypeDefIndex: 11315
{
	// Methods

	// RVA: 0x287D190 Offset: 0x287D190 VA: 0x287D190
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287D1A0 Offset: 0x287D1A0 VA: 0x287D1A0 Slot: 12
	public virtual void Invoke(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3) { }

	// RVA: 0x287D470 Offset: 0x287D470 VA: 0x287D470 Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3, AsyncCallback callback, object object) { }

	// RVA: 0x287D53C Offset: 0x287D53C VA: 0x287D53C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
