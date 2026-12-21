// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383118-383271

public abstract class JsonContract // TypeDefIndex: 6897
{
	// Fields
	internal bool IsNullable; // 0x10
	internal bool IsConvertable; // 0x11
	internal bool IsEnum; // 0x12
	internal Type NonNullableUnderlyingType; // 0x18
	internal ReadType InternalReadType; // 0x20
	internal JsonContractType ContractType; // 0x24
	internal bool IsReadOnlyOrFixedSize; // 0x28
	internal bool IsSealed; // 0x29
	internal bool IsInstantiable; // 0x2A
	[NullableAttribute] // RVA: 0xE17B70 Offset: 0xE17B70 VA: 0xE17B70
	private List<SerializationCallback> _onDeserializedCallbacks; // 0x30
	[NullableAttribute] // RVA: 0xE17BDC Offset: 0xE17BDC VA: 0xE17BDC
	private List<SerializationCallback> _onDeserializingCallbacks; // 0x38
	[NullableAttribute] // RVA: 0xE17C48 Offset: 0xE17C48 VA: 0xE17C48
	private List<SerializationCallback> _onSerializedCallbacks; // 0x40
	[NullableAttribute] // RVA: 0xE17CB4 Offset: 0xE17CB4 VA: 0xE17CB4
	private List<SerializationCallback> _onSerializingCallbacks; // 0x48
	[NullableAttribute] // RVA: 0xE17D20 Offset: 0xE17D20 VA: 0xE17D20
	private List<SerializationErrorCallback> _onErrorCallbacks; // 0x50
	private Type _createdType; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE17D8C Offset: 0xE17D8C VA: 0xE17D8C
	private readonly Type <UnderlyingType>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE17D9C Offset: 0xE17D9C VA: 0xE17D9C
	private Nullable<bool> <IsReference>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE17DAC Offset: 0xE17DAC VA: 0xE17DAC
	[NullableAttribute] // RVA: 0xE17DAC Offset: 0xE17DAC VA: 0xE17DAC
	private JsonConverter <Converter>k__BackingField; // 0x70
	[NullableAttribute] // RVA: 0xE17DE8 Offset: 0xE17DE8 VA: 0xE17DE8
	[CompilerGeneratedAttribute] // RVA: 0xE17DE8 Offset: 0xE17DE8 VA: 0xE17DE8
	private JsonConverter <InternalConverter>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE17E24 Offset: 0xE17E24 VA: 0xE17E24
	[NullableAttribute] // RVA: 0xE17E24 Offset: 0xE17E24 VA: 0xE17E24
	private Func<object> <DefaultCreator>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE17EA0 Offset: 0xE17EA0 VA: 0xE17EA0
	private bool <DefaultCreatorNonPublic>k__BackingField; // 0x88

	// Properties
	public Type UnderlyingType { get; }
	public Type CreatedType { get; set; }
	public Nullable<bool> IsReference { get; set; }
	[NullableAttribute] // RVA: 0xE21D84 Offset: 0xE21D84 VA: 0xE21D84
	public JsonConverter Converter { get; set; }
	[NullableAttribute] // RVA: 0xE21D98 Offset: 0xE21D98 VA: 0xE21D98
	public JsonConverter InternalConverter { get; set; }
	public IList<SerializationCallback> OnDeserializedCallbacks { get; }
	public IList<SerializationCallback> OnDeserializingCallbacks { get; }
	public IList<SerializationCallback> OnSerializedCallbacks { get; }
	public IList<SerializationCallback> OnSerializingCallbacks { get; }
	public IList<SerializationErrorCallback> OnErrorCallbacks { get; }
	[NullableAttribute] // RVA: 0xE21DAC Offset: 0xE21DAC VA: 0xE21DAC
	public Func<object> DefaultCreator { get; set; }
	public bool DefaultCreatorNonPublic { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1B878 Offset: 0xE1B878 VA: 0xE1B878
	// RVA: 0x1E29BF8 Offset: 0x1E29BF8 VA: 0x1E29BF8
	public Type get_UnderlyingType() { }

	// RVA: 0x1E29C00 Offset: 0x1E29C00 VA: 0x1E29C00
	public Type get_CreatedType() { }

	// RVA: 0x1E29C08 Offset: 0x1E29C08 VA: 0x1E29C08
	public void set_CreatedType(Type value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B888 Offset: 0xE1B888 VA: 0xE1B888
	// RVA: 0x1E29CB8 Offset: 0x1E29CB8 VA: 0x1E29CB8
	public Nullable<bool> get_IsReference() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B898 Offset: 0xE1B898 VA: 0xE1B898
	// RVA: 0x1E29CC0 Offset: 0x1E29CC0 VA: 0x1E29CC0
	public void set_IsReference(Nullable<bool> value) { }

	[NullableContextAttribute] // RVA: 0xE1B8A8 Offset: 0xE1B8A8 VA: 0xE1B8A8
	[CompilerGeneratedAttribute] // RVA: 0xE1B8A8 Offset: 0xE1B8A8 VA: 0xE1B8A8
	// RVA: 0x1E29CC8 Offset: 0x1E29CC8 VA: 0x1E29CC8
	public JsonConverter get_Converter() { }

	[NullableContextAttribute] // RVA: 0xE1B8E4 Offset: 0xE1B8E4 VA: 0xE1B8E4
	[CompilerGeneratedAttribute] // RVA: 0xE1B8E4 Offset: 0xE1B8E4 VA: 0xE1B8E4
	// RVA: 0x1E29CD0 Offset: 0x1E29CD0 VA: 0x1E29CD0
	public void set_Converter(JsonConverter value) { }

	[NullableContextAttribute] // RVA: 0xE1B920 Offset: 0xE1B920 VA: 0xE1B920
	[CompilerGeneratedAttribute] // RVA: 0xE1B920 Offset: 0xE1B920 VA: 0xE1B920
	// RVA: 0x1E29CD8 Offset: 0x1E29CD8 VA: 0x1E29CD8
	public JsonConverter get_InternalConverter() { }

	[NullableContextAttribute] // RVA: 0xE1B95C Offset: 0xE1B95C VA: 0xE1B95C
	[CompilerGeneratedAttribute] // RVA: 0xE1B95C Offset: 0xE1B95C VA: 0xE1B95C
	// RVA: 0x1E29CE0 Offset: 0x1E29CE0 VA: 0x1E29CE0
	internal void set_InternalConverter(JsonConverter value) { }

	// RVA: 0x1E29CE8 Offset: 0x1E29CE8 VA: 0x1E29CE8
	public IList<SerializationCallback> get_OnDeserializedCallbacks() { }

	// RVA: 0x1E29D5C Offset: 0x1E29D5C VA: 0x1E29D5C
	public IList<SerializationCallback> get_OnDeserializingCallbacks() { }

	// RVA: 0x1E29DD0 Offset: 0x1E29DD0 VA: 0x1E29DD0
	public IList<SerializationCallback> get_OnSerializedCallbacks() { }

	// RVA: 0x1E29E44 Offset: 0x1E29E44 VA: 0x1E29E44
	public IList<SerializationCallback> get_OnSerializingCallbacks() { }

	// RVA: 0x1E29EB8 Offset: 0x1E29EB8 VA: 0x1E29EB8
	public IList<SerializationErrorCallback> get_OnErrorCallbacks() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B998 Offset: 0xE1B998 VA: 0xE1B998
	// RVA: 0x1E29F2C Offset: 0x1E29F2C VA: 0x1E29F2C
	public Func<object> get_DefaultCreator() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B9A8 Offset: 0xE1B9A8 VA: 0xE1B9A8
	// RVA: 0x1E29F34 Offset: 0x1E29F34 VA: 0x1E29F34
	public void set_DefaultCreator(Func<object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B9B8 Offset: 0xE1B9B8 VA: 0xE1B9B8
	// RVA: 0x1E29F3C Offset: 0x1E29F3C VA: 0x1E29F3C
	public bool get_DefaultCreatorNonPublic() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1B9C8 Offset: 0xE1B9C8 VA: 0xE1B9C8
	// RVA: 0x1E29F44 Offset: 0x1E29F44 VA: 0x1E29F44
	public void set_DefaultCreatorNonPublic(bool value) { }

	// RVA: 0x1E29F50 Offset: 0x1E29F50 VA: 0x1E29F50
	internal void .ctor(Type underlyingType) { }

	// RVA: 0x1E2A0A8 Offset: 0x1E2A0A8 VA: 0x1E2A0A8
	internal void InvokeOnSerializing(object o, StreamingContext context) { }

	// RVA: 0x1E2A1C4 Offset: 0x1E2A1C4 VA: 0x1E2A1C4
	internal void InvokeOnSerialized(object o, StreamingContext context) { }

	// RVA: 0x1E2A2E0 Offset: 0x1E2A2E0 VA: 0x1E2A2E0
	internal void InvokeOnDeserializing(object o, StreamingContext context) { }

	// RVA: 0x1E2A3FC Offset: 0x1E2A3FC VA: 0x1E2A3FC
	internal void InvokeOnDeserialized(object o, StreamingContext context) { }

	// RVA: 0x1E2A518 Offset: 0x1E2A518 VA: 0x1E2A518
	internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext) { }

	// RVA: 0x1E2A63C Offset: 0x1E2A63C VA: 0x1E2A63C
	internal static SerializationCallback CreateSerializationCallback(MethodInfo callbackMethodInfo) { }

	// RVA: 0x1E2A6DC Offset: 0x1E2A6DC VA: 0x1E2A6DC
	internal static SerializationErrorCallback CreateSerializationErrorCallback(MethodInfo callbackMethodInfo) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE14170 Offset: 0xE14170 VA: 0xE14170
