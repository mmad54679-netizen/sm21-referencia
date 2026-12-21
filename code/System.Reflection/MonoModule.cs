// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64639-64679

internal class MonoModule : RuntimeModule // TypeDefIndex: 583
{
	// Properties
	public override Assembly Assembly { get; }
	public override string ScopeName { get; }
	public override Guid ModuleVersionId { get; }

	// Methods

	// RVA: 0x23E0E14 Offset: 0x23E0E14 VA: 0x23E0E14 Slot: 10
	public override Assembly get_Assembly() { }

	// RVA: 0x23E0E1C Offset: 0x23E0E1C VA: 0x23E0E1C Slot: 11
	public override string get_ScopeName() { }

	// RVA: 0x23E0E24 Offset: 0x23E0E24 VA: 0x23E0E24 Slot: 12
	public override Guid get_ModuleVersionId() { }

	// RVA: 0x23E0E30 Offset: 0x23E0E30 VA: 0x23E0E30 Slot: 13
	public override bool IsResource() { }

	// RVA: 0x23E0E38 Offset: 0x23E0E38 VA: 0x23E0E38 Slot: 14
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23E0EB0 Offset: 0x23E0EB0 VA: 0x23E0EB0 Slot: 15
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23E0F30 Offset: 0x23E0F30 VA: 0x23E0F30 Slot: 16
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23E0FB0 Offset: 0x23E0FB0 VA: 0x23E0FB0 Slot: 8
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23E106C Offset: 0x23E106C VA: 0x23E106C
	internal RuntimeAssembly GetRuntimeAssembly() { }

	// RVA: 0x23E10EC Offset: 0x23E10EC VA: 0x23E10EC
	public void .ctor() { }
}

// Namespace: System.Reflection
