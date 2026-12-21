// namespace: System
// kind: class
// source: dump.cs lines 53977-54003

public class UnhandledExceptionEventArgs : EventArgs // TypeDefIndex: 330
{
	// Fields
	private object _Exception; // 0x10
	private bool _IsTerminating; // 0x18

	// Properties
	public object ExceptionObject { get; }
	public bool IsTerminating { get; }

	// Methods

	// RVA: 0x2854D04 Offset: 0x2854D04 VA: 0x2854D04
	public void .ctor(object exception, bool isTerminating) { }

	[ReliabilityContractAttribute] // RVA: 0xD986FC Offset: 0xD986FC VA: 0xD986FC
	// RVA: 0x2854D8C Offset: 0x2854D8C VA: 0x2854D8C
	public object get_ExceptionObject() { }

	[ReliabilityContractAttribute] // RVA: 0xD98714 Offset: 0xD98714 VA: 0xD98714
	// RVA: 0x2854D94 Offset: 0x2854D94 VA: 0x2854D94
	public bool get_IsTerminating() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E654 Offset: 0xD8E654 VA: 0xD8E654
[Serializable]
