// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383307-383414

public class JsonDictionaryContract : JsonContainerContract // TypeDefIndex: 6900
{
	// Fields
	[NullableAttribute] // RVA: 0xE17ED8 Offset: 0xE17ED8 VA: 0xE17ED8
	[CompilerGeneratedAttribute] // RVA: 0xE17ED8 Offset: 0xE17ED8 VA: 0xE17ED8
	private Func<string, string> <DictionaryKeyResolver>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE17F5C Offset: 0xE17F5C VA: 0xE17F5C
	private readonly Type <DictionaryKeyType>k__BackingField; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE17F6C Offset: 0xE17F6C VA: 0xE17F6C
	private readonly Type <DictionaryValueType>k__BackingField; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE17F7C Offset: 0xE17F7C VA: 0xE17F7C
	private JsonContract <KeyContract>k__BackingField; // 0xD8
	private readonly Type _genericCollectionDefinitionType; // 0xE0
	private Type _genericWrapperType; // 0xE8
	[NullableAttribute] // RVA: 0xE17F8C Offset: 0xE17F8C VA: 0xE17F8C
	private ObjectConstructor<object> _genericWrapperCreator; // 0xF0
	[NullableAttribute] // RVA: 0xE17FF8 Offset: 0xE17FF8 VA: 0xE17FF8
	private Func<object> _genericTemporaryDictionaryCreator; // 0xF8
	[CompilerGeneratedAttribute] // RVA: 0xE18064 Offset: 0xE18064 VA: 0xE18064
	private readonly bool <ShouldCreateWrapper>k__BackingField; // 0x100
	private readonly ConstructorInfo _parameterizedConstructor; // 0x108
	[NullableAttribute] // RVA: 0xE18074 Offset: 0xE18074 VA: 0xE18074
	private ObjectConstructor<object> _overrideCreator; // 0x110
	[NullableAttribute] // RVA: 0xE180E0 Offset: 0xE180E0 VA: 0xE180E0
	private ObjectConstructor<object> _parameterizedCreator; // 0x118
	[CompilerGeneratedAttribute] // RVA: 0xE1814C Offset: 0xE1814C VA: 0xE1814C
	private bool <HasParameterizedCreator>k__BackingField; // 0x120

	// Properties
	[NullableAttribute] // RVA: 0xE21E18 Offset: 0xE21E18 VA: 0xE21E18
	public Func<string, string> DictionaryKeyResolver { get; set; }
	public Type DictionaryKeyType { get; }
	public Type DictionaryValueType { get; }
	internal JsonContract KeyContract { get; set; }
	internal bool ShouldCreateWrapper { get; }
	[NullableAttribute] // RVA: 0xE21E8C Offset: 0xE21E8C VA: 0xE21E8C
	internal ObjectConstructor<object> ParameterizedCreator { get; }
	[NullableAttribute] // RVA: 0xE21EF8 Offset: 0xE21EF8 VA: 0xE21EF8
	public ObjectConstructor<object> OverrideCreator { get; set; }
	public bool HasParameterizedCreator { get; set; }
	internal bool HasParameterizedCreatorInternal { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1B9D8 Offset: 0xE1B9D8 VA: 0xE1B9D8
	// RVA: 0x1E2A998 Offset: 0x1E2A998 VA: 0x1E2A998
	public Func<string, string> get_DictionaryKeyResolver() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B9E8 Offset: 0xE1B9E8 VA: 0xE1B9E8
	// RVA: 0x1E2A9A0 Offset: 0x1E2A9A0 VA: 0x1E2A9A0
	public void set_DictionaryKeyResolver(Func<string, string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B9F8 Offset: 0xE1B9F8 VA: 0xE1B9F8
	// RVA: 0x1E2A9A8 Offset: 0x1E2A9A8 VA: 0x1E2A9A8
	public Type get_DictionaryKeyType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BA08 Offset: 0xE1BA08 VA: 0xE1BA08
	// RVA: 0x1E2A9B0 Offset: 0x1E2A9B0 VA: 0x1E2A9B0
	public Type get_DictionaryValueType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BA18 Offset: 0xE1BA18 VA: 0xE1BA18
	// RVA: 0x1E2A9B8 Offset: 0x1E2A9B8 VA: 0x1E2A9B8
	internal JsonContract get_KeyContract() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BA28 Offset: 0xE1BA28 VA: 0xE1BA28
	// RVA: 0x1E2A9C0 Offset: 0x1E2A9C0 VA: 0x1E2A9C0
	internal void set_KeyContract(JsonContract value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BA38 Offset: 0xE1BA38 VA: 0xE1BA38
	// RVA: 0x1E2A9C8 Offset: 0x1E2A9C8 VA: 0x1E2A9C8
	internal bool get_ShouldCreateWrapper() { }

	// RVA: 0x1E2A9D0 Offset: 0x1E2A9D0 VA: 0x1E2A9D0
	internal ObjectConstructor<object> get_ParameterizedCreator() { }

	// RVA: 0x1E2AB3C Offset: 0x1E2AB3C VA: 0x1E2AB3C
	public ObjectConstructor<object> get_OverrideCreator() { }

	// RVA: 0x1E2AB44 Offset: 0x1E2AB44 VA: 0x1E2AB44
	public void set_OverrideCreator(ObjectConstructor<object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BA48 Offset: 0xE1BA48 VA: 0xE1BA48
	// RVA: 0x1E2AB4C Offset: 0x1E2AB4C VA: 0x1E2AB4C
	public bool get_HasParameterizedCreator() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BA58 Offset: 0xE1BA58 VA: 0xE1BA58
	// RVA: 0x1E2AB54 Offset: 0x1E2AB54 VA: 0x1E2AB54
	public void set_HasParameterizedCreator(bool value) { }

	// RVA: 0x1E2AB60 Offset: 0x1E2AB60 VA: 0x1E2AB60
	internal bool get_HasParameterizedCreatorInternal() { }

	[NullableContextAttribute] // RVA: 0xE1BA68 Offset: 0xE1BA68 VA: 0xE1BA68
	// RVA: 0x1E2ABF0 Offset: 0x1E2ABF0 VA: 0x1E2ABF0
	public void .ctor(Type underlyingType) { }

	[NullableContextAttribute] // RVA: 0xE1BA7C Offset: 0xE1BA7C VA: 0xE1BA7C
	// RVA: 0x1E2B5E8 Offset: 0x1E2B5E8 VA: 0x1E2B5E8
	internal IWrappedDictionary CreateWrapper(object dictionary) { }

	[NullableContextAttribute] // RVA: 0xE1BA90 Offset: 0xE1BA90 VA: 0xE1BA90
	// RVA: 0x1E2B854 Offset: 0x1E2B854 VA: 0x1E2B854
	internal IDictionary CreateTemporaryDictionary() { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE141D0 Offset: 0xE141D0 VA: 0xE141D0
[NullableAttribute] // RVA: 0xE141D0 Offset: 0xE141D0 VA: 0xE141D0
