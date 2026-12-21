// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64493-64528

internal abstract class RuntimeConstructorInfo : ConstructorInfo, ISerializable // TypeDefIndex: 580
{
	// Properties
	public override Module Module { get; }
	internal BindingFlags BindingFlags { get; }
	private RuntimeType ReflectedTypeInternal { get; }

	// Methods

	// RVA: 0x23E43E0 Offset: 0x23E43E0 VA: 0x23E43E0 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23E43E4 Offset: 0x23E43E4 VA: 0x23E43E4
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x23E4474 Offset: 0x23E4474 VA: 0x23E4474
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x23E447C Offset: 0x23E447C VA: 0x23E447C
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x23E4508 Offset: 0x23E4508 VA: 0x23E4508 Slot: 45
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DCE70 Offset: 0x23DCE70 VA: 0x23DCE70
	internal string SerializationToString() { }

	// RVA: 0x23E4604 Offset: 0x23E4604 VA: 0x23E4604
	internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DF450 Offset: 0x23DF450 VA: 0x23DF450
	protected void .ctor() { }
}

// Namespace: System.Reflection
[Serializable]
