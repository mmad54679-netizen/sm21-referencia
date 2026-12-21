// namespace: System.Threading
// kind: class
// source: dump.cs lines 78107-78124

public sealed class TimerCallback : MulticastDelegate // TypeDefIndex: 850
{
	// Methods

	// RVA: 0x19B3E20 Offset: 0x19B3E20 VA: 0x19B3E20
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x19BBB78 Offset: 0x19BBB78 VA: 0x19BBB78 Slot: 12
	public virtual void Invoke(object state) { }

	// RVA: 0x19BC5DC Offset: 0x19BC5DC VA: 0x19BC5DC Slot: 13
	public virtual IAsyncResult BeginInvoke(object state, AsyncCallback callback, object object) { }

	// RVA: 0x19BC600 Offset: 0x19BC600 VA: 0x19BC600 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Threading
