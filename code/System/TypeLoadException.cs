// namespace: System
// kind: class
// source: dump.cs lines 53602-53643

public class TypeLoadException : SystemException, ISerializable // TypeDefIndex: 325
{
	// Fields
	private string ClassName; // 0x88
	private string AssemblyName; // 0x90
	private string MessageArg; // 0x98
	internal int ResourceId; // 0xA0

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x284FFA8 Offset: 0x284FFA8 VA: 0x284FFA8
	public void .ctor() { }

	// RVA: 0x284F87C Offset: 0x284F87C VA: 0x284F87C
	public void .ctor(string message) { }

	// RVA: 0x285001C Offset: 0x285001C VA: 0x285001C Slot: 5
	public override string get_Message() { }

	// RVA: 0x2850040 Offset: 0x2850040 VA: 0x2850040
	private void SetMessageField() { }

	// RVA: 0x2850144 Offset: 0x2850144 VA: 0x2850144
	private void .ctor(string className, string assemblyName) { }

	// RVA: 0x2850150 Offset: 0x2850150 VA: 0x2850150
	private void .ctor(string className, string assemblyName, string messageArg, int resourceId) { }

	// RVA: 0x28501BC Offset: 0x28501BC VA: 0x28501BC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x28502E0 Offset: 0x28502E0 VA: 0x28502E0 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E56C Offset: 0xD8E56C VA: 0xD8E56C
[CLSCompliantAttribute] // RVA: 0xD8E56C Offset: 0xD8E56C VA: 0xD8E56C
[Serializable]
