// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371921-372060

internal sealed class SymbolLoader // TypeDefIndex: 6612
{
	// Fields
	private readonly NameManager _nameManager; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE11264 Offset: 0xE11264 VA: 0xE11264
	private readonly PredefinedMembers <PredefinedMembers>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE11274 Offset: 0xE11274 VA: 0xE11274
	private readonly GlobalSymbolContext <GlobalSymbolContext>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE11284 Offset: 0xE11284 VA: 0xE11284
	private readonly ErrorHandling <ErrorContext>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE11294 Offset: 0xE11294 VA: 0xE11294
	private SymbolTable <RuntimeBinderSymbolTable>k__BackingField; // 0x30

	// Properties
	public PredefinedMembers PredefinedMembers { get; }
	private GlobalSymbolContext GlobalSymbolContext { get; }
	public ErrorHandling ErrorContext { get; }
	public SymbolTable RuntimeBinderSymbolTable { get; set; }
	public TypeManager TypeManager { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE11C08 Offset: 0xE11C08 VA: 0xE11C08
	// RVA: 0x1C68CBC Offset: 0x1C68CBC VA: 0x1C68CBC
	public PredefinedMembers get_PredefinedMembers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11C18 Offset: 0xE11C18 VA: 0xE11C18
	// RVA: 0x1C68CC4 Offset: 0x1C68CC4 VA: 0x1C68CC4
	private GlobalSymbolContext get_GlobalSymbolContext() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11C28 Offset: 0xE11C28 VA: 0xE11C28
	// RVA: 0x1C68CCC Offset: 0x1C68CCC VA: 0x1C68CCC
	public ErrorHandling get_ErrorContext() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11C38 Offset: 0xE11C38 VA: 0xE11C38
	// RVA: 0x1C68CD4 Offset: 0x1C68CD4 VA: 0x1C68CD4
	public SymbolTable get_RuntimeBinderSymbolTable() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11C48 Offset: 0xE11C48 VA: 0xE11C48
	// RVA: 0x1C68CDC Offset: 0x1C68CDC VA: 0x1C68CDC
	private void set_RuntimeBinderSymbolTable(SymbolTable value) { }

	// RVA: 0x1C68CE4 Offset: 0x1C68CE4 VA: 0x1C68CE4
	public void .ctor() { }

	// RVA: 0x1C68DC8 Offset: 0x1C68DC8 VA: 0x1C68DC8
	public ErrorHandling GetErrorContext() { }

	// RVA: 0x1C68DD0 Offset: 0x1C68DD0 VA: 0x1C68DD0
	public GlobalSymbolContext GetGlobalSymbolContext() { }

	// RVA: 0x1C68DD8 Offset: 0x1C68DD8 VA: 0x1C68DD8
	public MethodSymbol LookupInvokeMeth(AggregateSymbol pAggDel) { }

	// RVA: 0x1C68EB0 Offset: 0x1C68EB0 VA: 0x1C68EB0
	public NameManager GetNameManager() { }

	// RVA: 0x1C68EB8 Offset: 0x1C68EB8 VA: 0x1C68EB8
	public PredefinedTypes GetPredefindTypes() { }

	// RVA: 0x1C610EC Offset: 0x1C610EC VA: 0x1C610EC
	public TypeManager GetTypeManager() { }

	// RVA: 0x1C68ED4 Offset: 0x1C68ED4 VA: 0x1C68ED4
	public TypeManager get_TypeManager() { }

	// RVA: 0x1C68EF0 Offset: 0x1C68EF0 VA: 0x1C68EF0
	public PredefinedMembers getPredefinedMembers() { }

	// RVA: 0x1C61130 Offset: 0x1C61130 VA: 0x1C61130
	public BSYMMGR getBSymmgr() { }

	// RVA: 0x1C68EF8 Offset: 0x1C68EF8 VA: 0x1C68EF8
	public SymFactory GetGlobalSymbolFactory() { }

	// RVA: 0x1C6114C Offset: 0x1C6114C VA: 0x1C6114C
	public AggregateSymbol GetPredefAgg(PredefinedType pt) { }

	// RVA: 0x1C68F2C Offset: 0x1C68F2C VA: 0x1C68F2C
	public AggregateType GetPredefindType(PredefinedType pt) { }

	// RVA: 0x1C62350 Offset: 0x1C62350 VA: 0x1C62350
	public Symbol LookupAggMember(Name name, AggregateSymbol agg, symbmask_t mask) { }

	// RVA: 0x1C62624 Offset: 0x1C62624 VA: 0x1C62624
	public Symbol LookupNextSym(Symbol sym, ParentSymbol parent, symbmask_t kindmask) { }

	// RVA: 0x1C68F4C Offset: 0x1C68F4C VA: 0x1C68F4C
	public AggregateType GetAggTypeSym(CType typeSym) { }

	// RVA: 0x1C69028 Offset: 0x1C69028 VA: 0x1C69028
	private bool IsBaseInterface(AggregateType atsDer, AggregateType pBase) { }

	// RVA: 0x1C6911C Offset: 0x1C6911C VA: 0x1C6911C
	public bool IsBaseClassOfClass(CType pDerived, CType pBase) { }

	// RVA: 0x1C6916C Offset: 0x1C6916C VA: 0x1C6916C
	private bool IsBaseClass(CType pDerived, CType pBase) { }

	// RVA: 0x1C6927C Offset: 0x1C6927C VA: 0x1C6927C
	private bool HasCovariantArrayConversion(ArrayType pSource, ArrayType pDest) { }

	// RVA: 0x1C69594 Offset: 0x1C69594 VA: 0x1C69594
	public bool HasIdentityOrImplicitReferenceConversion(CType pSource, CType pDest) { }

	// RVA: 0x1C690F4 Offset: 0x1C690F4 VA: 0x1C690F4
	private bool AreTypesEqualForConversion(CType pType1, CType pType2) { }

	// RVA: 0x1C69600 Offset: 0x1C69600 VA: 0x1C69600
	private bool HasArrayConversionToInterface(ArrayType pSource, CType pDest) { }

	// RVA: 0x1C692DC Offset: 0x1C692DC VA: 0x1C692DC
	private bool HasImplicitReferenceConversion(CType pSource, CType pDest) { }

	// RVA: 0x1C69758 Offset: 0x1C69758 VA: 0x1C69758
	private bool HasAnyBaseInterfaceConversion(CType pDerived, CType pBase) { }

	// RVA: 0x1C698B8 Offset: 0x1C698B8 VA: 0x1C698B8
	private bool HasInterfaceConversion(AggregateType pSource, AggregateType pDest) { }

	// RVA: 0x1C698BC Offset: 0x1C698BC VA: 0x1C698BC
	private bool HasDelegateConversion(AggregateType pSource, AggregateType pDest) { }

	// RVA: 0x1C698C0 Offset: 0x1C698C0 VA: 0x1C698C0
	private bool HasVariantConversion(AggregateType pSource, AggregateType pDest) { }

	// RVA: 0x1C69AC8 Offset: 0x1C69AC8 VA: 0x1C69AC8
	public bool HasImplicitBoxingConversion(CType pSource, CType pDest) { }

	// RVA: 0x1C69BB8 Offset: 0x1C69BB8 VA: 0x1C69BB8
	public bool HasBaseConversion(CType pSource, CType pDest) { }

	// RVA: 0x1C69C74 Offset: 0x1C69C74 VA: 0x1C69C74
	public bool IsBaseAggregate(AggregateSymbol derived, AggregateSymbol base) { }

	// RVA: 0x1C69DB0 Offset: 0x1C69DB0 VA: 0x1C69DB0
	internal void SetSymbolTable(SymbolTable symbolTable) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
