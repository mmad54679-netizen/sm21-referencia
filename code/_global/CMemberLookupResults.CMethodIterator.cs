// namespace: (global)
// kind: class
// source: dump.cs lines 370451-370512

public class CMemberLookupResults.CMethodIterator // TypeDefIndex: 6575
{
	// Fields
	private SymbolLoader _pSymbolLoader; // 0x10
	private CSemanticChecker _pSemanticChecker; // 0x18
	private AggregateType _pCurrentType; // 0x20
	private MethodOrPropertySymbol _pCurrentSym; // 0x28
	private AggregateDeclaration _pContext; // 0x30
	private TypeArray _pContainingTypes; // 0x38
	private CType _pQualifyingType; // 0x40
	private Name _pName; // 0x48
	private int _nArity; // 0x50
	private symbmask_t _mask; // 0x58
	private EXPRFLAG _flags; // 0x60
	private int _nCurrentTypeCount; // 0x64
	private bool _bIsCheckingInstanceMethods; // 0x68
	private bool _bAtEnd; // 0x69
	private bool _bAllowBogusAndInaccessible; // 0x6A
	private bool _bCurrentSymIsBogus; // 0x6B
	private bool _bCurrentSymIsInaccessible; // 0x6C
	private bool _bcanIncludeExtensionsInResults; // 0x6D

	// Methods

	// RVA: 0x1B954D8 Offset: 0x1B954D8 VA: 0x1B954D8
	public void .ctor(CSemanticChecker checker, SymbolLoader symLoader, Name name, TypeArray containingTypes, CType object, CType qualifyingType, AggregateDeclaration context, bool allowBogusAndInaccessible, bool allowExtensionMethods, int arity, EXPRFLAG flags, symbmask_t mask) { }

	// RVA: 0x1B95594 Offset: 0x1B95594 VA: 0x1B95594
	public MethodOrPropertySymbol GetCurrentSymbol() { }

	// RVA: 0x1B9559C Offset: 0x1B9559C VA: 0x1B9559C
	public AggregateType GetCurrentType() { }

	// RVA: 0x1B955A4 Offset: 0x1B955A4 VA: 0x1B955A4
	public bool IsCurrentSymbolInaccessible() { }

	// RVA: 0x1B955AC Offset: 0x1B955AC VA: 0x1B955AC
	public bool IsCurrentSymbolBogus() { }

	// RVA: 0x1B955B4 Offset: 0x1B955B4 VA: 0x1B955B4
	public bool MoveNext(bool canIncludeExtensionsInResults) { }

	// RVA: 0x1B9586C Offset: 0x1B9586C VA: 0x1B9586C
	public bool AtEnd() { }

	// RVA: 0x1B9587C Offset: 0x1B9587C VA: 0x1B9587C
	private CSemanticChecker GetSemanticChecker() { }

	// RVA: 0x1B95884 Offset: 0x1B95884 VA: 0x1B95884
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x1B9588C Offset: 0x1B9588C VA: 0x1B9588C
	public bool CanUseCurrentSymbol() { }

	// RVA: 0x1B95728 Offset: 0x1B95728 VA: 0x1B95728
	private bool FindNextMethod() { }

	// RVA: 0x1B95650 Offset: 0x1B95650 VA: 0x1B95650
	private bool FindNextTypeForInstanceMethods() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
