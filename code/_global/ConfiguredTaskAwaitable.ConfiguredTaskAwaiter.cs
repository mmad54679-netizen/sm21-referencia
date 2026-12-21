// namespace: (global)
// kind: struct
// source: dump.cs lines 95969-95996

public struct ConfiguredTaskAwaitable.ConfiguredTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion // TypeDefIndex: 1335
{
	// Fields
	private readonly Task m_task; // 0x0
	private readonly bool m_continueOnCapturedContext; // 0x8

	// Properties
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0xF3BD9C Offset: 0xF3BD9C VA: 0xF3BD9C
	internal void .ctor(Task task, bool continueOnCapturedContext) { }

	// RVA: 0xF3BDAC Offset: 0xF3BDAC VA: 0xF3BDAC
	public bool get_IsCompleted() { }

	// RVA: 0xF3BDC8 Offset: 0xF3BDC8 VA: 0xF3BDC8 Slot: 5
	public void OnCompleted(Action continuation) { }

	// RVA: 0xF3BDDC Offset: 0xF3BDDC VA: 0xF3BDDC Slot: 4
	public void UnsafeOnCompleted(Action continuation) { }

	// RVA: 0xF3BDF0 Offset: 0xF3BDF0 VA: 0xF3BDF0
	public void GetResult() { }
}

// Namespace: System.Runtime.CompilerServices
