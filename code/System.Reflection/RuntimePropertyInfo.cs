// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64754-64795

internal abstract class RuntimePropertyInfo : PropertyInfo, ISerializable // TypeDefIndex: 588
{
	// Properties
	internal BindingFlags BindingFlags { get; }
	public override Module Module { get; }
	private RuntimeType ReflectedTypeInternal { get; }

	// Methods

	// RVA: 0x23E4FDC Offset: 0x23E4FDC VA: 0x23E4FDC
	internal BindingFlags get_BindingFlags() { }

	// RVA: 0x23E4FE4 Offset: 0x23E4FE4 VA: 0x23E4FE4 Slot: 16
	public override Module get_Module() { }

	// RVA: 0x23E5008 Offset: 0x23E5008 VA: 0x23E5008
	internal RuntimeType GetDeclaringTypeInternal() { }

	// RVA: 0x23E5094 Offset: 0x23E5094 VA: 0x23E5094
	private RuntimeType get_ReflectedTypeInternal() { }

	// RVA: 0x23E4FE8 Offset: 0x23E4FE8 VA: 0x23E4FE8
	internal RuntimeModule GetRuntimeModule() { }

	// RVA: 0x23E5120 Offset: 0x23E5120 VA: 0x23E5120 Slot: 3
	public override string ToString() { }

	// RVA: 0x23E5128 Offset: 0x23E5128 VA: 0x23E5128
	private string FormatNameAndSig(bool serialization) { }

	// RVA: 0x23E527C Offset: 0x23E527C VA: 0x23E527C Slot: 37
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DCE68 Offset: 0x23DCE68 VA: 0x23DCE68
	internal string SerializationToString() { }

	// RVA: 0x23E2828 Offset: 0x23E2828 VA: 0x23E2828
	protected void .ctor() { }
}

// Namespace: System.Reflection
[Serializable]
