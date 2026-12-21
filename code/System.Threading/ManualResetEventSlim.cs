// namespace: System.Threading
// kind: class
// source: dump.cs lines 75834-75933

public class ManualResetEventSlim : IDisposable // TypeDefIndex: 780
{
	// Fields
	private const int DEFAULT_SPIN_SP = 1;
	private const int DEFAULT_SPIN_MP = 10;
	private object m_lock; // 0x10
	private ManualResetEvent m_eventObj; // 0x18
	private int m_combinedState; // 0x20
	private const int SignalledState_BitMask = -2147483648;
	private const int SignalledState_ShiftCount = 31;
	private const int Dispose_BitMask = 1073741824;
	private const int SpinCountState_BitMask = 1073217536;
	private const int SpinCountState_ShiftCount = 19;
	private const int SpinCountState_MaxValue = 2047;
	private const int NumWaitersState_BitMask = 524287;
	private const int NumWaitersState_ShiftCount = 0;
	private const int NumWaitersState_MaxValue = 524287;
	private static Action<object> s_cancellationTokenCallback; // 0x0

	// Properties
	public WaitHandle WaitHandle { get; }
	public bool IsSet { get; set; }
	public int SpinCount { get; set; }
	private int Waiters { get; set; }

	// Methods

	// RVA: 0x213F904 Offset: 0x213F904 VA: 0x213F904
	public WaitHandle get_WaitHandle() { }

	// RVA: 0x213FB30 Offset: 0x213FB30 VA: 0x213FB30
	public bool get_IsSet() { }

	// RVA: 0x213FBA4 Offset: 0x213FBA4 VA: 0x213FBA4
	private void set_IsSet(bool value) { }

	// RVA: 0x213FC68 Offset: 0x213FC68 VA: 0x213FC68
	public int get_SpinCount() { }

	// RVA: 0x213FCE0 Offset: 0x213FCE0 VA: 0x213FCE0
	private void set_SpinCount(int value) { }

	// RVA: 0x213FD20 Offset: 0x213FD20 VA: 0x213FD20
	private int get_Waiters() { }

	// RVA: 0x213FD8C Offset: 0x213FD8C VA: 0x213FD8C
	private void set_Waiters(int value) { }

	// RVA: 0x213FE70 Offset: 0x213FE70 VA: 0x213FE70
	public void .ctor(bool initialState) { }

	// RVA: 0x213FF18 Offset: 0x213FF18 VA: 0x213FF18
	public void .ctor(bool initialState, int spinCount) { }

	// RVA: 0x213FEA4 Offset: 0x213FEA4 VA: 0x213FEA4
	private void Initialize(bool initialState, int spinCount) { }

	// RVA: 0x2140078 Offset: 0x2140078 VA: 0x2140078
	private void EnsureLockObjectCreated() { }

	// RVA: 0x213F9E0 Offset: 0x213F9E0 VA: 0x213F9E0
	private bool LazyInitializeEvent() { }

	// RVA: 0x21400FC Offset: 0x21400FC VA: 0x21400FC
	public void Set() { }

	// RVA: 0x2140104 Offset: 0x2140104 VA: 0x2140104
	private void Set(bool duringCancellation) { }

	// RVA: 0x214031C Offset: 0x214031C VA: 0x214031C
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x21407D4 Offset: 0x21407D4 VA: 0x21407D4 Slot: 4
	public void Dispose() { }

	// RVA: 0x2140850 Offset: 0x2140850 VA: 0x2140850 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x213F944 Offset: 0x213F944 VA: 0x213F944
	private void ThrowIfDisposed() { }

	// RVA: 0x2140918 Offset: 0x2140918 VA: 0x2140918
	private static void CancellationTokenCallback(object obj) { }

	// RVA: 0x213FBC8 Offset: 0x213FBC8 VA: 0x213FBC8
	private void UpdateStateAtomically(int newBits, int updateBitsMask) { }

	// RVA: 0x213FCD4 Offset: 0x213FCD4 VA: 0x213FCD4
	private static int ExtractStatePortionAndShiftRight(int state, int mask, int rightBitShiftCount) { }

	// RVA: 0x213FB9C Offset: 0x213FB9C VA: 0x213FB9C
	private static int ExtractStatePortion(int state, int mask) { }

	// RVA: 0x2140A0C Offset: 0x2140A0C VA: 0x2140A0C
	private static void .cctor() { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD904E8 Offset: 0xD904E8 VA: 0xD904E8
[DebuggerDisplayAttribute] // RVA: 0xD904E8 Offset: 0xD904E8 VA: 0xD904E8
