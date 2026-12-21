// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63106-63132

public abstract class TypeInfo : Type, IReflectableType // TypeDefIndex: 551
{
	// Properties
	public virtual IEnumerable<FieldInfo> DeclaredFields { get; }
	public virtual IEnumerable<Type> ImplementedInterfaces { get; }

	// Methods

	[FriendAccessAllowedAttribute] // RVA: 0xD993F4 Offset: 0xD993F4 VA: 0xD993F4
	// RVA: 0x23E5E8C Offset: 0x23E5E8C VA: 0x23E5E8C
	internal void .ctor() { }

	// RVA: 0x23E5EF4 Offset: 0x23E5EF4 VA: 0x23E5EF4 Slot: 127
	private TypeInfo System.Reflection.IReflectableType.GetTypeInfo() { }

	// RVA: 0x23E5EF8 Offset: 0x23E5EF8 VA: 0x23E5EF8 Slot: 128
	public virtual IEnumerable<FieldInfo> get_DeclaredFields() { }

	// RVA: 0x23E5F0C Offset: 0x23E5F0C VA: 0x23E5F0C Slot: 129
	public virtual IEnumerable<Type> get_ImplementedInterfaces() { }
}

// Namespace: System.Reflection
[ComDefaultInterfaceAttribute] // RVA: 0xD8F664 Offset: 0xD8F664 VA: 0xD8F664
[ClassInterfaceAttribute] // RVA: 0xD8F664 Offset: 0xD8F664 VA: 0xD8F664
[ComVisibleAttribute] // RVA: 0xD8F664 Offset: 0xD8F664 VA: 0xD8F664
[Serializable]
