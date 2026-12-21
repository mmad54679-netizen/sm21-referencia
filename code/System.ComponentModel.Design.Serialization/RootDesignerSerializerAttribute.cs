// namespace: System.ComponentModel.Design.Serialization
// kind: class
// source: dump.cs lines 216625-216646

public sealed class RootDesignerSerializerAttribute : Attribute // TypeDefIndex: 2752
{
	// Fields
	private bool reloadable; // 0x10
	private string serializerTypeName; // 0x18
	private string serializerBaseTypeName; // 0x20
	private string typeId; // 0x28

	// Properties
	public override object TypeId { get; }

	// Methods

	// RVA: 0x226DD50 Offset: 0x226DD50 VA: 0x226DD50
	public void .ctor(string serializerTypeName, string baseSerializerTypeName, bool reloadable) { }

	// RVA: 0x226DD94 Offset: 0x226DD94 VA: 0x226DD94 Slot: 4
	public override object get_TypeId() { }
}

// Namespace: System.Security.Authentication
[Serializable]
