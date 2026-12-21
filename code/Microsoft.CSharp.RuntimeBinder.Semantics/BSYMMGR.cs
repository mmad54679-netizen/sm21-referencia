// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372061-372130

internal sealed class BSYMMGR // TypeDefIndex: 6613
{
	// Fields
	public PropertySymbol propNubValue; // 0x10
	public MethodSymbol methNubCtor; // 0x18
	private readonly SymFactory _symFactory; // 0x20
	private readonly NamespaceSymbol _rootNS; // 0x28
	private NameManager m_nameTable; // 0x30
	private SYMTBL tableGlobal; // 0x38
	private Dictionary<BSYMMGR.TypeArrayKey, TypeArray> tableTypeArrays; // 0x40
	private static readonly TypeArray s_taEmpty; // 0x0

	// Methods

	// RVA: 0x1B93EB4 Offset: 0x1B93EB4 VA: 0x1B93EB4
	public void .ctor(NameManager nameMgr) { }

	// RVA: 0x1B94218 Offset: 0x1B94218 VA: 0x1B94218
	public NameManager GetNameManager() { }

	// RVA: 0x1B94220 Offset: 0x1B94220 VA: 0x1B94220
	public SYMTBL GetSymbolTable() { }

	// RVA: 0x1B94228 Offset: 0x1B94228 VA: 0x1B94228
	public static TypeArray EmptyTypeArray() { }

	// RVA: 0x1B94290 Offset: 0x1B94290 VA: 0x1B94290
	public NamespaceSymbol GetRootNS() { }

	// RVA: 0x1B94298 Offset: 0x1B94298 VA: 0x1B94298
	public BetterType CompareTypes(TypeArray ta1, TypeArray ta2) { }

	// RVA: 0x1B944C0 Offset: 0x1B944C0 VA: 0x1B944C0
	public SymFactory GetSymFactory() { }

	// RVA: 0x1B941FC Offset: 0x1B941FC VA: 0x1B941FC
	public Symbol LookupGlobalSymCore(Name name, ParentSymbol parent, symbmask_t kindmask) { }

	// RVA: 0x1B944C8 Offset: 0x1B944C8 VA: 0x1B944C8
	public Symbol LookupAggMember(Name name, AggregateSymbol agg, symbmask_t mask) { }

	// RVA: 0x1B944E4 Offset: 0x1B944E4 VA: 0x1B944E4
	public static Symbol LookupNextSym(Symbol sym, ParentSymbol parent, symbmask_t kindmask) { }

	// RVA: 0x1B9452C Offset: 0x1B9452C VA: 0x1B9452C
	public Name GetNameFromPtrs(object u1, object u2) { }

	// RVA: 0x1B94110 Offset: 0x1B94110 VA: 0x1B94110
	private AssemblyQualifiedNamespaceSymbol GetNsAid(NamespaceSymbol ns) { }

	// RVA: 0x1B8FB60 Offset: 0x1B8FB60 VA: 0x1B8FB60
	public TypeArray AllocParams(int ctype, CType[] prgtype) { }

	// RVA: 0x1B946C0 Offset: 0x1B946C0 VA: 0x1B946C0
	public TypeArray AllocParams(int ctype, TypeArray array, int offset) { }

	// RVA: 0x1B8FA34 Offset: 0x1B8FA34 VA: 0x1B8FA34
	public TypeArray AllocParams(CType[] types) { }

	// RVA: 0x1B94800 Offset: 0x1B94800 VA: 0x1B94800
	private TypeArray ConcatParams(CType[] prgtype1, CType[] prgtype2) { }

	// RVA: 0x1B948BC Offset: 0x1B948BC VA: 0x1B948BC
	public TypeArray ConcatParams(TypeArray pta1, TypeArray pta2) { }

	// RVA: 0x1B948E0 Offset: 0x1B948E0 VA: 0x1B948E0
	private static void .cctor() { }
}

// Namespace: 
