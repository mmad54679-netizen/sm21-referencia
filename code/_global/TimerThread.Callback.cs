// namespace: (global)
// kind: class
// source: dump.cs lines 219762-219779

internal sealed class TimerThread.Callback : MulticastDelegate // TypeDefIndex: 2859
{
	// Methods

	// RVA: 0x1A8F860 Offset: 0x1A8F860 VA: 0x1A8F860
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1A8F870 Offset: 0x1A8F870 VA: 0x1A8F870 Slot: 12
	public virtual void Invoke(TimerThread.Timer timer, int timeNoticed, object context) { }

	// RVA: 0x1A8FCA4 Offset: 0x1A8FCA4 VA: 0x1A8FCA4 Slot: 13
	public virtual IAsyncResult BeginInvoke(TimerThread.Timer timer, int timeNoticed, object context, AsyncCallback callback, object object) { }

	// RVA: 0x1A8FD44 Offset: 0x1A8FD44 VA: 0x1A8FD44 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
