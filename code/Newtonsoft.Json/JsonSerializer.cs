// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 376870-377117

public class JsonSerializer // TypeDefIndex: 6761
{
	// Fields
	internal TypeNameHandling _typeNameHandling; // 0x10
	internal TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling; // 0x14
	internal PreserveReferencesHandling _preserveReferencesHandling; // 0x18
	internal ReferenceLoopHandling _referenceLoopHandling; // 0x1C
	internal MissingMemberHandling _missingMemberHandling; // 0x20
	internal ObjectCreationHandling _objectCreationHandling; // 0x24
	internal NullValueHandling _nullValueHandling; // 0x28
	internal DefaultValueHandling _defaultValueHandling; // 0x2C
	internal ConstructorHandling _constructorHandling; // 0x30
	internal MetadataPropertyHandling _metadataPropertyHandling; // 0x34
	[NullableAttribute] // RVA: 0xE15C60 Offset: 0xE15C60 VA: 0xE15C60
	internal JsonConverterCollection _converters; // 0x38
	internal IContractResolver _contractResolver; // 0x40
	[NullableAttribute] // RVA: 0xE15C74 Offset: 0xE15C74 VA: 0xE15C74
	internal ITraceWriter _traceWriter; // 0x48
	[NullableAttribute] // RVA: 0xE15C88 Offset: 0xE15C88 VA: 0xE15C88
	internal IEqualityComparer _equalityComparer; // 0x50
	internal ISerializationBinder _serializationBinder; // 0x58
	internal StreamingContext _context; // 0x60
	[NullableAttribute] // RVA: 0xE15C9C Offset: 0xE15C9C VA: 0xE15C9C
	private IReferenceResolver _referenceResolver; // 0x70
	private Nullable<Formatting> _formatting; // 0x78
	private Nullable<DateFormatHandling> _dateFormatHandling; // 0x80
	private Nullable<DateTimeZoneHandling> _dateTimeZoneHandling; // 0x88
	private Nullable<DateParseHandling> _dateParseHandling; // 0x90
	private Nullable<FloatFormatHandling> _floatFormatHandling; // 0x98
	private Nullable<FloatParseHandling> _floatParseHandling; // 0xA0
	private Nullable<StringEscapeHandling> _stringEscapeHandling; // 0xA8
	private CultureInfo _culture; // 0xB0
	private Nullable<int> _maxDepth; // 0xB8
	private bool _maxDepthSet; // 0xC0
	private Nullable<bool> _checkAdditionalContent; // 0xC1
	[NullableAttribute] // RVA: 0xE15CB0 Offset: 0xE15CB0 VA: 0xE15CB0
	private string _dateFormatString; // 0xC8
	private bool _dateFormatStringSet; // 0xD0
	[NullableAttribute] // RVA: 0xE15CC4 Offset: 0xE15CC4 VA: 0xE15CC4
	[CompilerGeneratedAttribute] // RVA: 0xE15CC4 Offset: 0xE15CC4 VA: 0xE15CC4
	private EventHandler<ErrorEventArgs> Error; // 0xD8

	// Properties
	[NullableAttribute] // RVA: 0xE21734 Offset: 0xE21734 VA: 0xE21734
	public virtual IReferenceResolver ReferenceResolver { set; }
	public virtual ISerializationBinder SerializationBinder { set; }
	[NullableAttribute] // RVA: 0xE21748 Offset: 0xE21748 VA: 0xE21748
	public virtual ITraceWriter TraceWriter { get; set; }
	[NullableAttribute] // RVA: 0xE2175C Offset: 0xE2175C VA: 0xE2175C
	public virtual IEqualityComparer EqualityComparer { set; }
	public virtual TypeNameHandling TypeNameHandling { set; }
	public virtual TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling { set; }
	public virtual PreserveReferencesHandling PreserveReferencesHandling { set; }
	public virtual ReferenceLoopHandling ReferenceLoopHandling { set; }
	public virtual MissingMemberHandling MissingMemberHandling { set; }
	public virtual NullValueHandling NullValueHandling { get; set; }
	public virtual DefaultValueHandling DefaultValueHandling { set; }
	public virtual ObjectCreationHandling ObjectCreationHandling { set; }
	public virtual ConstructorHandling ConstructorHandling { set; }
	public virtual MetadataPropertyHandling MetadataPropertyHandling { get; set; }
	public virtual JsonConverterCollection Converters { get; }
	public virtual IContractResolver ContractResolver { get; set; }
	public virtual StreamingContext Context { get; set; }
	public virtual Formatting Formatting { get; set; }
	public virtual bool CheckAdditionalContent { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1A704 Offset: 0xE1A704 VA: 0xE1A704
	// RVA: 0x1A5A470 Offset: 0x1A5A470 VA: 0x1A5A470 Slot: 4
	public virtual void add_Error(EventHandler<ErrorEventArgs> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A714 Offset: 0xE1A714 VA: 0xE1A714
	// RVA: 0x1A5A514 Offset: 0x1A5A514 VA: 0x1A5A514 Slot: 5
	public virtual void remove_Error(EventHandler<ErrorEventArgs> value) { }

	[NullableContextAttribute] // RVA: 0xE1A724 Offset: 0xE1A724 VA: 0xE1A724
	// RVA: 0x1A5A5B8 Offset: 0x1A5A5B8 VA: 0x1A5A5B8 Slot: 6
	public virtual void set_ReferenceResolver(IReferenceResolver value) { }

	// RVA: 0x1A5A654 Offset: 0x1A5A654 VA: 0x1A5A654 Slot: 7
	public virtual void set_SerializationBinder(ISerializationBinder value) { }

	[NullableContextAttribute] // RVA: 0xE1A738 Offset: 0xE1A738 VA: 0xE1A738
	// RVA: 0x1A5A6F0 Offset: 0x1A5A6F0 VA: 0x1A5A6F0 Slot: 8
	public virtual ITraceWriter get_TraceWriter() { }

	[NullableContextAttribute] // RVA: 0xE1A74C Offset: 0xE1A74C VA: 0xE1A74C
	// RVA: 0x1A5A6F8 Offset: 0x1A5A6F8 VA: 0x1A5A6F8 Slot: 9
	public virtual void set_TraceWriter(ITraceWriter value) { }

	[NullableContextAttribute] // RVA: 0xE1A760 Offset: 0xE1A760 VA: 0xE1A760
	// RVA: 0x1A5A700 Offset: 0x1A5A700 VA: 0x1A5A700 Slot: 10
	public virtual void set_EqualityComparer(IEqualityComparer value) { }

	// RVA: 0x1A5A708 Offset: 0x1A5A708 VA: 0x1A5A708 Slot: 11
	public virtual void set_TypeNameHandling(TypeNameHandling value) { }

	// RVA: 0x1A5A79C Offset: 0x1A5A79C VA: 0x1A5A79C Slot: 12
	public virtual void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	// RVA: 0x1A5A830 Offset: 0x1A5A830 VA: 0x1A5A830 Slot: 13
	public virtual void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	// RVA: 0x1A5A8C4 Offset: 0x1A5A8C4 VA: 0x1A5A8C4 Slot: 14
	public virtual void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	// RVA: 0x1A5A958 Offset: 0x1A5A958 VA: 0x1A5A958 Slot: 15
	public virtual void set_MissingMemberHandling(MissingMemberHandling value) { }

	// RVA: 0x1A5A9EC Offset: 0x1A5A9EC VA: 0x1A5A9EC Slot: 16
	public virtual NullValueHandling get_NullValueHandling() { }

	// RVA: 0x1A5A9F4 Offset: 0x1A5A9F4 VA: 0x1A5A9F4 Slot: 17
	public virtual void set_NullValueHandling(NullValueHandling value) { }

	// RVA: 0x1A5AA88 Offset: 0x1A5AA88 VA: 0x1A5AA88 Slot: 18
	public virtual void set_DefaultValueHandling(DefaultValueHandling value) { }

	// RVA: 0x1A5AB1C Offset: 0x1A5AB1C VA: 0x1A5AB1C Slot: 19
	public virtual void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	// RVA: 0x1A5ABB0 Offset: 0x1A5ABB0 VA: 0x1A5ABB0 Slot: 20
	public virtual void set_ConstructorHandling(ConstructorHandling value) { }

	// RVA: 0x1A5AC44 Offset: 0x1A5AC44 VA: 0x1A5AC44 Slot: 21
	public virtual MetadataPropertyHandling get_MetadataPropertyHandling() { }

	// RVA: 0x1A5AC4C Offset: 0x1A5AC4C VA: 0x1A5AC4C Slot: 22
	public virtual void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	// RVA: 0x1A5ACE0 Offset: 0x1A5ACE0 VA: 0x1A5ACE0 Slot: 23
	public virtual JsonConverterCollection get_Converters() { }

	// RVA: 0x1A5AD48 Offset: 0x1A5AD48 VA: 0x1A5AD48 Slot: 24
	public virtual IContractResolver get_ContractResolver() { }

	// RVA: 0x1A5AD50 Offset: 0x1A5AD50 VA: 0x1A5AD50 Slot: 25
	public virtual void set_ContractResolver(IContractResolver value) { }

	// RVA: 0x1A5AE1C Offset: 0x1A5AE1C VA: 0x1A5AE1C Slot: 26
	public virtual StreamingContext get_Context() { }

	// RVA: 0x1A5AE28 Offset: 0x1A5AE28 VA: 0x1A5AE28 Slot: 27
	public virtual void set_Context(StreamingContext value) { }

	// RVA: 0x1A5AE30 Offset: 0x1A5AE30 VA: 0x1A5AE30 Slot: 28
	public virtual Formatting get_Formatting() { }

	// RVA: 0x1A5AE74 Offset: 0x1A5AE74 VA: 0x1A5AE74 Slot: 29
	public virtual void set_Formatting(Formatting value) { }

	// RVA: 0x1A5AEE4 Offset: 0x1A5AEE4 VA: 0x1A5AEE4 Slot: 30
	public virtual bool get_CheckAdditionalContent() { }

	// RVA: 0x1A5AF28 Offset: 0x1A5AF28 VA: 0x1A5AF28 Slot: 31
	public virtual void set_CheckAdditionalContent(bool value) { }

	// RVA: 0x1A55674 Offset: 0x1A55674 VA: 0x1A55674
	internal bool IsCheckAdditionalContentSet() { }

	// RVA: 0x1A5AF98 Offset: 0x1A5AF98 VA: 0x1A5AF98
	public void .ctor() { }

	// RVA: 0x1A5B0DC Offset: 0x1A5B0DC VA: 0x1A5B0DC
	public static JsonSerializer Create() { }

	// RVA: 0x1A5B134 Offset: 0x1A5B134 VA: 0x1A5B134
	public static JsonSerializer Create(JsonSerializerSettings settings) { }

	// RVA: 0x1A5B6E0 Offset: 0x1A5B6E0 VA: 0x1A5B6E0
	public static JsonSerializer CreateDefault() { }

	// RVA: 0x1A55160 Offset: 0x1A55160 VA: 0x1A55160
	public static JsonSerializer CreateDefault(JsonSerializerSettings settings) { }

	// RVA: 0x1A5B16C Offset: 0x1A5B16C VA: 0x1A5B16C
	private static void ApplySerializerSettings(JsonSerializer serializer, JsonSerializerSettings settings) { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1A774 Offset: 0xE1A774 VA: 0xE1A774
	// RVA: 0x1A5B798 Offset: 0x1A5B798 VA: 0x1A5B798
	public object Deserialize(TextReader reader, Type objectType) { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1A784 Offset: 0xE1A784 VA: 0xE1A784
	// RVA: -1 Offset: -1
	public T Deserialize<T>(JsonReader reader) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175A7E0 Offset: 0x175A7E0 VA: 0x175A7E0
	|-JsonSerializer.Deserialize<Rootobject>
	|-JsonSerializer.Deserialize<string>
	|-JsonSerializer.Deserialize<object>
	|
	|-RVA: 0x175A6F8 Offset: 0x175A6F8 VA: 0x175A6F8
	|-JsonSerializer.Deserialize<Int32Enum>
	|-JsonSerializer.Deserialize<RegexOptions>
	*/

	[NullableContextAttribute] // RVA: 0xE1A794 Offset: 0xE1A794 VA: 0xE1A794
	[DebuggerStepThroughAttribute] // RVA: 0xE1A794 Offset: 0xE1A794 VA: 0xE1A794
	// RVA: 0x1A44CB8 Offset: 0x1A44CB8 VA: 0x1A44CB8
	public object Deserialize(JsonReader reader, Type objectType) { }

	[NullableContextAttribute] // RVA: 0xE1A7D0 Offset: 0xE1A7D0 VA: 0xE1A7D0
	// RVA: 0x1A5B820 Offset: 0x1A5B820 VA: 0x1A5B820 Slot: 32
	internal virtual object DeserializeInternal(JsonReader reader, Type objectType) { }

	[NullableContextAttribute] // RVA: 0xE1A7E4 Offset: 0xE1A7E4 VA: 0xE1A7E4
	// RVA: 0x1A5BA9C Offset: 0x1A5BA9C VA: 0x1A5BA9C
	private void SetupReader(JsonReader reader, out CultureInfo previousCulture, out Nullable<DateTimeZoneHandling> previousDateTimeZoneHandling, out Nullable<DateParseHandling> previousDateParseHandling, out Nullable<FloatParseHandling> previousFloatParseHandling, out Nullable<int> previousMaxDepth, out string previousDateFormatString) { }

	[NullableContextAttribute] // RVA: 0xE1A7F8 Offset: 0xE1A7F8 VA: 0xE1A7F8
	// RVA: 0x1A5BE2C Offset: 0x1A5BE2C VA: 0x1A5BE2C
	private void ResetReader(JsonReader reader, CultureInfo previousCulture, Nullable<DateTimeZoneHandling> previousDateTimeZoneHandling, Nullable<DateParseHandling> previousDateParseHandling, Nullable<FloatParseHandling> previousFloatParseHandling, Nullable<int> previousMaxDepth, string previousDateFormatString) { }

	// RVA: 0x1A5BFD8 Offset: 0x1A5BFD8 VA: 0x1A5BFD8
	public void Serialize(TextWriter textWriter, object value) { }

	[NullableContextAttribute] // RVA: 0xE1A80C Offset: 0xE1A80C VA: 0xE1A80C
	// RVA: 0x1A478A0 Offset: 0x1A478A0 VA: 0x1A478A0
	public void Serialize(JsonWriter jsonWriter, object value, Type objectType) { }

	// RVA: 0x1A44394 Offset: 0x1A44394 VA: 0x1A44394
	public void Serialize(JsonWriter jsonWriter, object value) { }

	// RVA: 0x1A5BD9C Offset: 0x1A5BD9C VA: 0x1A5BD9C
	private TraceJsonReader CreateTraceJsonReader(JsonReader reader) { }

	[NullableContextAttribute] // RVA: 0xE1A820 Offset: 0xE1A820 VA: 0xE1A820
	// RVA: 0x1A5C064 Offset: 0x1A5C064 VA: 0x1A5C064 Slot: 33
	internal virtual void SerializeInternal(JsonWriter jsonWriter, object value, Type objectType) { }

	// RVA: 0x1A5C548 Offset: 0x1A5C548 VA: 0x1A5C548
	internal IReferenceResolver GetReferenceResolver() { }

	// RVA: 0x1A5C5B4 Offset: 0x1A5C5B4 VA: 0x1A5C5B4
	internal JsonConverter GetMatchingConverter(Type type) { }

	// RVA: 0x1A5C5BC Offset: 0x1A5C5BC VA: 0x1A5C5BC
	internal static JsonConverter GetMatchingConverter(IList<JsonConverter> converters, Type objectType) { }

	// RVA: 0x1A5C724 Offset: 0x1A5C724 VA: 0x1A5C724
	internal void OnError(ErrorEventArgs e) { }
}

// Namespace: Newtonsoft.Json
[NullableAttribute] // RVA: 0xE13074 Offset: 0xE13074 VA: 0xE13074
[NullableContextAttribute] // RVA: 0xE13074 Offset: 0xE13074 VA: 0xE13074
