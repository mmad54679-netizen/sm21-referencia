// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80920-80947

internal sealed class SynchronizationContextAwaitTaskContinuation : AwaitTaskContinuation // TypeDefIndex: 890
{
	// Fields
	private static readonly SendOrPostCallback s_postCallback; // 0x0
	private static ContextCallback s_postActionCallback; // 0x8
	private readonly SynchronizationContext m_syncContext; // 0x20

	// Methods

	// RVA: 0x19ADBDC Offset: 0x19ADBDC VA: 0x19ADBDC
	internal void .ctor(SynchronizationContext context, Action action, bool flowExecutionContext, ref StackCrawlMark stackMark) { }

	// RVA: 0x19ADC14 Offset: 0x19ADC14 VA: 0x19ADC14 Slot: 4
	internal sealed override void Run(Task task, bool canInlineContinuationTask) { }

	// RVA: 0x19ADE1C Offset: 0x19ADE1C VA: 0x19ADE1C
	private static void PostAction(object state) { }

	// RVA: 0x19ADEC8 Offset: 0x19ADEC8 VA: 0x19ADEC8
	private static ContextCallback GetPostActionCallback() { }

	// RVA: 0x19ADF88 Offset: 0x19ADF88 VA: 0x19ADF88
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD90AF0 Offset: 0xD90AF0 VA: 0xD90AF0
[Serializable]
