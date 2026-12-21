// namespace: System.Threading
// kind: class
// source: dump.cs lines 76161-76182

public class AbandonedMutexException : SystemException // TypeDefIndex: 789
{
	// Fields
	private int m_MutexIndex; // 0x88
	private Mutex m_Mutex; // 0x90

	// Methods

	// RVA: 0x213AC10 Offset: 0x213AC10 VA: 0x213AC10
	public void .ctor() { }

	// RVA: 0x213AC8C Offset: 0x213AC8C VA: 0x213AC8C
	public void .ctor(int location, WaitHandle handle) { }

	// RVA: 0x213AD64 Offset: 0x213AD64 VA: 0x213AD64
	private void SetupException(int location, WaitHandle handle) { }

	// RVA: 0x213ADD8 Offset: 0x213ADD8 VA: 0x213ADD8
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System.Threading
