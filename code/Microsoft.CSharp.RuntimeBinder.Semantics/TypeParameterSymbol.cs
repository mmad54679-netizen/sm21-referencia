// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372216-372291

internal sealed class TypeParameterSymbol : Symbol // TypeDefIndex: 6618
{
	// Fields
	private bool _bIsMethodTypeParameter; // 0x38
	private SpecCons _constraints; // 0x3C
	private TypeParameterType _pTypeParameterType; // 0x40
	private int _nIndexInOwnParameters; // 0x48
	private int _nIndexInTotalParameters; // 0x4C
	private TypeArray _pBounds; // 0x50
	public bool Covariant; // 0x58
	public bool Contravariant; // 0x59

	// Properties
	public bool Invariant { get; }

	// Methods

	// RVA: 0x1C6DCF8 Offset: 0x1C6DCF8 VA: 0x1C6DCF8
	public bool get_Invariant() { }

	// RVA: 0x1C6DD18 Offset: 0x1C6DD18 VA: 0x1C6DD18
	public void SetTypeParameterType(TypeParameterType pType) { }

	// RVA: 0x1C6DD20 Offset: 0x1C6DD20 VA: 0x1C6DD20
	public TypeParameterType GetTypeParameterType() { }

	// RVA: 0x1C6DD28 Offset: 0x1C6DD28 VA: 0x1C6DD28
	public bool IsMethodTypeParameter() { }

	// RVA: 0x1C6DD30 Offset: 0x1C6DD30 VA: 0x1C6DD30
	public void SetIsMethodTypeParameter(bool b) { }

	// RVA: 0x1C6DD3C Offset: 0x1C6DD3C VA: 0x1C6DD3C
	public int GetIndexInOwnParameters() { }

	// RVA: 0x1C6DD44 Offset: 0x1C6DD44 VA: 0x1C6DD44
	public void SetIndexInOwnParameters(int index) { }

	// RVA: 0x1C6DD4C Offset: 0x1C6DD4C VA: 0x1C6DD4C
	public int GetIndexInTotalParameters() { }

	// RVA: 0x1C6DD54 Offset: 0x1C6DD54 VA: 0x1C6DD54
	public void SetIndexInTotalParameters(int index) { }

	// RVA: 0x1C6DD5C Offset: 0x1C6DD5C VA: 0x1C6DD5C
	public void SetBounds(TypeArray pBounds) { }

	// RVA: 0x1C6DD64 Offset: 0x1C6DD64 VA: 0x1C6DD64
	public TypeArray GetBounds() { }

	// RVA: 0x1C6DD6C Offset: 0x1C6DD6C VA: 0x1C6DD6C
	public void SetConstraints(SpecCons constraints) { }

	// RVA: 0x1C6DD74 Offset: 0x1C6DD74 VA: 0x1C6DD74
	public bool IsValueType() { }

	// RVA: 0x1C6DD80 Offset: 0x1C6DD80 VA: 0x1C6DD80
	public bool IsReferenceType() { }

	// RVA: 0x1C6DD8C Offset: 0x1C6DD8C VA: 0x1C6DD8C
	public bool IsNonNullableValueType() { }

	// RVA: 0x1C6DD98 Offset: 0x1C6DD98 VA: 0x1C6DD98
	public bool HasNewConstraint() { }

	// RVA: 0x1C6DDA4 Offset: 0x1C6DDA4 VA: 0x1C6DDA4
	public bool HasRefConstraint() { }

	// RVA: 0x1C6DDB0 Offset: 0x1C6DDB0 VA: 0x1C6DDB0
	public bool HasValConstraint() { }

	// RVA: 0x1C6778C Offset: 0x1C6778C VA: 0x1C6778C
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
