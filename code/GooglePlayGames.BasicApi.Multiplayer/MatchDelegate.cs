// namespace: GooglePlayGames.BasicApi.Multiplayer
// kind: class
// source: dump.cs lines 570372-570389

public sealed class MatchDelegate : MulticastDelegate // TypeDefIndex: 11515
{
	// Methods

	// RVA: 0x12D67D0 Offset: 0x12D67D0 VA: 0x12D67D0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x12D67E0 Offset: 0x12D67E0 VA: 0x12D67E0 Slot: 12
	public virtual void Invoke(TurnBasedMatch match, bool shouldAutoLaunch) { }

	// RVA: 0x12D6C08 Offset: 0x12D6C08 VA: 0x12D6C08 Slot: 13
	public virtual IAsyncResult BeginInvoke(TurnBasedMatch match, bool shouldAutoLaunch, AsyncCallback callback, object object) { }

	// RVA: 0x12D6CA8 Offset: 0x12D6CA8 VA: 0x12D6CA8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.BasicApi.Multiplayer
