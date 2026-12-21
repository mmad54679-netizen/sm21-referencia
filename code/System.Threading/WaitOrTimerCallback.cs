// namespace: System.Threading
// kind: class
// source: dump.cs lines 77237-77254

public sealed class WaitOrTimerCallback : MulticastDelegate // TypeDefIndex: 823
{
	// Methods

	// RVA: 0x19BDA30 Offset: 0x19BDA30 VA: 0x19BDA30
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x19BDA40 Offset: 0x19BDA40 VA: 0x19BDA40 Slot: 12
	public virtual void Invoke(object state, bool timedOut) { }

	// RVA: 0x19BDE68 Offset: 0x19BDE68 VA: 0x19BDE68 Slot: 13
	public virtual IAsyncResult BeginInvoke(object state, bool timedOut, AsyncCallback callback, object object) { }

	// RVA: 0x19BDF08 Offset: 0x19BDF08 VA: 0x19BDF08 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Threading
