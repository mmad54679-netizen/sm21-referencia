// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 382847-382952

public class JsonArrayContract : JsonContainerContract // TypeDefIndex: 6890
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE17920 Offset: 0xE17920 VA: 0xE17920
	private readonly Type <CollectionItemType>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE17930 Offset: 0xE17930 VA: 0xE17930
	private readonly bool <IsMultidimensionalArray>k__BackingField; // 0xC8
	private readonly Type _genericCollectionDefinitionType; // 0xD0
	private Type _genericWrapperType; // 0xD8
	[NullableAttribute] // RVA: 0xE17940 Offset: 0xE17940 VA: 0xE17940
	private ObjectConstructor<object> _genericWrapperCreator; // 0xE0
	[NullableAttribute] // RVA: 0xE179AC Offset: 0xE179AC VA: 0xE179AC
	private Func<object> _genericTemporaryCollectionCreator; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xE17A18 Offset: 0xE17A18 VA: 0xE17A18
	private readonly bool <IsArray>k__BackingField; // 0xF0
	[CompilerGeneratedAttribute] // RVA: 0xE17A28 Offset: 0xE17A28 VA: 0xE17A28
	private readonly bool <ShouldCreateWrapper>k__BackingField; // 0xF1
	[CompilerGeneratedAttribute] // RVA: 0xE17A38 Offset: 0xE17A38 VA: 0xE17A38
	private bool <CanDeserialize>k__BackingField; // 0xF2
	private readonly ConstructorInfo _parameterizedConstructor; // 0xF8
	[NullableAttribute] // RVA: 0xE17A48 Offset: 0xE17A48 VA: 0xE17A48
	private ObjectConstructor<object> _parameterizedCreator; // 0x100
	[NullableAttribute] // RVA: 0xE17AB4 Offset: 0xE17AB4 VA: 0xE17AB4
	private ObjectConstructor<object> _overrideCreator; // 0x108
	[CompilerGeneratedAttribute] // RVA: 0xE17B20 Offset: 0xE17B20 VA: 0xE17B20
	private bool <HasParameterizedCreator>k__BackingField; // 0x110

	// Properties
	public Type CollectionItemType { get; }
	public bool IsMultidimensionalArray { get; }
	internal bool IsArray { get; }
	internal bool ShouldCreateWrapper { get; }
	internal bool CanDeserialize { get; set; }
	[NullableAttribute] // RVA: 0xE21CAC Offset: 0xE21CAC VA: 0xE21CAC
	internal ObjectConstructor<object> ParameterizedCreator { get; }
	[NullableAttribute] // RVA: 0xE21D18 Offset: 0xE21D18 VA: 0xE21D18
	public ObjectConstructor<object> OverrideCreator { get; set; }
	public bool HasParameterizedCreator { get; set; }
	internal bool HasParameterizedCreatorInternal { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1B6C4 Offset: 0xE1B6C4 VA: 0xE1B6C4
	// RVA: 0x1ADBE24 Offset: 0x1ADBE24 VA: 0x1ADBE24
	public Type get_CollectionItemType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B6D4 Offset: 0xE1B6D4 VA: 0xE1B6D4
	// RVA: 0x1ADBE2C Offset: 0x1ADBE2C VA: 0x1ADBE2C
	public bool get_IsMultidimensionalArray() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B6E4 Offset: 0xE1B6E4 VA: 0xE1B6E4
	// RVA: 0x1ADBE34 Offset: 0x1ADBE34 VA: 0x1ADBE34
	internal bool get_IsArray() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B6F4 Offset: 0xE1B6F4 VA: 0xE1B6F4
	// RVA: 0x1ADBE3C Offset: 0x1ADBE3C VA: 0x1ADBE3C
	internal bool get_ShouldCreateWrapper() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B704 Offset: 0xE1B704 VA: 0xE1B704
	// RVA: 0x1ADBE44 Offset: 0x1ADBE44 VA: 0x1ADBE44
	internal bool get_CanDeserialize() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B714 Offset: 0xE1B714 VA: 0xE1B714
	// RVA: 0x1ADBE4C Offset: 0x1ADBE4C VA: 0x1ADBE4C
	private void set_CanDeserialize(bool value) { }

	// RVA: 0x1ADBE58 Offset: 0x1ADBE58 VA: 0x1ADBE58
	internal ObjectConstructor<object> get_ParameterizedCreator() { }

	// RVA: 0x1ADBF24 Offset: 0x1ADBF24 VA: 0x1ADBF24
	public ObjectConstructor<object> get_OverrideCreator() { }

	// RVA: 0x1AD7EA0 Offset: 0x1AD7EA0 VA: 0x1AD7EA0
	public void set_OverrideCreator(ObjectConstructor<object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B724 Offset: 0xE1B724 VA: 0xE1B724
	// RVA: 0x1ADBF2C Offset: 0x1ADBF2C VA: 0x1ADBF2C
	public bool get_HasParameterizedCreator() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B734 Offset: 0xE1B734 VA: 0xE1B734
	// RVA: 0x1ADBF34 Offset: 0x1ADBF34 VA: 0x1ADBF34
	public void set_HasParameterizedCreator(bool value) { }

	// RVA: 0x1ADBF40 Offset: 0x1ADBF40 VA: 0x1ADBF40
	internal bool get_HasParameterizedCreatorInternal() { }

	[NullableContextAttribute] // RVA: 0xE1B744 Offset: 0xE1B744 VA: 0xE1B744
	// RVA: 0x1AD7050 Offset: 0x1AD7050 VA: 0x1AD7050
	public void .ctor(Type underlyingType) { }

	[NullableContextAttribute] // RVA: 0xE1B758 Offset: 0xE1B758 VA: 0xE1B758
	// RVA: 0x1ADC20C Offset: 0x1ADC20C VA: 0x1ADC20C
	internal IWrappedCollection CreateWrapper(object list) { }

	[NullableContextAttribute] // RVA: 0xE1B76C Offset: 0xE1B76C VA: 0xE1B76C
	// RVA: 0x1ADC5A8 Offset: 0x1ADC5A8 VA: 0x1ADC5A8
	internal IList CreateTemporaryCollection() { }

	[NullableContextAttribute] // RVA: 0xE1B780 Offset: 0xE1B780 VA: 0xE1B780
	// RVA: 0x1ADC0E8 Offset: 0x1ADC0E8 VA: 0x1ADC0E8
	private void StoreFSharpListCreatorIfNecessary(Type underlyingType) { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE140F0 Offset: 0xE140F0 VA: 0xE140F0
[NullableAttribute] // RVA: 0xE140F0 Offset: 0xE140F0 VA: 0xE140F0
