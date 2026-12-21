// namespace: (global)
// kind: class
// source: dump.cs lines 566187-566204

internal sealed class NearbyConnectionsBuilder.OnLogCallback : MulticastDelegate // TypeDefIndex: 11361
{
	// Methods

	// RVA: 0x288660C Offset: 0x288660C VA: 0x288660C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x288661C Offset: 0x288661C VA: 0x288661C Slot: 12
	public virtual void Invoke(Types.LogLevel arg0, string arg1, IntPtr arg2) { }

	// RVA: 0x28868CC Offset: 0x28868CC VA: 0x28868CC Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.LogLevel arg0, string arg1, IntPtr arg2, AsyncCallback callback, object object) { }

	// RVA: 0x2886980 Offset: 0x2886980 VA: 0x2886980 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.Cwrapper
