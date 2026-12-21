// namespace: System.Runtime.ConstrainedExecution
// kind: enum
// source: dump.cs lines 94684-94695

public enum Consistency // TypeDefIndex: 1308
{
	// Fields
	public int value__; // 0x0
	public const Consistency MayCorruptProcess = 0;
	public const Consistency MayCorruptAppDomain = 1;
	public const Consistency MayCorruptInstance = 2;
	public const Consistency WillNotCorruptState = 3;
}

// Namespace: System.Runtime.ConstrainedExecution
[Serializable]
