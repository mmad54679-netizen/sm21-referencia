// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64048-64080

internal abstract class RuntimeEventInfo : EventInfo, ISerializable // TypeDefIndex: 572
{
	// Properties
	internal BindingFlags BindingFlags { get; }
	public override Module Module { get; }
	private RuntimeType ReflectedTypeInternal { get; }

	// Methods

	// RVA: 0x23E4734 Offset: 0x23E4734 VA: 0x23E4734
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x23E473C Offset: 0x23E473C VA: 0x23E473C Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23E4760 Offset: 0x23E4760 VA: 0x23E4760
	internal RuntimeType GetDeclaringTypeInternal() { }

	// RVA: 0x23E47EC Offset: 0x23E47EC VA: 0x23E47EC
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x23E4740 Offset: 0x23E4740 VA: 0x23E4740
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x23E4878 Offset: 0x23E4878 VA: 0x23E4878 Slot: 27
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DF944 Offset: 0x23DF944 VA: 0x23DF944
	protected void .ctor() { }
}

// Namespace: System.Reflection
[Serializable]
