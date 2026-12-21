// namespace: System.Threading
// kind: class
// source: dump.cs lines 77917-77942

public sealed class RegisteredWaitHandle : MarshalByRefObject // TypeDefIndex: 845
{
	// Fields
	private WaitHandle _waitObject; // 0x18
	private WaitOrTimerCallback _callback; // 0x20
	private object _state; // 0x28
	private WaitHandle _finalEvent; // 0x30
	private ManualResetEvent _cancelEvent; // 0x38
	private TimeSpan _timeout; // 0x40
	private int _callsInProcess; // 0x48
	private bool _executeOnlyOnce; // 0x4C
	private bool _unregistered; // 0x4D

	// Methods

	// RVA: 0x2142640 Offset: 0x2142640 VA: 0x2142640
	internal void .ctor(WaitHandle waitObject, WaitOrTimerCallback callback, object state, TimeSpan timeout, bool executeOnlyOnce) { }

	// RVA: 0x21426FC Offset: 0x21426FC VA: 0x21426FC
	internal void Wait(object state) { }

	// RVA: 0x2142C5C Offset: 0x2142C5C VA: 0x2142C5C
	private void DoCallBack(object timedOut) { }
}

// Namespace: System.Threading
