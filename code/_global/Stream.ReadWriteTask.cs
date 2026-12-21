// namespace: (global)
// kind: class
// source: dump.cs lines 67108-67136

private sealed class Stream.ReadWriteTask : Task<int>, ITaskCompletionAction // TypeDefIndex: 637
{
	// Fields
	internal readonly bool _isRead; // 0x54
	internal Stream _stream; // 0x58
	internal byte[] _buffer; // 0x60
	internal int _offset; // 0x68
	internal int _count; // 0x6C
	private AsyncCallback _callback; // 0x70
	private ExecutionContext _context; // 0x78
	private static ContextCallback s_invokeAsyncCallback; // 0x0

	// Methods

	// RVA: 0x1F9ACA8 Offset: 0x1F9ACA8 VA: 0x1F9ACA8
	internal void ClearBeginState() { }

	// RVA: 0x1F99588 Offset: 0x1F99588 VA: 0x1F99588
	public void .ctor(bool isRead, Func<object, int> function, object state, Stream stream, byte[] buffer, int offset, int count, AsyncCallback callback) { }

	// RVA: 0x1F9B678 Offset: 0x1F9B678 VA: 0x1F9B678
	private static void InvokeAsyncCallback(object completedTask) { }

	// RVA: 0x1F9B6F4 Offset: 0x1F9B6F4 VA: 0x1F9B6F4 Slot: 20
	private void System.Threading.Tasks.ITaskCompletionAction.Invoke(Task completingTask) { }
}

// Namespace: 
[Serializable]
