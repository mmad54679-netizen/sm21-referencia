// namespace: (global)
// kind: class
// source: dump.cs lines 305782-305799

public sealed class AnalyticsSessionInfo.SessionStateChanged : MulticastDelegate // TypeDefIndex: 4906
{
	// Methods

	// RVA: 0x2BC7134 Offset: 0x2BC7134 VA: 0x2BC7134
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BC6A24 Offset: 0x2BC6A24 VA: 0x2BC6A24 Slot: 12
	public virtual void Invoke(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

	// RVA: 0x2BC7144 Offset: 0x2BC7144 VA: 0x2BC7144 Slot: 13
	public virtual IAsyncResult BeginInvoke(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged, AsyncCallback callback, object object) { }

	// RVA: 0x2BC722C Offset: 0x2BC722C VA: 0x2BC722C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
