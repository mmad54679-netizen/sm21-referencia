// namespace: (global)
// kind: class
// source: dump.cs lines 80124-80148

internal class Task.ContingentProperties // TypeDefIndex: 867
{
	// Fields
	internal ExecutionContext m_capturedContext; // 0x10
	internal ManualResetEventSlim m_completionEvent; // 0x18
	internal TaskExceptionHolder m_exceptionsHolder; // 0x20
	internal CancellationToken m_cancellationToken; // 0x28
	internal Shared<CancellationTokenRegistration> m_cancellationRegistration; // 0x30
	internal int m_internalCancellationRequested; // 0x38
	internal int m_completionCountdown; // 0x3C
	internal List<Task> m_exceptionalChildren; // 0x40

	// Methods

	// RVA: 0x19B0C2C Offset: 0x19B0C2C VA: 0x19B0C2C
	internal void SetCompleted() { }

	// RVA: 0x19B0C64 Offset: 0x19B0C64 VA: 0x19B0C64
	internal void DeregisterCancellationCallback() { }

	// RVA: 0x19AE2EC Offset: 0x19AE2EC VA: 0x19AE2EC
	public void .ctor() { }
}

// Namespace: 
