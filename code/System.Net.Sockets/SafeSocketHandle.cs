// namespace: System.Net.Sockets
// kind: class
// source: dump.cs lines 224556-224582

internal sealed class SafeSocketHandle : SafeHandleZeroOrMinusOneIsInvalid // TypeDefIndex: 2965
{
	// Fields
	private List<Thread> blocking_threads; // 0x20
	private Dictionary<Thread, StackTrace> threads_stacktraces; // 0x28
	private bool in_cleanup; // 0x30
	private static bool THROW_ON_ABORT_RETRIES; // 0x0

	// Methods

	// RVA: 0x1DEDC64 Offset: 0x1DEDC64 VA: 0x1DEDC64
	public void .ctor(IntPtr preexistingHandle, bool ownsHandle) { }

	// RVA: 0x1DEDD20 Offset: 0x1DEDD20 VA: 0x1DEDD20 Slot: 7
	protected override bool ReleaseHandle() { }

	// RVA: 0x1DEE1F0 Offset: 0x1DEE1F0 VA: 0x1DEE1F0
	public void RegisterForBlockingSyscall() { }

	// RVA: 0x1DEE42C Offset: 0x1DEE42C VA: 0x1DEE42C
	public void UnRegisterForBlockingSyscall() { }

	// RVA: 0x1DEE5C4 Offset: 0x1DEE5C4 VA: 0x1DEE5C4
	private static void .cctor() { }
}

// Namespace: System.Net.Sockets
