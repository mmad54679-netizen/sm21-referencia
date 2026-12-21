// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374783-374847

internal sealed class TypeParameterType : CType // TypeDefIndex: 6681
{
	// Fields
	private TypeParameterSymbol _pTypeParameterSymbol; // 0x30

	// Properties
	public bool Covariant { get; }
	public bool Invariant { get; }
	public bool Contravariant { get; }

	// Methods

	// RVA: 0x1C6DDBC Offset: 0x1C6DDBC VA: 0x1C6DDBC
	public TypeParameterSymbol GetTypeParameterSymbol() { }

	// RVA: 0x1C6DDC4 Offset: 0x1C6DDC4 VA: 0x1C6DDC4
	public void SetTypeParameterSymbol(TypeParameterSymbol pTypePArameterSymbol) { }

	// RVA: 0x1C6DDCC Offset: 0x1C6DDCC VA: 0x1C6DDCC
	public ParentSymbol GetOwningSymbol() { }

	// RVA: 0x1C69A90 Offset: 0x1C69A90 VA: 0x1C69A90
	public bool get_Covariant() { }

	// RVA: 0x1C69A5C Offset: 0x1C69A5C VA: 0x1C69A5C
	public bool get_Invariant() { }

	// RVA: 0x1C69AAC Offset: 0x1C69AAC VA: 0x1C69AAC
	public bool get_Contravariant() { }

	// RVA: 0x1C6DDE8 Offset: 0x1C6DDE8 VA: 0x1C6DDE8
	public bool IsValueType() { }

	// RVA: 0x1C6DE08 Offset: 0x1C6DE08 VA: 0x1C6DE08
	public bool IsReferenceType() { }

	// RVA: 0x1C6DE28 Offset: 0x1C6DE28 VA: 0x1C6DE28
	public bool IsNonNullableValueType() { }

	// RVA: 0x1C6AB08 Offset: 0x1C6AB08 VA: 0x1C6AB08
	public bool HasNewConstraint() { }

	// RVA: 0x1C6A96C Offset: 0x1C6A96C VA: 0x1C6A96C
	public bool HasRefConstraint() { }

	// RVA: 0x1C6A9B0 Offset: 0x1C6A9B0 VA: 0x1C6A9B0
	public bool HasValConstraint() { }

	// RVA: 0x1C6DE48 Offset: 0x1C6DE48 VA: 0x1C6DE48
	public bool IsMethodTypeParameter() { }

	// RVA: 0x1C6DE64 Offset: 0x1C6DE64 VA: 0x1C6DE64
	public int GetIndexInOwnParameters() { }

	// RVA: 0x1C6CF14 Offset: 0x1C6CF14 VA: 0x1C6CF14
	public int GetIndexInTotalParameters() { }

	// RVA: 0x1C6A98C Offset: 0x1C6A98C VA: 0x1C6A98C
	public TypeArray GetBounds() { }

	// RVA: 0x1C6AC50 Offset: 0x1C6AC50 VA: 0x1C6AC50
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
