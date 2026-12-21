// namespace: (global)
// kind: class
// source: dump.cs lines 67222-67273

internal sealed class Stream.SynchronousAsyncResult : IAsyncResult // TypeDefIndex: 639
{
	// Fields
	private readonly object _stateObject; // 0x10
	private readonly bool _isWrite; // 0x18
	private ManualResetEvent _waitHandle; // 0x20
	private ExceptionDispatchInfo _exceptionInfo; // 0x28
	private bool _endXxxCalled; // 0x30
	private int _bytesRead; // 0x34

	// Properties
	public bool IsCompleted { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public object AsyncState { get; }
	public bool CompletedSynchronously { get; }

	// Methods

	// RVA: 0x1F9A77C Offset: 0x1F9A77C VA: 0x1F9A77C
	internal void .ctor(int bytesRead, object asyncStateObject) { }

	// RVA: 0x1F9A89C Offset: 0x1F9A89C VA: 0x1F9A89C
	internal void .ctor(object asyncStateObject) { }

	// RVA: 0x1F9A7B8 Offset: 0x1F9A7B8 VA: 0x1F9A7B8
	internal void .ctor(Exception ex, object asyncStateObject, bool isWrite) { }

	// RVA: 0x1F9B894 Offset: 0x1F9B894 VA: 0x1F9B894 Slot: 4
	public bool get_IsCompleted() { }

	// RVA: 0x1F9B89C Offset: 0x1F9B89C VA: 0x1F9B89C Slot: 5
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x1F9B98C Offset: 0x1F9B98C VA: 0x1F9B98C Slot: 6
	public object get_AsyncState() { }

	// RVA: 0x1F9B994 Offset: 0x1F9B994 VA: 0x1F9B994 Slot: 7
	public bool get_CompletedSynchronously() { }

	// RVA: 0x1F9B99C Offset: 0x1F9B99C VA: 0x1F9B99C
	internal void ThrowIfError() { }

	// RVA: 0x1F9A80C Offset: 0x1F9A80C VA: 0x1F9A80C
	internal static int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1F9A8D0 Offset: 0x1F9A8D0 VA: 0x1F9A8D0
	internal static void EndWrite(IAsyncResult asyncResult) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD8FE70 Offset: 0xD8FE70 VA: 0xD8FE70
[Serializable]
