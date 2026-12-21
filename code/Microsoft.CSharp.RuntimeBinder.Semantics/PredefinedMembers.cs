// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 370966-371072

internal sealed class PredefinedMembers // TypeDefIndex: 6588
{
	// Fields
	private readonly SymbolLoader _loader; // 0x10
	internal SymbolTable RuntimeBinderSymbolTable; // 0x18
	private readonly MethodSymbol[] _methods; // 0x20
	private readonly PropertySymbol[] _properties; // 0x28
	private static readonly PredefinedPropertyInfo[] s_predefinedProperties; // 0x0
	private static readonly PredefinedMethodInfo[] s_predefinedMethods; // 0x8

	// Methods

	// RVA: 0x1C6078C Offset: 0x1C6078C VA: 0x1C6078C
	private Name GetMethName(PREDEFMETH method) { }

	// RVA: 0x1C608D4 Offset: 0x1C608D4 VA: 0x1C608D4
	private AggregateSymbol GetMethParent(PREDEFMETH method) { }

	// RVA: 0x1C609E8 Offset: 0x1C609E8 VA: 0x1C609E8
	private PropertySymbol LoadProperty(PREDEFPROP property) { }

	// RVA: 0x1C60A7C Offset: 0x1C60A7C VA: 0x1C60A7C
	private Name GetPropName(PREDEFPROP property) { }

	// RVA: 0x1C60B5C Offset: 0x1C60B5C VA: 0x1C60B5C
	private PropertySymbol LoadProperty(PREDEFPROP predefProp, Name propertyName, PREDEFMETH propertyGetter) { }

	// RVA: 0x1C610BC Offset: 0x1C610BC VA: 0x1C610BC
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x1C610C4 Offset: 0x1C610C4 VA: 0x1C610C4
	private TypeManager GetTypeManager() { }

	// RVA: 0x1C61108 Offset: 0x1C61108 VA: 0x1C61108
	private BSYMMGR getBSymmgr() { }

	// RVA: 0x1C6086C Offset: 0x1C6086C VA: 0x1C6086C
	private Name GetPredefName(PredefinedName pn) { }

	// RVA: 0x1C609D0 Offset: 0x1C609D0 VA: 0x1C609D0
	private AggregateSymbol GetOptPredefAgg(PredefinedType pt) { }

	// RVA: 0x1C61178 Offset: 0x1C61178 VA: 0x1C61178
	private CType LoadTypeFromSignature(int[] signature, ref int indexIntoSignatures, TypeArray classTyVars) { }

	// RVA: 0x1C617E4 Offset: 0x1C617E4 VA: 0x1C617E4
	private TypeArray LoadTypeArrayFromSignature(int[] signature, ref int indexIntoSignatures, TypeArray classTyVars) { }

	// RVA: 0x1C61948 Offset: 0x1C61948 VA: 0x1C61948
	public void .ctor(SymbolLoader loader) { }

	// RVA: 0x1C619F4 Offset: 0x1C619F4 VA: 0x1C619F4
	public PropertySymbol GetProperty(PREDEFPROP property) { }

	// RVA: 0x1C61024 Offset: 0x1C61024 VA: 0x1C61024
	public MethodSymbol GetMethod(PREDEFMETH method) { }

	// RVA: 0x1C61B90 Offset: 0x1C61B90 VA: 0x1C61B90
	private MethodSymbol LoadMethod(AggregateSymbol type, int[] signature, int cMethodTyVars, Name methodName, ACCESS methodAccess, bool isStatic, bool isVirtual) { }

	// RVA: 0x1C61DAC Offset: 0x1C61DAC VA: 0x1C61DAC
	private MethodSymbol LookupMethodWhileLoading(AggregateSymbol type, int cMethodTyVars, Name methodName, ACCESS methodAccess, bool isStatic, bool isVirtual, CType returnType, TypeArray argumentTypes) { }

	// RVA: 0x1C61A8C Offset: 0x1C61A8C VA: 0x1C61A8C
	private MethodSymbol LoadMethod(PREDEFMETH method) { }

	// RVA: 0x1C60C30 Offset: 0x1C60C30 VA: 0x1C60C30
	private static PredefinedName GetPropPredefName(PREDEFPROP property) { }

	// RVA: 0x1C60AE8 Offset: 0x1C60AE8 VA: 0x1C60AE8
	private static PREDEFMETH GetPropGetter(PREDEFPROP property) { }

	// RVA: 0x1C60CA4 Offset: 0x1C60CA4 VA: 0x1C60CA4
	private static PredefinedType GetPropPredefType(PREDEFPROP property) { }

	// RVA: 0x1C628F8 Offset: 0x1C628F8 VA: 0x1C628F8
	private static PredefinedPropertyInfo GetPropInfo(PREDEFPROP property) { }

	// RVA: 0x1C6298C Offset: 0x1C6298C VA: 0x1C6298C
	private static PredefinedMethodInfo GetMethInfo(PREDEFMETH method) { }

	// RVA: 0x1C607F8 Offset: 0x1C607F8 VA: 0x1C607F8
	private static PredefinedName GetMethPredefName(PREDEFMETH method) { }

	// RVA: 0x1C6095C Offset: 0x1C6095C VA: 0x1C6095C
	private static PredefinedType GetMethPredefType(PREDEFMETH method) { }

	// RVA: 0x1C62800 Offset: 0x1C62800 VA: 0x1C62800
	private static bool IsMethStatic(PREDEFMETH method) { }

	// RVA: 0x1C6287C Offset: 0x1C6287C VA: 0x1C6287C
	private static bool IsMethVirtual(PREDEFMETH method) { }

	// RVA: 0x1C6278C Offset: 0x1C6278C VA: 0x1C6278C
	private static ACCESS GetMethAccess(PREDEFMETH method) { }

	// RVA: 0x1C62718 Offset: 0x1C62718 VA: 0x1C62718
	private static int GetMethTyVars(PREDEFMETH method) { }

	// RVA: 0x1C626A4 Offset: 0x1C626A4 VA: 0x1C626A4
	private static int[] GetMethSignature(PREDEFMETH method) { }

	// RVA: 0x1C62A20 Offset: 0x1C62A20 VA: 0x1C62A20
	private static void .cctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
