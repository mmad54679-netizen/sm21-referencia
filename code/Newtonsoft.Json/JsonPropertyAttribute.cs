// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376432-376512

public sealed class JsonPropertyAttribute : Attribute // TypeDefIndex: 6755
{
	// Fields
	internal Nullable<NullValueHandling> _nullValueHandling; // 0x10
	internal Nullable<DefaultValueHandling> _defaultValueHandling; // 0x18
	internal Nullable<ReferenceLoopHandling> _referenceLoopHandling; // 0x20
	internal Nullable<ObjectCreationHandling> _objectCreationHandling; // 0x28
	internal Nullable<TypeNameHandling> _typeNameHandling; // 0x30
	internal Nullable<bool> _isReference; // 0x38
	internal Nullable<int> _order; // 0x3C
	internal Nullable<Required> _required; // 0x44
	internal Nullable<bool> _itemIsReference; // 0x4C
	internal Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling; // 0x50
	internal Nullable<TypeNameHandling> _itemTypeNameHandling; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE15A60 Offset: 0xE15A60 VA: 0xE15A60
	private Type <ItemConverterType>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE15A70 Offset: 0xE15A70 VA: 0xE15A70
	[NullableAttribute] // RVA: 0xE15A70 Offset: 0xE15A70 VA: 0xE15A70
	private object[] <ItemConverterParameters>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE15AEC Offset: 0xE15AEC VA: 0xE15AEC
	private Type <NamingStrategyType>k__BackingField; // 0x70
	[NullableAttribute] // RVA: 0xE15AFC Offset: 0xE15AFC VA: 0xE15AFC
	[CompilerGeneratedAttribute] // RVA: 0xE15AFC Offset: 0xE15AFC VA: 0xE15AFC
	private object[] <NamingStrategyParameters>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE15B78 Offset: 0xE15B78 VA: 0xE15B78
	private string <PropertyName>k__BackingField; // 0x80

	// Properties
	public Type ItemConverterType { get; }
	[NullableAttribute] // RVA: 0xE21634 Offset: 0xE21634 VA: 0xE21634
	public object[] ItemConverterParameters { get; }
	public Type NamingStrategyType { get; }
	[NullableAttribute] // RVA: 0xE216A0 Offset: 0xE216A0 VA: 0xE216A0
	public object[] NamingStrategyParameters { get; }
	public NullValueHandling NullValueHandling { set; }
	public Required Required { set; }
	public string PropertyName { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1A5D8 Offset: 0xE1A5D8 VA: 0xE1A5D8
	// RVA: 0x1A56400 Offset: 0x1A56400 VA: 0x1A56400
	public Type get_ItemConverterType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A5E8 Offset: 0xE1A5E8 VA: 0xE1A5E8
	// RVA: 0x1A56408 Offset: 0x1A56408 VA: 0x1A56408
	public object[] get_ItemConverterParameters() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A5F8 Offset: 0xE1A5F8 VA: 0xE1A5F8
	// RVA: 0x1A56410 Offset: 0x1A56410 VA: 0x1A56410
	public Type get_NamingStrategyType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A608 Offset: 0xE1A608 VA: 0xE1A608
	// RVA: 0x1A56418 Offset: 0x1A56418 VA: 0x1A56418
	public object[] get_NamingStrategyParameters() { }

	// RVA: 0x1A56420 Offset: 0x1A56420 VA: 0x1A56420
	public void set_NullValueHandling(NullValueHandling value) { }

	// RVA: 0x1A56490 Offset: 0x1A56490 VA: 0x1A56490
	public void set_Required(Required value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A618 Offset: 0xE1A618 VA: 0xE1A618
	// RVA: 0x1A56500 Offset: 0x1A56500 VA: 0x1A56500
	public string get_PropertyName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A628 Offset: 0xE1A628 VA: 0xE1A628
	// RVA: 0x1A56508 Offset: 0x1A56508 VA: 0x1A56508
	public void set_PropertyName(string value) { }

	// RVA: 0x1A56510 Offset: 0x1A56510 VA: 0x1A56510
	public void .ctor() { }

	[NullableContextAttribute] // RVA: 0xE1A638 Offset: 0xE1A638 VA: 0xE1A638
	// RVA: 0x1A56518 Offset: 0x1A56518 VA: 0x1A56518
	public void .ctor(string propertyName) { }
}

// Namespace: Newtonsoft.Json
[NullableContextAttribute] // RVA: 0xE12F2C Offset: 0xE12F2C VA: 0xE12F2C
[NullableAttribute] // RVA: 0xE12F2C Offset: 0xE12F2C VA: 0xE12F2C
