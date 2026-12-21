// namespace: (global)
// kind: struct
// source: dump.cs lines 67347-67373

private struct Stream.<CopyToAsyncInternal>d__27 : IAsyncStateMachine // TypeDefIndex: 642
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public int bufferSize; // 0x20
	public Stream destination; // 0x28
	private byte[] <buffer>5__1; // 0x30
	private int <bytesRead>5__2; // 0x38
	public CancellationToken cancellationToken; // 0x40
	public Stream <>4__this; // 0x48
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter <>u__1; // 0x50
	private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<int> <>u__2; // 0x60

	// Methods

	// RVA: 0xF49BF4 Offset: 0xF49BF4 VA: 0xF49BF4 Slot: 4
	private void MoveNext() { }

	[DebuggerHiddenAttribute] // RVA: 0xD999CC Offset: 0xD999CC VA: 0xD999CC
	// RVA: 0xF49BFC Offset: 0xF49BFC VA: 0xF49BFC Slot: 5
	private void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FEA0 Offset: 0xD8FEA0 VA: 0xD8FEA0
[Serializable]
