// namespace: (global)
// kind: struct
// source: dump.cs lines 228536-228559

private struct ReaderWriterLockSlim.TimeoutTracker // TypeDefIndex: 3081
{
	// Fields
	private int m_total; // 0x0
	private int m_start; // 0x4

	// Properties
	public int RemainingMilliseconds { get; }
	public bool IsExpired { get; }

	// Methods

	// RVA: 0xF67BB4 Offset: 0xF67BB4 VA: 0xF67BB4
	public void .ctor(int millisecondsTimeout) { }

	// RVA: 0xF67BBC Offset: 0xF67BBC VA: 0xF67BBC
	public int get_RemainingMilliseconds() { }

	// RVA: 0xF67BC4 Offset: 0xF67BC4 VA: 0xF67BC4
	public bool get_IsExpired() { }
}

// Namespace: System.Threading.Tasks
[ExtensionAttribute] // RVA: 0xDA536C Offset: 0xDA536C VA: 0xDA536C
