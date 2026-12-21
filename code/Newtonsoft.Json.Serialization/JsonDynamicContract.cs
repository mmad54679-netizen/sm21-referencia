// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383415-383464

public class JsonDynamicContract : JsonContainerContract // TypeDefIndex: 6901
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE1815C Offset: 0xE1815C VA: 0xE1815C
	private readonly JsonPropertyCollection <Properties>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE1816C Offset: 0xE1816C VA: 0xE1816C
	[NullableAttribute] // RVA: 0xE1816C Offset: 0xE1816C VA: 0xE1816C
	private Func<string, string> <PropertyNameResolver>k__BackingField; // 0xC8
	private readonly ThreadSafeStore<string, CallSite<Func<CallSite, object, object>>> _callSiteGetters; // 0xD0
	[NullableAttribute] // RVA: 0xE181F0 Offset: 0xE181F0 VA: 0xE181F0
	private readonly ThreadSafeStore<string, CallSite<Func<CallSite, object, object, object>>> _callSiteSetters; // 0xD8

	// Properties
	public JsonPropertyCollection Properties { get; }
	[NullableAttribute] // RVA: 0xE21F64 Offset: 0xE21F64 VA: 0xE21F64
	public Func<string, string> PropertyNameResolver { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1BAA4 Offset: 0xE1BAA4 VA: 0xE1BAA4
	// RVA: 0x1E2BAB0 Offset: 0x1E2BAB0 VA: 0x1E2BAB0
	public JsonPropertyCollection get_Properties() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BAB4 Offset: 0xE1BAB4 VA: 0xE1BAB4
	// RVA: 0x1E2BAB8 Offset: 0x1E2BAB8 VA: 0x1E2BAB8
	public Func<string, string> get_PropertyNameResolver() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1BAC4 Offset: 0xE1BAC4 VA: 0xE1BAC4
	// RVA: 0x1E2BAC0 Offset: 0x1E2BAC0 VA: 0x1E2BAC0
	public void set_PropertyNameResolver(Func<string, string> value) { }

	// RVA: 0x1E2BAC8 Offset: 0x1E2BAC8 VA: 0x1E2BAC8
	private static CallSite<Func<CallSite, object, object>> CreateCallSiteGetter(string name) { }

	// RVA: 0x1E2BBCC Offset: 0x1E2BBCC VA: 0x1E2BBCC
	private static CallSite<Func<CallSite, object, object, object>> CreateCallSiteSetter(string name) { }

	// RVA: 0x1E2BCD0 Offset: 0x1E2BCD0 VA: 0x1E2BCD0
	public void .ctor(Type underlyingType) { }

	// RVA: 0x1E2BF40 Offset: 0x1E2BF40 VA: 0x1E2BF40
	internal bool TryGetMember(IDynamicMetaObjectProvider dynamicProvider, string name, out object value) { }

	// RVA: 0x1E2C03C Offset: 0x1E2C03C VA: 0x1E2C03C
	internal bool TrySetMember(IDynamicMetaObjectProvider dynamicProvider, string name, object value) { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableAttribute] // RVA: 0xE14210 Offset: 0xE14210 VA: 0xE14210
[NullableContextAttribute] // RVA: 0xE14210 Offset: 0xE14210 VA: 0xE14210
