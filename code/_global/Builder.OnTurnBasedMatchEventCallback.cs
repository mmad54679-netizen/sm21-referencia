// namespace: (global)
// kind: class
// source: dump.cs lines 565220-565237

internal sealed class Builder.OnTurnBasedMatchEventCallback : MulticastDelegate // TypeDefIndex: 11316
{
	// Methods

	// RVA: 0x287D880 Offset: 0x287D880 VA: 0x287D880
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x287D890 Offset: 0x287D890 VA: 0x287D890 Slot: 12
	public virtual void Invoke(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3) { }

	// RVA: 0x287DB60 Offset: 0x287DB60 VA: 0x287DB60 Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.MultiplayerEvent arg0, string arg1, IntPtr arg2, IntPtr arg3, AsyncCallback callback, object object) { }

	// RVA: 0x287DC2C Offset: 0x287DC2C VA: 0x287DC2C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
