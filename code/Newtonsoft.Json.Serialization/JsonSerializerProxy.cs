// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384554-384695

internal class JsonSerializerProxy : JsonSerializer // TypeDefIndex: 6917
{
	// Fields
	[NullableAttribute] // RVA: 0xE189FC Offset: 0xE189FC VA: 0xE189FC
	private readonly JsonSerializerInternalReader _serializerReader; // 0xE0
	[NullableAttribute] // RVA: 0xE18A10 Offset: 0xE18A10 VA: 0xE18A10
	private readonly JsonSerializerInternalWriter _serializerWriter; // 0xE8
	private readonly JsonSerializer _serializer; // 0xF0

	// Properties
	[NullableAttribute] // RVA: 0xE22370 Offset: 0xE22370 VA: 0xE22370
	public override IReferenceResolver ReferenceResolver { set; }
	[NullableAttribute] // RVA: 0xE22384 Offset: 0xE22384 VA: 0xE22384
	public override ITraceWriter TraceWriter { get; set; }
	[NullableAttribute] // RVA: 0xE22398 Offset: 0xE22398 VA: 0xE22398
	public override IEqualityComparer EqualityComparer { set; }
	public override JsonConverterCollection Converters { get; }
	public override DefaultValueHandling DefaultValueHandling { set; }
	public override IContractResolver ContractResolver { get; set; }
	public override MissingMemberHandling MissingMemberHandling { set; }
	public override NullValueHandling NullValueHandling { get; set; }
	public override ObjectCreationHandling ObjectCreationHandling { set; }
	public override ReferenceLoopHandling ReferenceLoopHandling { set; }
	public override PreserveReferencesHandling PreserveReferencesHandling { set; }
	public override TypeNameHandling TypeNameHandling { set; }
	public override MetadataPropertyHandling MetadataPropertyHandling { get; set; }
	public override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling { set; }
	public override ConstructorHandling ConstructorHandling { set; }
	public override ISerializationBinder SerializationBinder { set; }
	public override StreamingContext Context { get; set; }
	public override Formatting Formatting { get; set; }
	public override bool CheckAdditionalContent { get; set; }

	// Methods

	// RVA: 0x1E3FC6C Offset: 0x1E3FC6C VA: 0x1E3FC6C Slot: 4
	public override void add_Error(EventHandler<ErrorEventArgs> value) { }

	// RVA: 0x1E3FC8C Offset: 0x1E3FC8C VA: 0x1E3FC8C Slot: 5
	public override void remove_Error(EventHandler<ErrorEventArgs> value) { }

	[NullableContextAttribute] // RVA: 0xE1C228 Offset: 0xE1C228 VA: 0xE1C228
	// RVA: 0x1E3FCAC Offset: 0x1E3FCAC VA: 0x1E3FCAC Slot: 6
	public override void set_ReferenceResolver(IReferenceResolver value) { }

	[NullableContextAttribute] // RVA: 0xE1C23C Offset: 0xE1C23C VA: 0xE1C23C
	// RVA: 0x1E3FCCC Offset: 0x1E3FCCC VA: 0x1E3FCCC Slot: 8
	public override ITraceWriter get_TraceWriter() { }

	[NullableContextAttribute] // RVA: 0xE1C250 Offset: 0xE1C250 VA: 0xE1C250
	// RVA: 0x1E3FCEC Offset: 0x1E3FCEC VA: 0x1E3FCEC Slot: 9
	public override void set_TraceWriter(ITraceWriter value) { }

	[NullableContextAttribute] // RVA: 0xE1C264 Offset: 0xE1C264 VA: 0xE1C264
	// RVA: 0x1E3FD0C Offset: 0x1E3FD0C VA: 0x1E3FD0C Slot: 10
	public override void set_EqualityComparer(IEqualityComparer value) { }

	// RVA: 0x1E3FD2C Offset: 0x1E3FD2C VA: 0x1E3FD2C Slot: 23
	public override JsonConverterCollection get_Converters() { }

	// RVA: 0x1E3FD50 Offset: 0x1E3FD50 VA: 0x1E3FD50 Slot: 18
	public override void set_DefaultValueHandling(DefaultValueHandling value) { }

	// RVA: 0x1E3FD74 Offset: 0x1E3FD74 VA: 0x1E3FD74 Slot: 24
	public override IContractResolver get_ContractResolver() { }

	// RVA: 0x1E3FD98 Offset: 0x1E3FD98 VA: 0x1E3FD98 Slot: 25
	public override void set_ContractResolver(IContractResolver value) { }

	// RVA: 0x1E3FDBC Offset: 0x1E3FDBC VA: 0x1E3FDBC Slot: 15
	public override void set_MissingMemberHandling(MissingMemberHandling value) { }

	// RVA: 0x1E3FDE0 Offset: 0x1E3FDE0 VA: 0x1E3FDE0 Slot: 16
	public override NullValueHandling get_NullValueHandling() { }

	// RVA: 0x1E3FE04 Offset: 0x1E3FE04 VA: 0x1E3FE04 Slot: 17
	public override void set_NullValueHandling(NullValueHandling value) { }

	// RVA: 0x1E3FE28 Offset: 0x1E3FE28 VA: 0x1E3FE28 Slot: 19
	public override void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	// RVA: 0x1E3FE4C Offset: 0x1E3FE4C VA: 0x1E3FE4C Slot: 14
	public override void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	// RVA: 0x1E3FE70 Offset: 0x1E3FE70 VA: 0x1E3FE70 Slot: 13
	public override void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	// RVA: 0x1E3FE94 Offset: 0x1E3FE94 VA: 0x1E3FE94 Slot: 11
	public override void set_TypeNameHandling(TypeNameHandling value) { }

	// RVA: 0x1E3FEB4 Offset: 0x1E3FEB4 VA: 0x1E3FEB4 Slot: 21
	public override MetadataPropertyHandling get_MetadataPropertyHandling() { }

	// RVA: 0x1E3FED8 Offset: 0x1E3FED8 VA: 0x1E3FED8 Slot: 22
	public override void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	// RVA: 0x1E3FEFC Offset: 0x1E3FEFC VA: 0x1E3FEFC Slot: 12
	public override void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	// RVA: 0x1E3FF1C Offset: 0x1E3FF1C VA: 0x1E3FF1C Slot: 20
	public override void set_ConstructorHandling(ConstructorHandling value) { }

	// RVA: 0x1E3FF40 Offset: 0x1E3FF40 VA: 0x1E3FF40 Slot: 7
	public override void set_SerializationBinder(ISerializationBinder value) { }

	// RVA: 0x1E3FF60 Offset: 0x1E3FF60 VA: 0x1E3FF60 Slot: 26
	public override StreamingContext get_Context() { }

	// RVA: 0x1E3FF84 Offset: 0x1E3FF84 VA: 0x1E3FF84 Slot: 27
	public override void set_Context(StreamingContext value) { }

	// RVA: 0x1E3FFA8 Offset: 0x1E3FFA8 VA: 0x1E3FFA8 Slot: 28
	public override Formatting get_Formatting() { }

	// RVA: 0x1E3FFCC Offset: 0x1E3FFCC VA: 0x1E3FFCC Slot: 29
	public override void set_Formatting(Formatting value) { }

	// RVA: 0x1E3FFF0 Offset: 0x1E3FFF0 VA: 0x1E3FFF0 Slot: 30
	public override bool get_CheckAdditionalContent() { }

	// RVA: 0x1E40014 Offset: 0x1E40014 VA: 0x1E40014 Slot: 31
	public override void set_CheckAdditionalContent(bool value) { }

	// RVA: 0x1E4003C Offset: 0x1E4003C VA: 0x1E4003C
	internal JsonSerializerInternalBase GetInternalSerializer() { }

	// RVA: 0x1E2F068 Offset: 0x1E2F068 VA: 0x1E2F068
	public void .ctor(JsonSerializerInternalReader serializerReader) { }

	// RVA: 0x1E3A698 Offset: 0x1E3A698 VA: 0x1E3A698
	public void .ctor(JsonSerializerInternalWriter serializerWriter) { }

	[NullableContextAttribute] // RVA: 0xE1C278 Offset: 0xE1C278 VA: 0xE1C278
	// RVA: 0x1E40054 Offset: 0x1E40054 VA: 0x1E40054 Slot: 32
	internal override object DeserializeInternal(JsonReader reader, Type objectType) { }

	[NullableContextAttribute] // RVA: 0xE1C28C Offset: 0xE1C28C VA: 0xE1C28C
	// RVA: 0x1E40084 Offset: 0x1E40084 VA: 0x1E40084 Slot: 33
	internal override void SerializeInternal(JsonWriter jsonWriter, object value, Type rootType) { }
}

// Namespace: Newtonsoft.Json.Serialization
