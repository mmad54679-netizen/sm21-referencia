// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383735-384067

public class JsonProperty // TypeDefIndex: 6907
{
	// Fields
	internal Nullable<Required> _required; // 0x10
	internal bool _hasExplicitDefaultValue; // 0x18
	private object _defaultValue; // 0x20
	private bool _hasGeneratedDefaultValue; // 0x28
	private string _propertyName; // 0x30
	internal bool _skipPropertyNameEscape; // 0x38
	private Type _propertyType; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE18508 Offset: 0xE18508 VA: 0xE18508
	private JsonContract <PropertyContract>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE18518 Offset: 0xE18518 VA: 0xE18518
	private Type <DeclaringType>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE18528 Offset: 0xE18528 VA: 0xE18528
	private Nullable<int> <Order>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE18538 Offset: 0xE18538 VA: 0xE18538
	private string <UnderlyingName>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE18548 Offset: 0xE18548 VA: 0xE18548
	private IValueProvider <ValueProvider>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE18558 Offset: 0xE18558 VA: 0xE18558
	private IAttributeProvider <AttributeProvider>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE18568 Offset: 0xE18568 VA: 0xE18568
	private JsonConverter <Converter>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE18578 Offset: 0xE18578 VA: 0xE18578
	private bool <Ignored>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE18588 Offset: 0xE18588 VA: 0xE18588
	private bool <Readable>k__BackingField; // 0x81
	[CompilerGeneratedAttribute] // RVA: 0xE18598 Offset: 0xE18598 VA: 0xE18598
	private bool <Writable>k__BackingField; // 0x82
	[CompilerGeneratedAttribute] // RVA: 0xE185A8 Offset: 0xE185A8 VA: 0xE185A8
	private bool <HasMemberAttribute>k__BackingField; // 0x83
	[CompilerGeneratedAttribute] // RVA: 0xE185B8 Offset: 0xE185B8 VA: 0xE185B8
	private Nullable<bool> <IsReference>k__BackingField; // 0x84
	[CompilerGeneratedAttribute] // RVA: 0xE185C8 Offset: 0xE185C8 VA: 0xE185C8
	private Nullable<NullValueHandling> <NullValueHandling>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE185D8 Offset: 0xE185D8 VA: 0xE185D8
	private Nullable<DefaultValueHandling> <DefaultValueHandling>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE185E8 Offset: 0xE185E8 VA: 0xE185E8
	private Nullable<ReferenceLoopHandling> <ReferenceLoopHandling>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE185F8 Offset: 0xE185F8 VA: 0xE185F8
	private Nullable<ObjectCreationHandling> <ObjectCreationHandling>k__BackingField; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE18608 Offset: 0xE18608 VA: 0xE18608
	private Nullable<TypeNameHandling> <TypeNameHandling>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE18618 Offset: 0xE18618 VA: 0xE18618
	[NullableAttribute] // RVA: 0xE18618 Offset: 0xE18618 VA: 0xE18618
	private Predicate<object> <ShouldSerialize>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE18694 Offset: 0xE18694 VA: 0xE18694
	[NullableAttribute] // RVA: 0xE18694 Offset: 0xE18694 VA: 0xE18694
	private Predicate<object> <ShouldDeserialize>k__BackingField; // 0xB8
	[CompilerGeneratedAttribute] // RVA: 0xE18710 Offset: 0xE18710 VA: 0xE18710
	[NullableAttribute] // RVA: 0xE18710 Offset: 0xE18710 VA: 0xE18710
	private Predicate<object> <GetIsSpecified>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE1878C Offset: 0xE1878C VA: 0xE1878C
	[NullableAttribute] // RVA: 0xE1878C Offset: 0xE1878C VA: 0xE1878C
	private Action<object, object> <SetIsSpecified>k__BackingField; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE18810 Offset: 0xE18810 VA: 0xE18810
	private JsonConverter <ItemConverter>k__BackingField; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE18820 Offset: 0xE18820 VA: 0xE18820
	private Nullable<bool> <ItemIsReference>k__BackingField; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE18830 Offset: 0xE18830 VA: 0xE18830
	private Nullable<TypeNameHandling> <ItemTypeNameHandling>k__BackingField; // 0xDC
	[CompilerGeneratedAttribute] // RVA: 0xE18840 Offset: 0xE18840 VA: 0xE18840
	private Nullable<ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField; // 0xE4

	// Properties
	internal JsonContract PropertyContract { get; set; }
	public string PropertyName { get; set; }
	public Type DeclaringType { get; set; }
	public Nullable<int> Order { get; set; }
	public string UnderlyingName { get; set; }
	public IValueProvider ValueProvider { get; set; }
	public IAttributeProvider AttributeProvider { set; }
	public Type PropertyType { get; set; }
	public JsonConverter Converter { get; set; }
	public bool Ignored { get; set; }
	public bool Readable { get; set; }
	public bool Writable { get; set; }
	public bool HasMemberAttribute { get; set; }
	public object DefaultValue { get; set; }
	public Required Required { get; }
	public Nullable<bool> IsReference { get; set; }
	public Nullable<NullValueHandling> NullValueHandling { get; set; }
	public Nullable<DefaultValueHandling> DefaultValueHandling { get; set; }
	public Nullable<ReferenceLoopHandling> ReferenceLoopHandling { get; set; }
	public Nullable<ObjectCreationHandling> ObjectCreationHandling { get; set; }
	public Nullable<TypeNameHandling> TypeNameHandling { get; set; }
	[NullableAttribute] // RVA: 0xE221B8 Offset: 0xE221B8 VA: 0xE221B8
	public Predicate<object> ShouldSerialize { get; set; }
	[NullableAttribute] // RVA: 0xE22224 Offset: 0xE22224 VA: 0xE22224
	public Predicate<object> ShouldDeserialize { get; }
	[NullableAttribute] // RVA: 0xE22290 Offset: 0xE22290 VA: 0xE22290
	public Predicate<object> GetIsSpecified { get; set; }
	[NullableAttribute] // RVA: 0xE222FC Offset: 0xE222FC VA: 0xE222FC
	public Action<object, object> SetIsSpecified { get; set; }
	public JsonConverter ItemConverter { get; set; }
	public Nullable<bool> ItemIsReference { get; set; }
	public Nullable<TypeNameHandling> ItemTypeNameHandling { get; set; }
	public Nullable<ReferenceLoopHandling> ItemReferenceLoopHandling { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1BC94 Offset: 0xE1BC94 VA: 0xE1BC94
	// RVA: 0x1E2D1D0 Offset: 0x1E2D1D0 VA: 0x1E2D1D0
	internal JsonContract get_PropertyContract() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BCA4 Offset: 0xE1BCA4 VA: 0xE1BCA4
	// RVA: 0x1E2D1D8 Offset: 0x1E2D1D8 VA: 0x1E2D1D8
	internal void set_PropertyContract(JsonContract value) { }

	// RVA: 0x1E2D1E0 Offset: 0x1E2D1E0 VA: 0x1E2D1E0
	public string get_PropertyName() { }

	// RVA: 0x1E2D1E8 Offset: 0x1E2D1E8 VA: 0x1E2D1E8
	public void set_PropertyName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BCB4 Offset: 0xE1BCB4 VA: 0xE1BCB4
	// RVA: 0x1E2D27C Offset: 0x1E2D27C VA: 0x1E2D27C
	public Type get_DeclaringType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BCC4 Offset: 0xE1BCC4 VA: 0xE1BCC4
	// RVA: 0x1E2D284 Offset: 0x1E2D284 VA: 0x1E2D284
	public void set_DeclaringType(Type value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BCD4 Offset: 0xE1BCD4 VA: 0xE1BCD4
	// RVA: 0x1E2D28C Offset: 0x1E2D28C VA: 0x1E2D28C
	public Nullable<int> get_Order() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BCE4 Offset: 0xE1BCE4 VA: 0xE1BCE4
	// RVA: 0x1E2D294 Offset: 0x1E2D294 VA: 0x1E2D294
	public void set_Order(Nullable<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BCF4 Offset: 0xE1BCF4 VA: 0xE1BCF4
	// RVA: 0x1E2D29C Offset: 0x1E2D29C VA: 0x1E2D29C
	public string get_UnderlyingName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD04 Offset: 0xE1BD04 VA: 0xE1BD04
	// RVA: 0x1E2D2A4 Offset: 0x1E2D2A4 VA: 0x1E2D2A4
	public void set_UnderlyingName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD14 Offset: 0xE1BD14 VA: 0xE1BD14
	// RVA: 0x1E2D2AC Offset: 0x1E2D2AC VA: 0x1E2D2AC
	public IValueProvider get_ValueProvider() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD24 Offset: 0xE1BD24 VA: 0xE1BD24
	// RVA: 0x1E2D2B4 Offset: 0x1E2D2B4 VA: 0x1E2D2B4
	public void set_ValueProvider(IValueProvider value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD34 Offset: 0xE1BD34 VA: 0xE1BD34
	// RVA: 0x1E2D2BC Offset: 0x1E2D2BC VA: 0x1E2D2BC
	public void set_AttributeProvider(IAttributeProvider value) { }

	// RVA: 0x1E2D2C4 Offset: 0x1E2D2C4 VA: 0x1E2D2C4
	public Type get_PropertyType() { }

	// RVA: 0x1E2D2CC Offset: 0x1E2D2CC VA: 0x1E2D2CC
	public void set_PropertyType(Type value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD44 Offset: 0xE1BD44 VA: 0xE1BD44
	// RVA: 0x1E2D358 Offset: 0x1E2D358 VA: 0x1E2D358
	public JsonConverter get_Converter() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD54 Offset: 0xE1BD54 VA: 0xE1BD54
	// RVA: 0x1E2D360 Offset: 0x1E2D360 VA: 0x1E2D360
	public void set_Converter(JsonConverter value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD64 Offset: 0xE1BD64 VA: 0xE1BD64
	// RVA: 0x1E2D368 Offset: 0x1E2D368 VA: 0x1E2D368
	public bool get_Ignored() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD74 Offset: 0xE1BD74 VA: 0xE1BD74
	// RVA: 0x1E2D370 Offset: 0x1E2D370 VA: 0x1E2D370
	public void set_Ignored(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD84 Offset: 0xE1BD84 VA: 0xE1BD84
	// RVA: 0x1E2D37C Offset: 0x1E2D37C VA: 0x1E2D37C
	public bool get_Readable() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BD94 Offset: 0xE1BD94 VA: 0xE1BD94
	// RVA: 0x1E2D384 Offset: 0x1E2D384 VA: 0x1E2D384
	public void set_Readable(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BDA4 Offset: 0xE1BDA4 VA: 0xE1BDA4
	// RVA: 0x1E2D390 Offset: 0x1E2D390 VA: 0x1E2D390
	public bool get_Writable() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BDB4 Offset: 0xE1BDB4 VA: 0xE1BDB4
	// RVA: 0x1E2D398 Offset: 0x1E2D398 VA: 0x1E2D398
	public void set_Writable(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BDC4 Offset: 0xE1BDC4 VA: 0xE1BDC4
	// RVA: 0x1E2D3A4 Offset: 0x1E2D3A4 VA: 0x1E2D3A4
	public bool get_HasMemberAttribute() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BDD4 Offset: 0xE1BDD4 VA: 0xE1BDD4
	// RVA: 0x1E2D3AC Offset: 0x1E2D3AC VA: 0x1E2D3AC
	public void set_HasMemberAttribute(bool value) { }

	// RVA: 0x1E2D3B8 Offset: 0x1E2D3B8 VA: 0x1E2D3B8
	public object get_DefaultValue() { }

	// RVA: 0x1E2D3D0 Offset: 0x1E2D3D0 VA: 0x1E2D3D0
	public void set_DefaultValue(object value) { }

	// RVA: 0x1E2D3E0 Offset: 0x1E2D3E0 VA: 0x1E2D3E0
	internal object GetResolvedDefaultValue() { }

	// RVA: 0x1E2CB50 Offset: 0x1E2CB50 VA: 0x1E2CB50
	public Required get_Required() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BDE4 Offset: 0xE1BDE4 VA: 0xE1BDE4
	// RVA: 0x1E2D4B0 Offset: 0x1E2D4B0 VA: 0x1E2D4B0
	public Nullable<bool> get_IsReference() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BDF4 Offset: 0xE1BDF4 VA: 0xE1BDF4
	// RVA: 0x1E2D4B8 Offset: 0x1E2D4B8 VA: 0x1E2D4B8
	public void set_IsReference(Nullable<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE04 Offset: 0xE1BE04 VA: 0xE1BE04
	// RVA: 0x1E2D4C0 Offset: 0x1E2D4C0 VA: 0x1E2D4C0
	public Nullable<NullValueHandling> get_NullValueHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE14 Offset: 0xE1BE14 VA: 0xE1BE14
	// RVA: 0x1E2D4C8 Offset: 0x1E2D4C8 VA: 0x1E2D4C8
	public void set_NullValueHandling(Nullable<NullValueHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE24 Offset: 0xE1BE24 VA: 0xE1BE24
	// RVA: 0x1E2D4D0 Offset: 0x1E2D4D0 VA: 0x1E2D4D0
	public Nullable<DefaultValueHandling> get_DefaultValueHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE34 Offset: 0xE1BE34 VA: 0xE1BE34
	// RVA: 0x1E2D4D8 Offset: 0x1E2D4D8 VA: 0x1E2D4D8
	public void set_DefaultValueHandling(Nullable<DefaultValueHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE44 Offset: 0xE1BE44 VA: 0xE1BE44
	// RVA: 0x1E2D4E0 Offset: 0x1E2D4E0 VA: 0x1E2D4E0
	public Nullable<ReferenceLoopHandling> get_ReferenceLoopHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE54 Offset: 0xE1BE54 VA: 0xE1BE54
	// RVA: 0x1E2D4E8 Offset: 0x1E2D4E8 VA: 0x1E2D4E8
	public void set_ReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE64 Offset: 0xE1BE64 VA: 0xE1BE64
	// RVA: 0x1E2D4F0 Offset: 0x1E2D4F0 VA: 0x1E2D4F0
	public Nullable<ObjectCreationHandling> get_ObjectCreationHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE74 Offset: 0xE1BE74 VA: 0xE1BE74
	// RVA: 0x1E2D4F8 Offset: 0x1E2D4F8 VA: 0x1E2D4F8
	public void set_ObjectCreationHandling(Nullable<ObjectCreationHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE84 Offset: 0xE1BE84 VA: 0xE1BE84
	// RVA: 0x1E2D500 Offset: 0x1E2D500 VA: 0x1E2D500
	public Nullable<TypeNameHandling> get_TypeNameHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BE94 Offset: 0xE1BE94 VA: 0xE1BE94
	// RVA: 0x1E2D508 Offset: 0x1E2D508 VA: 0x1E2D508
	public void set_TypeNameHandling(Nullable<TypeNameHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BEA4 Offset: 0xE1BEA4 VA: 0xE1BEA4
	// RVA: 0x1E2D510 Offset: 0x1E2D510 VA: 0x1E2D510
	public Predicate<object> get_ShouldSerialize() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BEB4 Offset: 0xE1BEB4 VA: 0xE1BEB4
	// RVA: 0x1E2D518 Offset: 0x1E2D518 VA: 0x1E2D518
	public void set_ShouldSerialize(Predicate<object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BEC4 Offset: 0xE1BEC4 VA: 0xE1BEC4
	// RVA: 0x1E2D520 Offset: 0x1E2D520 VA: 0x1E2D520
	public Predicate<object> get_ShouldDeserialize() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BED4 Offset: 0xE1BED4 VA: 0xE1BED4
	// RVA: 0x1E2D528 Offset: 0x1E2D528 VA: 0x1E2D528
	public Predicate<object> get_GetIsSpecified() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BEE4 Offset: 0xE1BEE4 VA: 0xE1BEE4
	// RVA: 0x1E2D530 Offset: 0x1E2D530 VA: 0x1E2D530
	public void set_GetIsSpecified(Predicate<object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BEF4 Offset: 0xE1BEF4 VA: 0xE1BEF4
	// RVA: 0x1E2D538 Offset: 0x1E2D538 VA: 0x1E2D538
	public Action<object, object> get_SetIsSpecified() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF04 Offset: 0xE1BF04 VA: 0xE1BF04
	// RVA: 0x1E2D540 Offset: 0x1E2D540 VA: 0x1E2D540
	public void set_SetIsSpecified(Action<object, object> value) { }

	[NullableContextAttribute] // RVA: 0xE1BF14 Offset: 0xE1BF14 VA: 0xE1BF14
	// RVA: 0x1E2D548 Offset: 0x1E2D548 VA: 0x1E2D548 Slot: 3
	public override string ToString() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF28 Offset: 0xE1BF28 VA: 0xE1BF28
	// RVA: 0x1E2D5A4 Offset: 0x1E2D5A4 VA: 0x1E2D5A4
	public JsonConverter get_ItemConverter() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF38 Offset: 0xE1BF38 VA: 0xE1BF38
	// RVA: 0x1E2D5AC Offset: 0x1E2D5AC VA: 0x1E2D5AC
	public void set_ItemConverter(JsonConverter value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF48 Offset: 0xE1BF48 VA: 0xE1BF48
	// RVA: 0x1E2D5B4 Offset: 0x1E2D5B4 VA: 0x1E2D5B4
	public Nullable<bool> get_ItemIsReference() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF58 Offset: 0xE1BF58 VA: 0xE1BF58
	// RVA: 0x1E2D5BC Offset: 0x1E2D5BC VA: 0x1E2D5BC
	public void set_ItemIsReference(Nullable<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF68 Offset: 0xE1BF68 VA: 0xE1BF68
	// RVA: 0x1E2D5C4 Offset: 0x1E2D5C4 VA: 0x1E2D5C4
	public Nullable<TypeNameHandling> get_ItemTypeNameHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF78 Offset: 0xE1BF78 VA: 0xE1BF78
	// RVA: 0x1E2D5CC Offset: 0x1E2D5CC VA: 0x1E2D5CC
	public void set_ItemTypeNameHandling(Nullable<TypeNameHandling> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF88 Offset: 0xE1BF88 VA: 0xE1BF88
	// RVA: 0x1E2D5D4 Offset: 0x1E2D5D4 VA: 0x1E2D5D4
	public Nullable<ReferenceLoopHandling> get_ItemReferenceLoopHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BF98 Offset: 0xE1BF98 VA: 0xE1BF98
	// RVA: 0x1E2D5DC Offset: 0x1E2D5DC VA: 0x1E2D5DC
	public void set_ItemReferenceLoopHandling(Nullable<ReferenceLoopHandling> value) { }

	[NullableContextAttribute] // RVA: 0xE1BFA8 Offset: 0xE1BFA8 VA: 0xE1BFA8
	// RVA: 0x1E2D5E4 Offset: 0x1E2D5E4 VA: 0x1E2D5E4
	internal void WritePropertyName(JsonWriter writer) { }

	// RVA: 0x1E2D62C Offset: 0x1E2D62C VA: 0x1E2D62C
	public void .ctor() { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableAttribute] // RVA: 0xE14310 Offset: 0xE14310 VA: 0xE14310
[NullableContextAttribute] // RVA: 0xE14310 Offset: 0xE14310 VA: 0xE14310
