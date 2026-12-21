// namespace: System.Threading
// kind: class
// source: dump.cs lines 228365-228535

public class ReaderWriterLockSlim : IDisposable // TypeDefIndex: 3080
{
	// Fields
	private bool fIsReentrant; // 0x10
	private int myLock; // 0x14
	private uint numWriteWaiters; // 0x18
	private uint numReadWaiters; // 0x1C
	private uint numWriteUpgradeWaiters; // 0x20
	private uint numUpgradeWaiters; // 0x24
	private bool fNoWaiters; // 0x28
	private int upgradeLockOwnerId; // 0x2C
	private int writeLockOwnerId; // 0x30
	private EventWaitHandle writeEvent; // 0x38
	private EventWaitHandle readEvent; // 0x40
	private EventWaitHandle upgradeEvent; // 0x48
	private EventWaitHandle waitUpgradeEvent; // 0x50
	private static long s_nextLockID; // 0x0
	private long lockID; // 0x58
	[ThreadStaticAttribute] // RVA: 0xDA65EC Offset: 0xDA65EC VA: 0xDA65EC
	private static ReaderWriterCount t_rwc; // 0x80000000
	private bool fUpgradeThreadHoldingRead; // 0x60
	private uint owners; // 0x64
	private bool fDisposed; // 0x68

	// Properties
	public bool IsReadLockHeld { get; }
	public bool IsUpgradeableReadLockHeld { get; }
	public bool IsWriteLockHeld { get; }
	public int RecursiveReadCount { get; }
	public int RecursiveUpgradeCount { get; }
	public int RecursiveWriteCount { get; }
	public int WaitingReadCount { get; }
	public int WaitingUpgradeCount { get; }
	public int WaitingWriteCount { get; }

	// Methods

	// RVA: 0x2B3D5E4 Offset: 0x2B3D5E4 VA: 0x2B3D5E4
	private void InitializeThreadCounts() { }

	// RVA: 0x2B3D5F0 Offset: 0x2B3D5F0 VA: 0x2B3D5F0
	public void .ctor() { }

	// RVA: 0x2B3D5F8 Offset: 0x2B3D5F8 VA: 0x2B3D5F8
	public void .ctor(LockRecursionPolicy recursionPolicy) { }

	// RVA: 0x2B3D68C Offset: 0x2B3D68C VA: 0x2B3D68C
	private static bool IsRWEntryEmpty(ReaderWriterCount rwc) { }

	// RVA: 0x2B3D6CC Offset: 0x2B3D6CC VA: 0x2B3D6CC
	private bool IsRwHashEntryChanged(ReaderWriterCount lrwc) { }

	// RVA: 0x2B3D6F0 Offset: 0x2B3D6F0 VA: 0x2B3D6F0
	private ReaderWriterCount GetThreadRWCount(bool dontAllocate) { }

	// RVA: 0x2B3D810 Offset: 0x2B3D810 VA: 0x2B3D810
	public void EnterWriteLock() { }

	// RVA: 0x2B3D858 Offset: 0x2B3D858 VA: 0x2B3D858
	public bool TryEnterWriteLock(int millisecondsTimeout) { }

	// RVA: 0x2B3D944 Offset: 0x2B3D944 VA: 0x2B3D944
	private bool TryEnterWriteLock(ReaderWriterLockSlim.TimeoutTracker timeout) { }

	// RVA: 0x2B3D948 Offset: 0x2B3D948 VA: 0x2B3D948
	private bool TryEnterWriteLockCore(ReaderWriterLockSlim.TimeoutTracker timeout) { }

	// RVA: 0x2B3E0BC Offset: 0x2B3E0BC VA: 0x2B3E0BC
	public void EnterUpgradeableReadLock() { }

	// RVA: 0x2B3E104 Offset: 0x2B3E104 VA: 0x2B3E104
	public bool TryEnterUpgradeableReadLock(int millisecondsTimeout) { }

	// RVA: 0x2B3E13C Offset: 0x2B3E13C VA: 0x2B3E13C
	private bool TryEnterUpgradeableReadLock(ReaderWriterLockSlim.TimeoutTracker timeout) { }

	// RVA: 0x2B3E140 Offset: 0x2B3E140 VA: 0x2B3E140
	private bool TryEnterUpgradeableReadLockCore(ReaderWriterLockSlim.TimeoutTracker timeout) { }

	// RVA: 0x2B3E4C4 Offset: 0x2B3E4C4 VA: 0x2B3E4C4
	public void ExitWriteLock() { }

	// RVA: 0x2B3E680 Offset: 0x2B3E680 VA: 0x2B3E680
	public void ExitUpgradeableReadLock() { }

	// RVA: 0x2B3DE2C Offset: 0x2B3DE2C VA: 0x2B3DE2C
	private void LazyCreateEvent(ref EventWaitHandle waitEvent, bool makeAutoResetEvent) { }

	// RVA: 0x2B3DF20 Offset: 0x2B3DF20 VA: 0x2B3DF20
	private bool WaitOnEvent(EventWaitHandle waitEvent, ref uint numWaiters, ReaderWriterLockSlim.TimeoutTracker timeout, bool isWriteWaiter) { }

	// RVA: 0x2B3E644 Offset: 0x2B3E644 VA: 0x2B3E644
	private void ExitAndWakeUpAppropriateWaiters() { }

	// RVA: 0x2B3E97C Offset: 0x2B3E97C VA: 0x2B3E97C
	private void ExitAndWakeUpAppropriateWaitersPreferringWriters() { }

	// RVA: 0x2B3E8D8 Offset: 0x2B3E8D8 VA: 0x2B3E8D8
	private void ExitAndWakeUpAppropriateReadWaiters() { }

	// RVA: 0x2B3DD80 Offset: 0x2B3DD80 VA: 0x2B3DD80
	private bool IsWriterAcquired() { }

	// RVA: 0x2B3DD90 Offset: 0x2B3DD90 VA: 0x2B3DD90
	private void SetWriterAcquired() { }

	// RVA: 0x2B3E634 Offset: 0x2B3E634 VA: 0x2B3E634
	private void ClearWriterAcquired() { }

	// RVA: 0x2B3E844 Offset: 0x2B3E844 VA: 0x2B3E844
	private void SetWritersWaiting() { }

	// RVA: 0x2B3E8B8 Offset: 0x2B3E8B8 VA: 0x2B3E8B8
	private void ClearWritersWaiting() { }

	// RVA: 0x2B3E854 Offset: 0x2B3E854 VA: 0x2B3E854
	private void SetUpgraderWaiting() { }

	// RVA: 0x2B3E8C8 Offset: 0x2B3E8C8 VA: 0x2B3E8C8
	private void ClearUpgraderWaiting() { }

	// RVA: 0x2B3DDA0 Offset: 0x2B3DDA0 VA: 0x2B3DDA0
	private uint GetNumReaders() { }

	// RVA: 0x2B3EA14 Offset: 0x2B3EA14 VA: 0x2B3EA14
	private void EnterMyLock() { }

	// RVA: 0x2B3EA58 Offset: 0x2B3EA58 VA: 0x2B3EA58
	private void EnterMyLockSpin() { }

	// RVA: 0x2B3DD5C Offset: 0x2B3DD5C VA: 0x2B3DD5C
	private void ExitMyLock() { }

	// RVA: 0x2B3DDC8 Offset: 0x2B3DDC8 VA: 0x2B3DDC8
	private static void SpinWait(int SpinCount) { }

	// RVA: 0x2B3EAFC Offset: 0x2B3EAFC VA: 0x2B3EAFC Slot: 4
	public void Dispose() { }

	// RVA: 0x2B3EB04 Offset: 0x2B3EB04 VA: 0x2B3EB04
	private void Dispose(bool disposing) { }

	// RVA: 0x2B3EC68 Offset: 0x2B3EC68 VA: 0x2B3EC68
	public bool get_IsReadLockHeld() { }

	// RVA: 0x2B3EC84 Offset: 0x2B3EC84 VA: 0x2B3EC84
	public bool get_IsUpgradeableReadLockHeld() { }

	// RVA: 0x2B3ECA0 Offset: 0x2B3ECA0 VA: 0x2B3ECA0
	public bool get_IsWriteLockHeld() { }

	// RVA: 0x2B3ECBC Offset: 0x2B3ECBC VA: 0x2B3ECBC
	public int get_RecursiveReadCount() { }

	// RVA: 0x2B3ED38 Offset: 0x2B3ED38 VA: 0x2B3ED38
	public int get_RecursiveUpgradeCount() { }

	// RVA: 0x2B3EDE4 Offset: 0x2B3EDE4 VA: 0x2B3EDE4
	public int get_RecursiveWriteCount() { }

	// RVA: 0x2B3EE90 Offset: 0x2B3EE90 VA: 0x2B3EE90
	public int get_WaitingReadCount() { }

	// RVA: 0x2B3EE98 Offset: 0x2B3EE98 VA: 0x2B3EE98
	public int get_WaitingUpgradeCount() { }

	// RVA: 0x2B3EEA0 Offset: 0x2B3EEA0 VA: 0x2B3EEA0
	public int get_WaitingWriteCount() { }
}

// Namespace: 
