// namespace: (global)
// kind: class
// source: dump.cs lines 318719-318759

private sealed class UnitySynchronizationContext.<SignaledCoroutine>c__Iterator0 : IEnumerator, IDisposable, IEnumerator<object> // TypeDefIndex: 5265
{
	// Fields
	internal Func<IEnumerator> coroutine; // 0x10
	internal ManualResetEvent newSignal; // 0x18
	internal object $current; // 0x20
	internal bool $disposing; // 0x28
	internal int $PC; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHiddenAttribute] // RVA: 0xDF8048 Offset: 0xDF8048 VA: 0xDF8048
	// RVA: 0x2B804F8 Offset: 0x2B804F8 VA: 0x2B804F8
	public void .ctor() { }

	// RVA: 0x2B80500 Offset: 0x2B80500 VA: 0x2B80500 Slot: 4
	public bool MoveNext() { }

	[DebuggerHiddenAttribute] // RVA: 0xDF8058 Offset: 0xDF8058 VA: 0xDF8058
	// RVA: 0x2B805CC Offset: 0x2B805CC VA: 0x2B805CC Slot: 8
	private object System.Collections.Generic.IEnumerator<object>.get_Current() { }

	[DebuggerHiddenAttribute] // RVA: 0xDF8068 Offset: 0xDF8068 VA: 0xDF8068
	// RVA: 0x2B805D4 Offset: 0x2B805D4 VA: 0x2B805D4 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHiddenAttribute] // RVA: 0xDF8078 Offset: 0xDF8078 VA: 0xDF8078
	// RVA: 0x2B805DC Offset: 0x2B805DC VA: 0x2B805DC Slot: 7
	public void Dispose() { }

	[DebuggerHiddenAttribute] // RVA: 0xDF8088 Offset: 0xDF8088 VA: 0xDF8088
	// RVA: 0x2B805F0 Offset: 0x2B805F0 VA: 0x2B805F0 Slot: 6
	public void Reset() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF7B78 Offset: 0xDF7B78 VA: 0xDF7B78
