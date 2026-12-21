// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 367809-367987

internal sealed class SymbolTable // TypeDefIndex: 6514
{
	// Fields
	private readonly HashSet<Type> _typesWithConversionsLoaded; // 0x10
	private readonly HashSet<SymbolTable.NameHashKey> _namesLoadedForEachType; // 0x18
	private readonly SYMTBL _symbolTable; // 0x20
	private readonly SymFactory _symFactory; // 0x28
	private readonly NameManager _nameManager; // 0x30
	private readonly TypeManager _typeManager; // 0x38
	private readonly BSYMMGR _bsymmgr; // 0x40
	private readonly CSemanticChecker _semanticChecker; // 0x48
	private NamespaceSymbol _rootNamespace; // 0x50
	private static readonly Type s_Sentinel; // 0x0
	private static Type s_EventRegistrationTokenType; // 0x8
	private static Type s_WindowsRuntimeMarshal; // 0x10
	private static Type s_EventRegistrationTokenTable; // 0x18

	// Properties
	internal static Type EventRegistrationTokenType { get; }
	internal static Type WindowsRuntimeMarshalType { get; }
	private static Type EventRegistrationTokenTableType { get; }

	// Methods

	// RVA: 0x1C6E7A0 Offset: 0x1C6E7A0 VA: 0x1C6E7A0
	internal void .ctor(SYMTBL symTable, SymFactory symFactory, NameManager nameManager, TypeManager typeManager, BSYMMGR bsymmgr, CSemanticChecker semanticChecker) { }

	// RVA: 0x1C6EDD0 Offset: 0x1C6EDD0 VA: 0x1C6EDD0
	internal void PopulateSymbolTableWithName(string name, IEnumerable<Type> typeArguments, Type callingType) { }

	// RVA: 0x1C6F234 Offset: 0x1C6F234 VA: 0x1C6F234
	internal SymWithType LookupMember(string name, Expr callingObject, ParentSymbol context, int arity, MemberLookup mem, bool allowSpecialNames, bool requireInvocable) { }

	// RVA: 0x1C6F454 Offset: 0x1C6F454 VA: 0x1C6F454
	private void AddParameterConversions(MethodBase method) { }

	// RVA: 0x1C6F110 Offset: 0x1C6F110 VA: 0x1C6F110
	private void AddNamesOnType(SymbolTable.NameHashKey key) { }

	// RVA: 0x1C6F828 Offset: 0x1C6F828 VA: 0x1C6F828
	private void AddNamesInInheritanceHierarchy(string name, List<Type> inheritance) { }

	// RVA: 0x1C6F4F8 Offset: 0x1C6F4F8 VA: 0x1C6F4F8
	private List<Type> CreateInheritanceHierarchyList(Type type) { }

	// RVA: 0x1C6F3E4 Offset: 0x1C6F3E4 VA: 0x1C6F3E4
	private Name GetName(string p) { }

	// RVA: 0x1C70F78 Offset: 0x1C70F78 VA: 0x1C70F78
	private Name GetName(Type type) { }

	// RVA: 0x1C71020 Offset: 0x1C71020 VA: 0x1C71020
	private TypeArray GetMethodTypeParameters(MethodInfo method, MethodSymbol parent) { }

	// RVA: 0x1C71530 Offset: 0x1C71530 VA: 0x1C71530
	private TypeArray GetAggregateTypeParameters(Type type, AggregateSymbol agg) { }

	// RVA: 0x1C71848 Offset: 0x1C71848 VA: 0x1C71848
	private TypeParameterType LoadClassTypeParameter(AggregateSymbol parent, Type t) { }

	// RVA: 0x1C719E0 Offset: 0x1C719E0 VA: 0x1C719E0
	private bool AreTypeParametersEquivalent(Type t1, Type t2) { }

	// RVA: 0x1C71C30 Offset: 0x1C71C30 VA: 0x1C71C30
	private Type GetOriginalTypeParameterType(Type t) { }

	// RVA: 0x1C712B8 Offset: 0x1C712B8 VA: 0x1C712B8
	private TypeParameterType LoadMethodTypeParameter(MethodSymbol parent, Type t) { }

	// RVA: 0x1C71AB4 Offset: 0x1C71AB4 VA: 0x1C71AB4
	private TypeParameterType AddTypeParameterToSymbolTable(AggregateSymbol agg, MethodSymbol meth, Type t, bool bIsAggregate) { }

	// RVA: 0x1C6E8C8 Offset: 0x1C6E8C8 VA: 0x1C6E8C8
	private CType LoadSymbolsFromType(Type originalType) { }

	// RVA: 0x1C731A4 Offset: 0x1C731A4 VA: 0x1C731A4
	private TypeParameterType ProcessMethodTypeParameter(MethodInfo methinfo, Type t, AggregateSymbol parent) { }

	// RVA: 0x1C73018 Offset: 0x1C73018 VA: 0x1C73018
	private CType GetConstructedType(Type type, AggregateSymbol agg) { }

	// RVA: 0x1C72560 Offset: 0x1C72560 VA: 0x1C72560
	private CType ProcessSpecialTypeInChain(NamespaceOrAggregateSymbol parent, Type t) { }

	// RVA: 0x1C71ED0 Offset: 0x1C71ED0 VA: 0x1C71ED0
	private static List<object> BuildDeclarationChain(Type callingType) { }

	// RVA: 0x1C72434 Offset: 0x1C72434 VA: 0x1C72434
	private AggregateSymbol FindSymWithMatchingArity(AggregateSymbol aggregateSymbol, Type type) { }

	// RVA: 0x1C73204 Offset: 0x1C73204 VA: 0x1C73204
	private NamespaceSymbol AddNamespaceToSymbolTable(NamespaceOrAggregateSymbol parent, string sz) { }

	// RVA: 0x1C71394 Offset: 0x1C71394 VA: 0x1C71394
	internal CType[] GetCTypeArrayFromTypes(Type[] types) { }

	// RVA: 0x1C66BE0 Offset: 0x1C66BE0 VA: 0x1C66BE0
	internal CType GetCTypeFromType(Type t) { }

	// RVA: 0x1C728C4 Offset: 0x1C728C4 VA: 0x1C728C4
	private AggregateSymbol AddAggregateToSymbolTable(NamespaceOrAggregateSymbol parent, Type type) { }

	// RVA: 0x1C73428 Offset: 0x1C73428 VA: 0x1C73428
	private void SetInterfacesOnAggregate(AggregateSymbol aggregate, Type type) { }

	// RVA: 0x1C70950 Offset: 0x1C70950 VA: 0x1C70950
	private FieldSymbol AddFieldToSymbolTable(FieldInfo fieldInfo, AggregateSymbol aggregate) { }

	// RVA: 0x1C734DC Offset: 0x1C734DC VA: 0x1C734DC
	internal static Type get_EventRegistrationTokenType() { }

	// RVA: 0x1C73660 Offset: 0x1C73660 VA: 0x1C73660
	internal static Type get_WindowsRuntimeMarshalType() { }

	// RVA: 0x1C736D4 Offset: 0x1C736D4 VA: 0x1C736D4
	private static Type get_EventRegistrationTokenTableType() { }

	// RVA: 0x1C73550 Offset: 0x1C73550 VA: 0x1C73550
	private static Type GetTypeByName(ref Type cachedResult, string name) { }

	// RVA: 0x1C70B2C Offset: 0x1C70B2C VA: 0x1C70B2C
	private void AddEventToSymbolTable(EventInfo eventInfo, AggregateSymbol aggregate, FieldSymbol addedField) { }

	// RVA: 0x1C60D1C Offset: 0x1C60D1C VA: 0x1C60D1C
	internal void AddPredefinedPropertyToSymbolTable(AggregateSymbol type, Name property) { }

	// RVA: 0x1C702F8 Offset: 0x1C702F8 VA: 0x1C702F8
	private void AddPropertyToSymbolTable(PropertyInfo property, AggregateSymbol aggregate) { }

	// RVA: 0x1C61F30 Offset: 0x1C61F30 VA: 0x1C61F30
	internal void AddPredefinedMethodToSymbolTable(AggregateSymbol type, Name methodName) { }

	// RVA: 0x1C6FEF8 Offset: 0x1C6FEF8 VA: 0x1C6FEF8
	private MethodSymbol AddMethodToSymbolTable(MethodBase member, AggregateSymbol callingAggregate, MethodKindEnum kind) { }

	// RVA: 0x1C739F0 Offset: 0x1C739F0 VA: 0x1C739F0
	private void SetParameterDataForMethProp(MethodOrPropertySymbol methProp, ParameterInfo[] parameters) { }

	// RVA: 0x1C740A0 Offset: 0x1C740A0 VA: 0x1C740A0
	private void SetParameterAttributes(MethodOrPropertySymbol methProp, ParameterInfo[] parameters, int i) { }

	// RVA: 0x1C732D4 Offset: 0x1C732D4 VA: 0x1C732D4
	private MethodSymbol FindMatchingMethod(MemberInfo method, AggregateSymbol callingAggregate) { }

	// RVA: 0x1C74098 Offset: 0x1C74098 VA: 0x1C74098
	private uint GetCountOfModOpts(ParameterInfo[] parameters) { }

	// RVA: 0x1C73748 Offset: 0x1C73748 VA: 0x1C73748
	private TypeArray CreateParameterArray(MemberInfo associatedInfo, ParameterInfo[] parameters) { }

	// RVA: 0x1C74AE0 Offset: 0x1C74AE0 VA: 0x1C74AE0
	private CType GetTypeOfParameter(ParameterInfo p, MemberInfo m) { }

	// RVA: 0x1C73908 Offset: 0x1C73908 VA: 0x1C73908
	private bool DoesMethodHaveParameterArray(ParameterInfo[] parameters) { }

	// RVA: 0x1C73F64 Offset: 0x1C73F64 VA: 0x1C73F64
	private SymWithType GetSlotForOverride(MethodInfo method) { }

	// RVA: 0x1C74C3C Offset: 0x1C74C3C VA: 0x1C74C3C
	private MethodSymbol FindMethodFromMemberInfo(MemberInfo baseMemberInfo) { }

	// RVA: 0x1C74DA8 Offset: 0x1C74DA8 VA: 0x1C74DA8
	internal bool AggregateContainsMethod(AggregateSymbol agg, string szName, symbmask_t mask) { }

	// RVA: 0x1C6F14C Offset: 0x1C6F14C VA: 0x1C6F14C
	internal void AddConversionsForType(Type type) { }

	// RVA: 0x1C74E08 Offset: 0x1C74E08 VA: 0x1C74E08
	private void AddConversionsForOneType(Type type) { }

	// RVA: 0x1C73B5C Offset: 0x1C73B5C VA: 0x1C73B5C
	private static bool IsOperator(MethodInfo method) { }

	// RVA: 0x1C75304 Offset: 0x1C75304 VA: 0x1C75304
	private static void .cctor() { }
}

// Namespace: 
