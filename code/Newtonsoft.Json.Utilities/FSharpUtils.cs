// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 380387-380554

internal class FSharpUtils // TypeDefIndex: 6823
{
	// Fields
	private static readonly object Lock; // 0x0
	[NullableAttribute] // RVA: 0xE167D8 Offset: 0xE167D8 VA: 0xE167D8
	private static FSharpUtils _instance; // 0x8
	private MethodInfo _ofSeq; // 0x10
	private Type _mapType; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE167EC Offset: 0xE167EC VA: 0xE167EC
	private Assembly <FSharpCoreAssembly>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE167FC Offset: 0xE167FC VA: 0xE167FC
	[NullableAttribute] // RVA: 0xE167FC Offset: 0xE167FC VA: 0xE167FC
	private MethodCall<object, object> <IsUnion>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE16880 Offset: 0xE16880 VA: 0xE16880
	[NullableAttribute] // RVA: 0xE16880 Offset: 0xE16880 VA: 0xE16880
	private MethodCall<object, object> <GetUnionCases>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE16904 Offset: 0xE16904 VA: 0xE16904
	[NullableAttribute] // RVA: 0xE16904 Offset: 0xE16904 VA: 0xE16904
	private MethodCall<object, object> <PreComputeUnionTagReader>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE16988 Offset: 0xE16988 VA: 0xE16988
	[NullableAttribute] // RVA: 0xE16988 Offset: 0xE16988 VA: 0xE16988
	private MethodCall<object, object> <PreComputeUnionReader>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE16A0C Offset: 0xE16A0C VA: 0xE16A0C
	[NullableAttribute] // RVA: 0xE16A0C Offset: 0xE16A0C VA: 0xE16A0C
	private MethodCall<object, object> <PreComputeUnionConstructor>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE16A90 Offset: 0xE16A90 VA: 0xE16A90
	private Func<object, object> <GetUnionCaseInfoDeclaringType>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE16AA0 Offset: 0xE16AA0 VA: 0xE16AA0
	private Func<object, object> <GetUnionCaseInfoName>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE16AB0 Offset: 0xE16AB0 VA: 0xE16AB0
	private Func<object, object> <GetUnionCaseInfoTag>k__BackingField; // 0x60
	[NullableAttribute] // RVA: 0xE16AC0 Offset: 0xE16AC0 VA: 0xE16AC0
	[CompilerGeneratedAttribute] // RVA: 0xE16AC0 Offset: 0xE16AC0 VA: 0xE16AC0
	private MethodCall<object, object> <GetUnionCaseInfoFields>k__BackingField; // 0x68

	// Properties
	public static FSharpUtils Instance { get; }
	private Assembly FSharpCoreAssembly { set; }
	[NullableAttribute] // RVA: 0xE21854 Offset: 0xE21854 VA: 0xE21854
	public MethodCall<object, object> IsUnion { get; set; }
	[NullableAttribute] // RVA: 0xE218C8 Offset: 0xE218C8 VA: 0xE218C8
	public MethodCall<object, object> GetUnionCases { get; set; }
	[NullableAttribute] // RVA: 0xE2193C Offset: 0xE2193C VA: 0xE2193C
	public MethodCall<object, object> PreComputeUnionTagReader { get; set; }
	[NullableAttribute] // RVA: 0xE219B0 Offset: 0xE219B0 VA: 0xE219B0
	public MethodCall<object, object> PreComputeUnionReader { get; set; }
	[NullableAttribute] // RVA: 0xE21A24 Offset: 0xE21A24 VA: 0xE21A24
	public MethodCall<object, object> PreComputeUnionConstructor { get; set; }
	public Func<object, object> GetUnionCaseInfoDeclaringType { get; set; }
	public Func<object, object> GetUnionCaseInfoName { get; set; }
	public Func<object, object> GetUnionCaseInfoTag { get; set; }
	[NullableAttribute] // RVA: 0xE21A98 Offset: 0xE21A98 VA: 0xE21A98
	public MethodCall<object, object> GetUnionCaseInfoFields { get; set; }

	// Methods

	// RVA: 0x2015324 Offset: 0x2015324 VA: 0x2015324
	private void .ctor(Assembly fsharpCoreAssembly) { }

	// RVA: 0x2015968 Offset: 0x2015968 VA: 0x2015968
	public static FSharpUtils get_Instance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1ADD0 Offset: 0xE1ADD0 VA: 0xE1ADD0
	// RVA: 0x20159D0 Offset: 0x20159D0 VA: 0x20159D0
	private void set_FSharpCoreAssembly(Assembly value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1ADE0 Offset: 0xE1ADE0 VA: 0xE1ADE0
	// RVA: 0x20159D8 Offset: 0x20159D8 VA: 0x20159D8
	public MethodCall<object, object> get_IsUnion() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1ADF0 Offset: 0xE1ADF0 VA: 0xE1ADF0
	// RVA: 0x20159E0 Offset: 0x20159E0 VA: 0x20159E0
	private void set_IsUnion(MethodCall<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE00 Offset: 0xE1AE00 VA: 0xE1AE00
	// RVA: 0x20159E8 Offset: 0x20159E8 VA: 0x20159E8
	public MethodCall<object, object> get_GetUnionCases() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE10 Offset: 0xE1AE10 VA: 0xE1AE10
	// RVA: 0x20159F0 Offset: 0x20159F0 VA: 0x20159F0
	private void set_GetUnionCases(MethodCall<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE20 Offset: 0xE1AE20 VA: 0xE1AE20
	// RVA: 0x20159F8 Offset: 0x20159F8 VA: 0x20159F8
	public MethodCall<object, object> get_PreComputeUnionTagReader() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE30 Offset: 0xE1AE30 VA: 0xE1AE30
	// RVA: 0x2015A00 Offset: 0x2015A00 VA: 0x2015A00
	private void set_PreComputeUnionTagReader(MethodCall<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE40 Offset: 0xE1AE40 VA: 0xE1AE40
	// RVA: 0x2015A08 Offset: 0x2015A08 VA: 0x2015A08
	public MethodCall<object, object> get_PreComputeUnionReader() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE50 Offset: 0xE1AE50 VA: 0xE1AE50
	// RVA: 0x2015A10 Offset: 0x2015A10 VA: 0x2015A10
	private void set_PreComputeUnionReader(MethodCall<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE60 Offset: 0xE1AE60 VA: 0xE1AE60
	// RVA: 0x2015A18 Offset: 0x2015A18 VA: 0x2015A18
	public MethodCall<object, object> get_PreComputeUnionConstructor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE70 Offset: 0xE1AE70 VA: 0xE1AE70
	// RVA: 0x2015A20 Offset: 0x2015A20 VA: 0x2015A20
	private void set_PreComputeUnionConstructor(MethodCall<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE80 Offset: 0xE1AE80 VA: 0xE1AE80
	// RVA: 0x2015A28 Offset: 0x2015A28 VA: 0x2015A28
	public Func<object, object> get_GetUnionCaseInfoDeclaringType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AE90 Offset: 0xE1AE90 VA: 0xE1AE90
	// RVA: 0x2015A30 Offset: 0x2015A30 VA: 0x2015A30
	private void set_GetUnionCaseInfoDeclaringType(Func<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AEA0 Offset: 0xE1AEA0 VA: 0xE1AEA0
	// RVA: 0x2015A38 Offset: 0x2015A38 VA: 0x2015A38
	public Func<object, object> get_GetUnionCaseInfoName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AEB0 Offset: 0xE1AEB0 VA: 0xE1AEB0
	// RVA: 0x2015A40 Offset: 0x2015A40 VA: 0x2015A40
	private void set_GetUnionCaseInfoName(Func<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AEC0 Offset: 0xE1AEC0 VA: 0xE1AEC0
	// RVA: 0x2015A48 Offset: 0x2015A48 VA: 0x2015A48
	public Func<object, object> get_GetUnionCaseInfoTag() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AED0 Offset: 0xE1AED0 VA: 0xE1AED0
	// RVA: 0x2015A50 Offset: 0x2015A50 VA: 0x2015A50
	private void set_GetUnionCaseInfoTag(Func<object, object> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AEE0 Offset: 0xE1AEE0 VA: 0xE1AEE0
	// RVA: 0x2015A58 Offset: 0x2015A58 VA: 0x2015A58
	public MethodCall<object, object> get_GetUnionCaseInfoFields() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1AEF0 Offset: 0xE1AEF0 VA: 0xE1AEF0
	// RVA: 0x2015A60 Offset: 0x2015A60 VA: 0x2015A60
	private void set_GetUnionCaseInfoFields(MethodCall<object, object> value) { }

	// RVA: 0x2015A68 Offset: 0x2015A68 VA: 0x2015A68
	public static void EnsureInitialized(Assembly fsharpCoreAssembly) { }

	// RVA: 0x201572C Offset: 0x201572C VA: 0x201572C
	private static MethodInfo GetMethodWithNonPublicFallback(Type type, string methodName, BindingFlags bindingFlags) { }

	// RVA: 0x20157A4 Offset: 0x20157A4 VA: 0x20157A4
	private static MethodCall<object, object> CreateFSharpFuncCall(Type type, string methodName) { }

	// RVA: 0x2015BD4 Offset: 0x2015BD4 VA: 0x2015BD4
	public ObjectConstructor<object> CreateSeq(Type t) { }

	// RVA: 0x2015CDC Offset: 0x2015CDC VA: 0x2015CDC
	public ObjectConstructor<object> CreateMap(Type keyType, Type valueType) { }

	[NullableContextAttribute] // RVA: 0xE1AF00 Offset: 0xE1AF00 VA: 0xE1AF00
	// RVA: -1 Offset: -1
	public ObjectConstructor<object> BuildMapCreator<TKey, TValue>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25361D4 Offset: 0x25361D4 VA: 0x25361D4
	|-FSharpUtils.BuildMapCreator<object, object>
	*/

	// RVA: 0x2015E60 Offset: 0x2015E60 VA: 0x2015E60
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE1385C Offset: 0xE1385C VA: 0xE1385C
