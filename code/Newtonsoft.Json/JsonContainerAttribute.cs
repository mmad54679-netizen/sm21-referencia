// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376044-376098

public abstract class JsonContainerAttribute : Attribute // TypeDefIndex: 6742
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE1582C Offset: 0xE1582C VA: 0xE1582C
	private Type <ItemConverterType>k__BackingField; // 0x10
	[NullableAttribute] // RVA: 0xE1583C Offset: 0xE1583C VA: 0xE1583C
	[CompilerGeneratedAttribute] // RVA: 0xE1583C Offset: 0xE1583C VA: 0xE1583C
	private object[] <ItemConverterParameters>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE158B8 Offset: 0xE158B8 VA: 0xE158B8
	private NamingStrategy <NamingStrategyInstance>k__BackingField; // 0x20
	internal Nullable<bool> _isReference; // 0x28
	internal Nullable<bool> _itemIsReference; // 0x2A
	internal Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling; // 0x2C
	internal Nullable<TypeNameHandling> _itemTypeNameHandling; // 0x34
	private Type _namingStrategyType; // 0x40
	[NullableAttribute] // RVA: 0xE158C8 Offset: 0xE158C8 VA: 0xE158C8
	private object[] _namingStrategyParameters; // 0x48

	// Properties
	public Type ItemConverterType { get; }
	[NullableAttribute] // RVA: 0xE21484 Offset: 0xE21484 VA: 0xE21484
	public object[] ItemConverterParameters { get; }
	public Type NamingStrategyType { get; }
	[NullableAttribute] // RVA: 0xE214F0 Offset: 0xE214F0 VA: 0xE214F0
	public object[] NamingStrategyParameters { get; }
	internal NamingStrategy NamingStrategyInstance { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1A418 Offset: 0xE1A418 VA: 0xE1A418
	// RVA: 0x1A54678 Offset: 0x1A54678 VA: 0x1A54678
	public Type get_ItemConverterType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A428 Offset: 0xE1A428 VA: 0xE1A428
	// RVA: 0x1A54680 Offset: 0x1A54680 VA: 0x1A54680
	public object[] get_ItemConverterParameters() { }

	// RVA: 0x1A54688 Offset: 0x1A54688 VA: 0x1A54688
	public Type get_NamingStrategyType() { }

	// RVA: 0x1A54690 Offset: 0x1A54690 VA: 0x1A54690
	public object[] get_NamingStrategyParameters() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A438 Offset: 0xE1A438 VA: 0xE1A438
	// RVA: 0x1A54698 Offset: 0x1A54698 VA: 0x1A54698
	internal NamingStrategy get_NamingStrategyInstance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A448 Offset: 0xE1A448 VA: 0xE1A448
	// RVA: 0x1A546A0 Offset: 0x1A546A0 VA: 0x1A546A0
	internal void set_NamingStrategyInstance(NamingStrategy value) { }
}

// Namespace: Newtonsoft.Json
[NullableContextAttribute] // RVA: 0xE12C38 Offset: 0xE12C38 VA: 0xE12C38
[NullableAttribute] // RVA: 0xE12C38 Offset: 0xE12C38 VA: 0xE12C38
