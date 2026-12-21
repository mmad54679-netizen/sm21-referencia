// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374506-374547

internal sealed class TypeFactory // TypeDefIndex: 6675
{
	// Methods

	// RVA: 0x1C6AB28 Offset: 0x1C6AB28 VA: 0x1C6AB28
	public AggregateType CreateAggregateType(Name name, AggregateSymbol parent, TypeArray typeArgsThis, AggregateType outerType) { }

	// RVA: 0x1C6ABCC Offset: 0x1C6ABCC VA: 0x1C6ABCC
	public TypeParameterType CreateTypeParameter(TypeParameterSymbol pSymbol) { }

	// RVA: 0x1C6AC58 Offset: 0x1C6AC58 VA: 0x1C6AC58
	public VoidType CreateVoid() { }

	// RVA: 0x1C6ACCC Offset: 0x1C6ACCC VA: 0x1C6ACCC
	public NullType CreateNull() { }

	// RVA: 0x1C6AD38 Offset: 0x1C6AD38 VA: 0x1C6AD38
	public MethodGroupType CreateMethodGroup() { }

	// RVA: 0x1C6ADA4 Offset: 0x1C6ADA4 VA: 0x1C6ADA4
	public ArgumentListType CreateArgList() { }

	// RVA: 0x1C6AE10 Offset: 0x1C6AE10 VA: 0x1C6AE10
	public ErrorType CreateError(Name name, Name nameText, TypeArray typeArgs) { }

	// RVA: 0x1C6AE98 Offset: 0x1C6AE98 VA: 0x1C6AE98
	public ArrayType CreateArray(Name name, CType pElementType, int rank, bool isSZArray) { }

	// RVA: 0x1C6AF38 Offset: 0x1C6AF38 VA: 0x1C6AF38
	public PointerType CreatePointer(Name name, CType pReferentType) { }

	// RVA: 0x1C6AFBC Offset: 0x1C6AFBC VA: 0x1C6AFBC
	public ParameterModifierType CreateParameterModifier(Name name, CType pParameterType) { }

	// RVA: 0x1C6B040 Offset: 0x1C6B040 VA: 0x1C6B040
	public NullableType CreateNullable(Name name, CType pUnderlyingType, BSYMMGR symmgr, TypeManager typeManager) { }

	// RVA: 0x1C6B0D8 Offset: 0x1C6B0D8 VA: 0x1C6B0D8
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
