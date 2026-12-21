// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 377118-377273

public class JsonSerializerSettings // TypeDefIndex: 6762
{
	// Fields
	internal static readonly StreamingContext DefaultContext; // 0x0
	[NullableAttribute] // RVA: 0xE15D40 Offset: 0xE15D40 VA: 0xE15D40
	internal static readonly CultureInfo DefaultCulture; // 0x10
	internal Nullable<Formatting> _formatting; // 0x10
	internal Nullable<DateFormatHandling> _dateFormatHandling; // 0x18
	internal Nullable<DateTimeZoneHandling> _dateTimeZoneHandling; // 0x20
	internal Nullable<DateParseHandling> _dateParseHandling; // 0x28
	internal Nullable<FloatFormatHandling> _floatFormatHandling; // 0x30
	internal Nullable<FloatParseHandling> _floatParseHandling; // 0x38
	internal Nullable<StringEscapeHandling> _stringEscapeHandling; // 0x40
	internal CultureInfo _culture; // 0x48
	internal Nullable<bool> _checkAdditionalContent; // 0x50
	internal Nullable<int> _maxDepth; // 0x54
	internal bool _maxDepthSet; // 0x5C
	internal string _dateFormatString; // 0x60
	internal bool _dateFormatStringSet; // 0x68
	internal Nullable<TypeNameAssemblyFormatHandling> _typeNameAssemblyFormatHandling; // 0x6C
	internal Nullable<DefaultValueHandling> _defaultValueHandling; // 0x74
	internal Nullable<PreserveReferencesHandling> _preserveReferencesHandling; // 0x7C
	internal Nullable<NullValueHandling> _nullValueHandling; // 0x84
	internal Nullable<ObjectCreationHandling> _objectCreationHandling; // 0x8C
	internal Nullable<MissingMemberHandling> _missingMemberHandling; // 0x94
	internal Nullable<ReferenceLoopHandling> _referenceLoopHandling; // 0x9C
	internal Nullable<StreamingContext> _context; // 0xA8
	internal Nullable<ConstructorHandling> _constructorHandling; // 0xC0
	internal Nullable<TypeNameHandling> _typeNameHandling; // 0xC8
	internal Nullable<MetadataPropertyHandling> _metadataPropertyHandling; // 0xD0
	[NullableAttribute] // RVA: 0xE15D54 Offset: 0xE15D54 VA: 0xE15D54
	[CompilerGeneratedAttribute] // RVA: 0xE15D54 Offset: 0xE15D54 VA: 0xE15D54
	private IList<JsonConverter> <Converters>k__BackingField; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE15D90 Offset: 0xE15D90 VA: 0xE15D90
	private IContractResolver <ContractResolver>k__BackingField; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xE15DA0 Offset: 0xE15DA0 VA: 0xE15DA0
	private IEqualityComparer <EqualityComparer>k__BackingField; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xE15DB0 Offset: 0xE15DB0 VA: 0xE15DB0
	private Func<IReferenceResolver> <ReferenceResolverProvider>k__BackingField; // 0xF0
	[CompilerGeneratedAttribute] // RVA: 0xE15DC0 Offset: 0xE15DC0 VA: 0xE15DC0
	private ITraceWriter <TraceWriter>k__BackingField; // 0xF8
	[CompilerGeneratedAttribute] // RVA: 0xE15DD0 Offset: 0xE15DD0 VA: 0xE15DD0
	private ISerializationBinder <SerializationBinder>k__BackingField; // 0x100
	[NullableAttribute] // RVA: 0xE15DE0 Offset: 0xE15DE0 VA: 0xE15DE0
	[CompilerGeneratedAttribute] // RVA: 0xE15DE0 Offset: 0xE15DE0 VA: 0xE15DE0
	private EventHandler<ErrorEventArgs> <Error>k__BackingField; // 0x108

	// Properties
	public ReferenceLoopHandling ReferenceLoopHandling { get; }
	public MissingMemberHandling MissingMemberHandling { get; }
	public ObjectCreationHandling ObjectCreationHandling { get; }
	public NullValueHandling NullValueHandling { get; }
	public DefaultValueHandling DefaultValueHandling { get; }
	[NullableAttribute] // RVA: 0xE21770 Offset: 0xE21770 VA: 0xE21770
	public IList<JsonConverter> Converters { get; set; }
	public PreserveReferencesHandling PreserveReferencesHandling { get; }
	public TypeNameHandling TypeNameHandling { get; set; }
	public MetadataPropertyHandling MetadataPropertyHandling { get; }
	public TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling { get; }
	public ConstructorHandling ConstructorHandling { get; }
	public IContractResolver ContractResolver { get; }
	public IEqualityComparer EqualityComparer { get; }
	public Func<IReferenceResolver> ReferenceResolverProvider { get; }
	public ITraceWriter TraceWriter { get; }
	public ISerializationBinder SerializationBinder { get; }
	[NullableAttribute] // RVA: 0xE21784 Offset: 0xE21784 VA: 0xE21784
	public EventHandler<ErrorEventArgs> Error { get; set; }
	public StreamingContext Context { get; }

	// Methods

	// RVA: 0x1CA6AD4 Offset: 0x1CA6AD4 VA: 0x1CA6AD4
	public ReferenceLoopHandling get_ReferenceLoopHandling() { }

	// RVA: 0x1CA6B18 Offset: 0x1CA6B18 VA: 0x1CA6B18
	public MissingMemberHandling get_MissingMemberHandling() { }

	// RVA: 0x1CA6B5C Offset: 0x1CA6B5C VA: 0x1CA6B5C
	public ObjectCreationHandling get_ObjectCreationHandling() { }

	// RVA: 0x1CA6BA0 Offset: 0x1CA6BA0 VA: 0x1CA6BA0
	public NullValueHandling get_NullValueHandling() { }

	// RVA: 0x1CA6BE4 Offset: 0x1CA6BE4 VA: 0x1CA6BE4
	public DefaultValueHandling get_DefaultValueHandling() { }

	[NullableContextAttribute] // RVA: 0xE1A834 Offset: 0xE1A834 VA: 0xE1A834
	[CompilerGeneratedAttribute] // RVA: 0xE1A834 Offset: 0xE1A834 VA: 0xE1A834
	// RVA: 0x1CA6C28 Offset: 0x1CA6C28 VA: 0x1CA6C28
	public IList<JsonConverter> get_Converters() { }

	[NullableContextAttribute] // RVA: 0xE1A870 Offset: 0xE1A870 VA: 0xE1A870
	[CompilerGeneratedAttribute] // RVA: 0xE1A870 Offset: 0xE1A870 VA: 0xE1A870
	// RVA: 0x1CA6C30 Offset: 0x1CA6C30 VA: 0x1CA6C30
	public void set_Converters(IList<JsonConverter> value) { }

	// RVA: 0x1CA6C38 Offset: 0x1CA6C38 VA: 0x1CA6C38
	public PreserveReferencesHandling get_PreserveReferencesHandling() { }

	// RVA: 0x1CA6C7C Offset: 0x1CA6C7C VA: 0x1CA6C7C
	public TypeNameHandling get_TypeNameHandling() { }

	// RVA: 0x1CA6CC0 Offset: 0x1CA6CC0 VA: 0x1CA6CC0
	public void set_TypeNameHandling(TypeNameHandling value) { }

	// RVA: 0x1CA6D30 Offset: 0x1CA6D30 VA: 0x1CA6D30
	public MetadataPropertyHandling get_MetadataPropertyHandling() { }

	// RVA: 0x1CA6D74 Offset: 0x1CA6D74 VA: 0x1CA6D74
	public TypeNameAssemblyFormatHandling get_TypeNameAssemblyFormatHandling() { }

	// RVA: 0x1CA6DB8 Offset: 0x1CA6DB8 VA: 0x1CA6DB8
	public ConstructorHandling get_ConstructorHandling() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A8AC Offset: 0xE1A8AC VA: 0xE1A8AC
	// RVA: 0x1CA6DFC Offset: 0x1CA6DFC VA: 0x1CA6DFC
	public IContractResolver get_ContractResolver() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A8BC Offset: 0xE1A8BC VA: 0xE1A8BC
	// RVA: 0x1CA6E04 Offset: 0x1CA6E04 VA: 0x1CA6E04
	public IEqualityComparer get_EqualityComparer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A8CC Offset: 0xE1A8CC VA: 0xE1A8CC
	// RVA: 0x1CA6E0C Offset: 0x1CA6E0C VA: 0x1CA6E0C
	public Func<IReferenceResolver> get_ReferenceResolverProvider() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A8DC Offset: 0xE1A8DC VA: 0xE1A8DC
	// RVA: 0x1CA6E14 Offset: 0x1CA6E14 VA: 0x1CA6E14
	public ITraceWriter get_TraceWriter() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A8EC Offset: 0xE1A8EC VA: 0xE1A8EC
	// RVA: 0x1CA6E1C Offset: 0x1CA6E1C VA: 0x1CA6E1C
	public ISerializationBinder get_SerializationBinder() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A8FC Offset: 0xE1A8FC VA: 0xE1A8FC
	// RVA: 0x1CA6E24 Offset: 0x1CA6E24 VA: 0x1CA6E24
	public EventHandler<ErrorEventArgs> get_Error() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1A90C Offset: 0xE1A90C VA: 0xE1A90C
	// RVA: 0x1CA6E2C Offset: 0x1CA6E2C VA: 0x1CA6E2C
	public void set_Error(EventHandler<ErrorEventArgs> value) { }

	// RVA: 0x1CA6E34 Offset: 0x1CA6E34 VA: 0x1CA6E34
	public StreamingContext get_Context() { }

	// RVA: 0x1CA6EBC Offset: 0x1CA6EBC VA: 0x1CA6EBC
	private static void .cctor() { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1A91C Offset: 0xE1A91C VA: 0xE1A91C
	// RVA: 0x1CA6F40 Offset: 0x1CA6F40 VA: 0x1CA6F40
	public void .ctor() { }
}

// Namespace: Newtonsoft.Json
[NullableAttribute] // RVA: 0xE130B4 Offset: 0xE130B4 VA: 0xE130B4
[NullableContextAttribute] // RVA: 0xE130B4 Offset: 0xE130B4 VA: 0xE130B4
