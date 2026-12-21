// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374892-374951

internal sealed class TypeTable // TypeDefIndex: 6683
{
	// Fields
	private readonly Dictionary<KeyPair<AggregateSymbol, Name>, AggregateType> _pAggregateTable; // 0x10
	private readonly Dictionary<KeyPair<CType, Name>, ArrayType> _pArrayTable; // 0x18
	private readonly Dictionary<KeyPair<CType, Name>, ParameterModifierType> _pParameterModifierTable; // 0x20
	private readonly Dictionary<Name, ErrorType> _pErrorWithNamespaceParentTable; // 0x28
	private readonly Dictionary<CType, PointerType> _pPointerTable; // 0x30
	private readonly Dictionary<CType, NullableType> _pNullableTable; // 0x38
	private readonly Dictionary<TypeParameterSymbol, TypeParameterType> _pTypeParameterTable; // 0x40

	// Methods

	// RVA: 0x1C6B24C Offset: 0x1C6B24C VA: 0x1C6B24C
	public void .ctor() { }

	// RVA: 0x1C6B780 Offset: 0x1C6B780 VA: 0x1C6B780
	public AggregateType LookupAggregate(Name pName, AggregateSymbol pAggregate) { }

	// RVA: 0x1C6B82C Offset: 0x1C6B82C VA: 0x1C6B82C
	public void InsertAggregate(Name pName, AggregateSymbol pAggregateSymbol, AggregateType pAggregate) { }

	// RVA: 0x1C6BF1C Offset: 0x1C6BF1C VA: 0x1C6BF1C
	public ErrorType LookupError(Name pName) { }

	// RVA: 0x1C6BF9C Offset: 0x1C6BF9C VA: 0x1C6BF9C
	public void InsertError(Name pName, ErrorType pError) { }

	// RVA: 0x1C6B42C Offset: 0x1C6B42C VA: 0x1C6B42C
	public ArrayType LookupArray(Name pName, CType pElementType) { }

	// RVA: 0x1C6B4D8 Offset: 0x1C6B4D8 VA: 0x1C6B4D8
	public void InsertArray(Name pName, CType pElementType, ArrayType pArray) { }

	// RVA: 0x1C6BC84 Offset: 0x1C6BC84 VA: 0x1C6BC84
	public ParameterModifierType LookupParameterModifier(Name pName, CType pElementType) { }

	// RVA: 0x1C6BD30 Offset: 0x1C6BD30 VA: 0x1C6BD30
	public void InsertParameterModifier(Name pName, CType pElementType, ParameterModifierType pParameterModifier) { }

	// RVA: 0x1C6B9A8 Offset: 0x1C6B9A8 VA: 0x1C6B9A8
	public PointerType LookupPointer(CType pElementType) { }

	// RVA: 0x1C6BA28 Offset: 0x1C6BA28 VA: 0x1C6BA28
	public void InsertPointer(CType pElementType, PointerType pPointer) { }

	// RVA: 0x1C6BB94 Offset: 0x1C6BB94 VA: 0x1C6BB94
	public NullableType LookupNullable(CType pUnderlyingType) { }

	// RVA: 0x1C6BC14 Offset: 0x1C6BC14 VA: 0x1C6BC14
	public void InsertNullable(CType pUnderlyingType, NullableType pNullable) { }

	// RVA: 0x1C6D248 Offset: 0x1C6D248 VA: 0x1C6D248
	public TypeParameterType LookupTypeParameter(TypeParameterSymbol pTypeParameterSymbol) { }

	// RVA: 0x1C6D2C8 Offset: 0x1C6D2C8 VA: 0x1C6D2C8
	public void InsertTypeParameter(TypeParameterSymbol pTypeParameterSymbol, TypeParameterType pTypeParameter) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
