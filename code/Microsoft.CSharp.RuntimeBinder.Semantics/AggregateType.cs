// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 373977-374039

internal sealed class AggregateType : CType // TypeDefIndex: 6660
{
	// Fields
	private TypeArray _pTypeArgsThis; // 0x30
	private TypeArray _pTypeArgsAll; // 0x38
	private AggregateSymbol _pOwningAggregate; // 0x40
	private AggregateType _baseType; // 0x48
	private TypeArray _ifacesAll; // 0x50
	private TypeArray _winrtifacesAll; // 0x58
	public bool fConstraintsChecked; // 0x60
	public bool fConstraintError; // 0x61
	public bool fAllHidden; // 0x62
	public bool fDiffHidden; // 0x63
	public AggregateType outerType; // 0x68

	// Properties
	public IEnumerable<AggregateType> TypeHierarchy { get; }

	// Methods

	// RVA: 0x1B937FC Offset: 0x1B937FC VA: 0x1B937FC
	public void SetOwningAggregate(AggregateSymbol agg) { }

	// RVA: 0x1B93804 Offset: 0x1B93804 VA: 0x1B93804
	public AggregateSymbol GetOwningAggregate() { }

	// RVA: 0x1B9380C Offset: 0x1B9380C VA: 0x1B9380C
	public AggregateType GetBaseClass() { }

	[IteratorStateMachineAttribute] // RVA: 0xE12398 Offset: 0xE12398 VA: 0xE12398
	// RVA: 0x1B8F840 Offset: 0x1B8F840 VA: 0x1B8F840
	public IEnumerable<AggregateType> get_TypeHierarchy() { }

	// RVA: 0x1B938EC Offset: 0x1B938EC VA: 0x1B938EC
	public void SetTypeArgsThis(TypeArray pTypeArgsThis) { }

	// RVA: 0x1B939B8 Offset: 0x1B939B8 VA: 0x1B939B8
	private void SetTypeArgsAll(TypeArray outerTypeArgs) { }

	// RVA: 0x1B93A04 Offset: 0x1B93A04 VA: 0x1B93A04
	public TypeArray GetTypeArgsThis() { }

	// RVA: 0x1B93A0C Offset: 0x1B93A0C VA: 0x1B93A0C
	public TypeArray GetTypeArgsAll() { }

	// RVA: 0x1B93A14 Offset: 0x1B93A14 VA: 0x1B93A14
	public TypeArray GetIfacesAll() { }

	// RVA: 0x1B8F8C0 Offset: 0x1B8F8C0 VA: 0x1B8F8C0
	public TypeArray GetWinRTCollectionIfacesAll(SymbolLoader pSymbolLoader) { }

	// RVA: 0x1B93A7C Offset: 0x1B93A7C VA: 0x1B93A7C
	public TypeArray GetDelegateParameters(SymbolLoader pSymbolLoader) { }

	// RVA: 0x1B93B04 Offset: 0x1B93B04 VA: 0x1B93B04
	public CType GetDelegateReturnType(SymbolLoader pSymbolLoader) { }

	// RVA: 0x1B93B8C Offset: 0x1B93B8C VA: 0x1B93B8C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE10F8C Offset: 0xE10F8C VA: 0xE10F8C
