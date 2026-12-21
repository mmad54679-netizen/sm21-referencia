// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64132-64163

internal abstract class RuntimeFieldInfo : FieldInfo, ISerializable // TypeDefIndex: 574
{
	// Properties
	internal BindingFlags BindingFlags { get; }
	public override Module Module { get; }
	private RuntimeType ReflectedTypeInternal { get; }

	// Methods

	// RVA: 0x23E493C Offset: 0x23E493C VA: 0x23E493C
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x23E4944 Offset: 0x23E4944 VA: 0x23E4944 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23E4968 Offset: 0x23E4968 VA: 0x23E4968
	internal RuntimeType GetDeclaringTypeInternal() { }

	// RVA: 0x23E49F4 Offset: 0x23E49F4 VA: 0x23E49F4
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x23E4948 Offset: 0x23E4948 VA: 0x23E4948
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x23E4A80 Offset: 0x23E4A80 VA: 0x23E4A80 Slot: 35
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23E4250 Offset: 0x23E4250 VA: 0x23E4250
	protected void .ctor() { }
}

// Namespace: System.Reflection
