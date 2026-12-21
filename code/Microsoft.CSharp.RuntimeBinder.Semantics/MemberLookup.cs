// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 370348-370426

internal sealed class MemberLookup // TypeDefIndex: 6573
{
	// Fields
	private CSemanticChecker _pSemanticChecker; // 0x10
	private SymbolLoader _pSymbolLoader; // 0x18
	private CType _typeSrc; // 0x20
	private Expr _obj; // 0x28
	private CType _typeQual; // 0x30
	private ParentSymbol _symWhere; // 0x38
	private Name _name; // 0x40
	private int _arity; // 0x48
	private MemLookFlags _flags; // 0x4C
	private CMemberLookupResults _results; // 0x50
	private readonly List<AggregateType> _rgtypeStart; // 0x58
	private List<AggregateType> _prgtype; // 0x60
	private int _csym; // 0x68
	private readonly SymWithType _swtFirst; // 0x70
	private readonly List<MethPropWithType> _methPropWithTypeList; // 0x78
	private readonly SymWithType _swtAmbig; // 0x80
	private readonly SymWithType _swtInaccess; // 0x88
	private readonly SymWithType _swtBad; // 0x90
	private readonly SymWithType _swtBogus; // 0x98
	private readonly SymWithType _swtBadArity; // 0xA0
	private SymWithType _swtAmbigWarn; // 0xA8
	private readonly SymWithType _swtOverride; // 0xB0
	private bool _fMulti; // 0xB8

	// Methods

	// RVA: 0x20C1908 Offset: 0x20C1908 VA: 0x20C1908
	private void RecordType(AggregateType type, Symbol sym) { }

	// RVA: 0x20C1A14 Offset: 0x20C1A14 VA: 0x20C1A14
	private bool SearchSingleType(AggregateType typeCur, out bool pfHideByName) { }

	// RVA: 0x20C2300 Offset: 0x20C2300 VA: 0x20C2300
	private bool IsDynamicMember(Symbol sym) { }

	// RVA: 0x20C267C Offset: 0x20C267C VA: 0x20C267C
	private bool LookupInClass(AggregateType typeStart, ref AggregateType ptypeEnd) { }

	// RVA: 0x20C2730 Offset: 0x20C2730 VA: 0x20C2730
	private bool LookupInInterfaces(AggregateType typeStart, TypeArray types) { }

	// RVA: 0x20C29B8 Offset: 0x20C29B8 VA: 0x20C29B8
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x20C29C0 Offset: 0x20C29C0 VA: 0x20C29C0
	private CSemanticChecker GetSemanticChecker() { }

	// RVA: 0x20C29C8 Offset: 0x20C29C8 VA: 0x20C29C8
	private ErrorHandling GetErrorContext() { }

	// RVA: 0x20C29E4 Offset: 0x20C29E4 VA: 0x20C29E4
	private RuntimeBinderException ReportBogus(SymWithType swt) { }

	// RVA: 0x20C22A8 Offset: 0x20C22A8 VA: 0x20C22A8
	private bool IsDelegateType(CType pSrcType, AggregateType pAggType) { }

	// RVA: 0x20C2D5C Offset: 0x20C2D5C VA: 0x20C2D5C
	public void .ctor() { }

	// RVA: 0x20C2EC8 Offset: 0x20C2EC8 VA: 0x20C2EC8
	public bool Lookup(CSemanticChecker checker, CType typeSrc, Expr obj, ParentSymbol symWhere, Name name, int arity, MemLookFlags flags) { }

	// RVA: 0x20C3214 Offset: 0x20C3214 VA: 0x20C3214
	private bool FError() { }

	// RVA: 0x20C3258 Offset: 0x20C3258 VA: 0x20C3258
	public SymWithType SwtFirst() { }

	// RVA: 0x20C3188 Offset: 0x20C3188 VA: 0x20C3188
	private TypeArray GetAllTypes() { }

	// RVA: 0x20C3260 Offset: 0x20C3260 VA: 0x20C3260
	public Exception ReportErrors() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
