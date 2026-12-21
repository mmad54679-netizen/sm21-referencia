// namespace: (global)
// kind: class
// source: dump.cs lines 564535-564552

internal sealed class TurnBasedManager.TurnBasedMatchCallback : MulticastDelegate // TypeDefIndex: 11291
{
	// Methods

	// RVA: 0x1CE2330 Offset: 0x1CE2330 VA: 0x1CE2330
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1CE2340 Offset: 0x1CE2340 VA: 0x1CE2340 Slot: 12
	public virtual void Invoke(TurnBasedManager.TurnBasedMatchResponse response) { }

	// RVA: 0x1CE26D4 Offset: 0x1CE26D4 VA: 0x1CE26D4 Slot: 13
	public virtual IAsyncResult BeginInvoke(TurnBasedManager.TurnBasedMatchResponse response, AsyncCallback callback, object object) { }

	// RVA: 0x1CE26F8 Offset: 0x1CE26F8 VA: 0x1CE26F8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
