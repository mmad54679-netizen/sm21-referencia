// namespace: System.Threading
// kind: class
// source: dump.cs lines 77615-77706

public abstract class WaitHandle : MarshalByRefObject, IDisposable // TypeDefIndex: 837
{
	// Fields
	public const int WaitTimeout = 258;
	private const int MAX_WAITHANDLES = 64;
	private IntPtr waitHandle; // 0x18
	internal SafeWaitHandle safeWaitHandle; // 0x20
	internal bool hasThreadAffinity; // 0x28
	private const int WAIT_OBJECT_0 = 0;
	private const int WAIT_ABANDONED = 128;
	private const int WAIT_FAILED = 2147483647;
	private const int ERROR_TOO_MANY_POSTS = 298;
	protected static readonly IntPtr InvalidHandle; // 0x0
	internal const int MaxWaitHandles = 64;

	// Properties
	[ObsoleteAttribute] // RVA: 0xD9C8B4 Offset: 0xD9C8B4 VA: 0xD9C8B4
	public virtual IntPtr Handle { set; }
	public SafeWaitHandle SafeWaitHandle { get; }

	// Methods

	// RVA: 0x19BCA44 Offset: 0x19BCA44 VA: 0x19BCA44
	protected void .ctor() { }

	// RVA: 0x19BCA6C Offset: 0x19BCA6C VA: 0x19BCA6C
	private void Init() { }

	// RVA: 0x19BCAE8 Offset: 0x19BCAE8 VA: 0x19BCAE8 Slot: 7
	public virtual void set_Handle(IntPtr value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A27C Offset: 0xD9A27C VA: 0xD9A27C
	// RVA: 0x19BCBD4 Offset: 0x19BCBD4 VA: 0x19BCBD4
	public SafeWaitHandle get_SafeWaitHandle() { }

	// RVA: 0x19BCC90 Offset: 0x19BCC90 VA: 0x19BCC90
	internal void SetHandleInternal(SafeWaitHandle handle) { }

	// RVA: 0x19BCCC8 Offset: 0x19BCCC8 VA: 0x19BCCC8 Slot: 8
	public virtual bool WaitOne(int millisecondsTimeout, bool exitContext) { }

	// RVA: 0x19BCE18 Offset: 0x19BCE18 VA: 0x19BCE18 Slot: 9
	public virtual bool WaitOne() { }

	// RVA: 0x19BCE2C Offset: 0x19BCE2C VA: 0x19BCE2C Slot: 10
	public virtual bool WaitOne(int millisecondsTimeout) { }

	// RVA: 0x19BCD88 Offset: 0x19BCD88 VA: 0x19BCD88
	private bool WaitOne(long timeout, bool exitContext) { }

	// RVA: 0x19BCE3C Offset: 0x19BCE3C VA: 0x19BCE3C
	internal static bool InternalWaitOne(SafeHandle waitableSafeHandle, long millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A294 Offset: 0xD9A294 VA: 0xD9A294
	// RVA: 0x19BD0C0 Offset: 0x19BD0C0 VA: 0x19BD0C0
	public static int WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A2AC Offset: 0xD9A2AC VA: 0xD9A2AC
	// RVA: 0x19BD6C0 Offset: 0x19BD6C0 VA: 0x19BD6C0
	public static int WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext) { }

	// RVA: 0x19BD060 Offset: 0x19BD060 VA: 0x19BD060
	private static void ThrowAbandonedMutexException() { }

	// RVA: 0x19BD64C Offset: 0x19BD64C VA: 0x19BD64C
	private static void ThrowAbandonedMutexException(int location, WaitHandle handle) { }

	// RVA: 0x19BD7D8 Offset: 0x19BD7D8 VA: 0x19BD7D8 Slot: 11
	public virtual void Close() { }

	// RVA: 0x19BD854 Offset: 0x19BD854 VA: 0x19BD854 Slot: 12
	protected virtual void Dispose(bool explicitDisposing) { }

	// RVA: 0x19BD8A0 Offset: 0x19BD8A0 VA: 0x19BD8A0 Slot: 6
	public void Dispose() { }

	// RVA: 0x19BD3CC Offset: 0x19BD3CC VA: 0x19BD3CC
	private static int WaitMultiple(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext, bool WaitAll) { }

	// RVA: 0x19BCF50 Offset: 0x19BCF50 VA: 0x19BCF50
	private static int WaitOneNative(SafeHandle waitableSafeHandle, uint millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

	// RVA: 0x19BD91C Offset: 0x19BD91C VA: 0x19BD91C
	private static int Wait_internal(IntPtr* handles, int numHandles, bool waitAll, int ms) { }

	// RVA: 0x19BD924 Offset: 0x19BD924 VA: 0x19BD924
	private static void .cctor() { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD90894 Offset: 0xD90894 VA: 0xD90894
[Serializable]
