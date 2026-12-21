// namespace: System.Threading
// kind: class
// source: dump.cs lines 76734-76782

public class SynchronizationContext // TypeDefIndex: 809
{
	// Fields
	private SynchronizationContextProperties _props; // 0x10
	private static Type s_cachedPreparedType1; // 0x0
	private static Type s_cachedPreparedType2; // 0x8
	private static Type s_cachedPreparedType3; // 0x10
	private static Type s_cachedPreparedType4; // 0x18
	private static Type s_cachedPreparedType5; // 0x20

	// Properties
	public static SynchronizationContext Current { get; }
	internal static SynchronizationContext CurrentNoFlow { get; }

	// Methods

	// RVA: 0x19ABA24 Offset: 0x19ABA24 VA: 0x19ABA24
	public void .ctor() { }

	// RVA: 0x19ABA2C Offset: 0x19ABA2C VA: 0x19ABA2C Slot: 4
	public virtual void Send(SendOrPostCallback d, object state) { }

	// RVA: 0x19ABA4C Offset: 0x19ABA4C VA: 0x19ABA4C Slot: 5
	public virtual void Post(SendOrPostCallback d, object state) { }

	// RVA: 0x19ABB04 Offset: 0x19ABB04 VA: 0x19ABB04 Slot: 6
	public virtual void OperationStarted() { }

	// RVA: 0x19ABB08 Offset: 0x19ABB08 VA: 0x19ABB08 Slot: 7
	public virtual void OperationCompleted() { }

	// RVA: 0x19ABB0C Offset: 0x19ABB0C VA: 0x19ABB0C
	public static void SetSynchronizationContext(SynchronizationContext syncContext) { }

	// RVA: 0x19ABBE0 Offset: 0x19ABBE0 VA: 0x19ABBE0
	public static SynchronizationContext get_Current() { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A0BC Offset: 0xD9A0BC VA: 0xD9A0BC
	// RVA: 0x19ABC8C Offset: 0x19ABC8C VA: 0x19ABC8C
	internal static SynchronizationContext get_CurrentNoFlow() { }

	// RVA: 0x19ABC2C Offset: 0x19ABC2C VA: 0x19ABC2C
	private static SynchronizationContext GetThreadLocalContext() { }

	// RVA: 0x19ABCD0 Offset: 0x19ABCD0 VA: 0x19ABCD0 Slot: 8
	public virtual SynchronizationContext CreateCopy() { }
}

// Namespace: System.Threading
