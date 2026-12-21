// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64317-64361

internal abstract class RuntimeMethodInfo : MethodInfo, ISerializable // TypeDefIndex: 578
{
	// Properties
	internal BindingFlags BindingFlags { get; }
	public override Module Module { get; }
	private RuntimeType ReflectedTypeInternal { get; }

	// Methods

	// RVA: 0x23E4B58 Offset: 0x23E4B58 VA: 0x23E4B58
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x23E4B60 Offset: 0x23E4B60 VA: 0x23E4B60 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23E4BF8 Offset: 0x23E4BF8 VA: 0x23E4BF8
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x23E4C84 Offset: 0x23E4C84 VA: 0x23E4C84 Slot: 40
	internal override string FormatNameAndSig(bool serialization) { }

	// RVA: 0x23E4DD4 Offset: 0x23E4DD4 VA: 0x23E4DD4 Slot: 48
	public override Delegate CreateDelegate(Type delegateType) { }

	// RVA: 0x23E4DE8 Offset: 0x23E4DE8 VA: 0x23E4DE8 Slot: 49
	public override Delegate CreateDelegate(Type delegateType, object target) { }

	// RVA: 0x23E4E00 Offset: 0x23E4E00 VA: 0x23E4E00 Slot: 3
	public override string ToString() { }

	// RVA: 0x23E4B64 Offset: 0x23E4B64 VA: 0x23E4B64
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x23E4E98 Offset: 0x23E4E98 VA: 0x23E4E98 Slot: 51
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DCE84 Offset: 0x23DCE84 VA: 0x23DCE84
	internal string SerializationToString() { }

	// RVA: 0x23E0128 Offset: 0x23E0128 VA: 0x23E0128
	protected void .ctor() { }
}

// Namespace: System.Reflection
[Serializable]
