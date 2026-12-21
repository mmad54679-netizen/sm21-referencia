// namespace: (global)
// kind: class
// source: dump.cs lines 219743-219761

internal abstract class TimerThread.Timer : IDisposable // TypeDefIndex: 2858
{
	// Fields
	private readonly int m_StartTimeMilliseconds; // 0x10
	private readonly int m_DurationMilliseconds; // 0x14

	// Methods

	// RVA: 0x1A8FD7C Offset: 0x1A8FD7C VA: 0x1A8FD7C
	internal void .ctor(int durationMilliseconds) { }

	// RVA: -1 Offset: -1 Slot: 5
	internal abstract bool Cancel();

	// RVA: 0x1A8FDB4 Offset: 0x1A8FDB4 VA: 0x1A8FDB4 Slot: 4
	public void Dispose() { }
}

// Namespace: 
