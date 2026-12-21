// namespace: System.Threading
// kind: class
// source: dump.cs lines 76783-76820

internal class OSSpecificSynchronizationContext : SynchronizationContext // TypeDefIndex: 810
{
	// Fields
	private object m_OSSynchronizationContext; // 0x18
	private static readonly ConditionalWeakTable<object, OSSpecificSynchronizationContext> s_ContextCache; // 0x0

	// Methods

	// RVA: 0x2141014 Offset: 0x2141014 VA: 0x2141014
	private void .ctor(object osContext) { }

	// RVA: 0x2141040 Offset: 0x2141040 VA: 0x2141040
	public static OSSpecificSynchronizationContext Get() { }

	// RVA: 0x2141198 Offset: 0x2141198 VA: 0x2141198 Slot: 8
	public override SynchronizationContext CreateCopy() { }

	// RVA: 0x2141200 Offset: 0x2141200 VA: 0x2141200 Slot: 4
	public override void Send(SendOrPostCallback d, object state) { }

	// RVA: 0x2141260 Offset: 0x2141260 VA: 0x2141260 Slot: 5
	public override void Post(SendOrPostCallback d, object state) { }

	[OSSpecificSynchronizationContext.MonoPInvokeCallbackAttribute] // RVA: 0xD9A0CC Offset: 0xD9A0CC VA: 0xD9A0CC
	// RVA: 0x2140EB8 Offset: 0x2140EB8 VA: 0x2140EB8
	private static void InvocationEntry(IntPtr arg) { }

	// RVA: 0x2141194 Offset: 0x2141194 VA: 0x2141194
	private static object GetOSContext() { }

	// RVA: 0x21413D8 Offset: 0x21413D8 VA: 0x21413D8
	private static void PostInternal(object osSynchronizationContext, IntPtr callback, IntPtr arg) { }

	// RVA: 0x21413FC Offset: 0x21413FC VA: 0x21413FC
	private static void .cctor() { }
}

// Namespace: 
