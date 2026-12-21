// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374324-374474

internal abstract class CType // TypeDefIndex: 6673
{
	// Fields
	private TypeKind _typeKind; // 0x10
	private Name _pName; // 0x18
	private bool _fHasErrors; // 0x20
	private Type _associatedSystemType; // 0x28

	// Properties
	public Type AssociatedSystemType { get; }

	// Methods

	// RVA: 0x1CC55B0 Offset: 0x1CC55B0 VA: 0x1CC55B0
	public bool IsWindowsRuntimeType() { }

	// RVA: 0x1CC5664 Offset: 0x1CC5664 VA: 0x1CC5664
	public bool IsCollectionType() { }

	// RVA: 0x1CC55D8 Offset: 0x1CC55D8 VA: 0x1CC55D8
	public Type get_AssociatedSystemType() { }

	// RVA: 0x1CC5B68 Offset: 0x1CC5B68 VA: 0x1CC5B68
	private static Type CalculateAssociatedSystemType(CType src) { }

	// RVA: 0x1CC5EF4 Offset: 0x1CC5EF4 VA: 0x1CC5EF4
	private static Type CalculateAssociatedSystemTypeForAggregate(AggregateType aggtype) { }

	// RVA: 0x1CC60F0 Offset: 0x1CC60F0 VA: 0x1CC60F0
	public TypeKind GetTypeKind() { }

	// RVA: 0x1CC60F8 Offset: 0x1CC60F8 VA: 0x1CC60F8
	public void SetTypeKind(TypeKind kind) { }

	// RVA: 0x1CC6100 Offset: 0x1CC6100 VA: 0x1CC6100
	public Name GetName() { }

	// RVA: 0x1CC6108 Offset: 0x1CC6108 VA: 0x1CC6108
	public void SetName(Name pName) { }

	// RVA: 0x1CC6110 Offset: 0x1CC6110 VA: 0x1CC6110
	public CType GetBaseOrParameterOrElementType() { }

	// RVA: 0x1CC61F0 Offset: 0x1CC61F0 VA: 0x1CC61F0
	public void InitFromParent() { }

	// RVA: 0x1CC6220 Offset: 0x1CC6220 VA: 0x1CC6220
	public bool HasErrors() { }

	// RVA: 0x1CC6228 Offset: 0x1CC6228 VA: 0x1CC6228
	public void SetErrors(bool fHasErrors) { }

	// RVA: 0x1CC6234 Offset: 0x1CC6234 VA: 0x1CC6234
	public FUNDTYPE fundType() { }

	// RVA: 0x1CC63C0 Offset: 0x1CC63C0 VA: 0x1CC63C0
	public ConstValKind constValKind() { }

	// RVA: 0x1CC65B4 Offset: 0x1CC65B4 VA: 0x1CC65B4
	public CType underlyingType() { }

	// RVA: 0x1CC6640 Offset: 0x1CC6640 VA: 0x1CC6640
	public CType GetNakedType(bool fStripNub) { }

	// RVA: 0x1CC668C Offset: 0x1CC668C VA: 0x1CC668C
	private AggregateSymbol GetNakedAgg(bool fStripNub) { }

	// RVA: 0x1CC6354 Offset: 0x1CC6354 VA: 0x1CC6354
	public AggregateSymbol getAggregate() { }

	// RVA: 0x1CC6714 Offset: 0x1CC6714 VA: 0x1CC6714 Slot: 4
	public virtual CType StripNubs() { }

	// RVA: 0x1CC6718 Offset: 0x1CC6718 VA: 0x1CC6718 Slot: 5
	public virtual CType StripNubs(out bool wasNullable) { }

	// RVA: 0x1CC6720 Offset: 0x1CC6720 VA: 0x1CC6720
	public bool isDelegateType() { }

	// RVA: 0x1CC67A0 Offset: 0x1CC67A0 VA: 0x1CC67A0
	public bool isSimpleType() { }

	// RVA: 0x1CC683C Offset: 0x1CC683C VA: 0x1CC683C
	public bool isSimpleOrEnum() { }

	// RVA: 0x1CC68F4 Offset: 0x1CC68F4 VA: 0x1CC68F4
	public bool isSimpleOrEnumOrString() { }

	// RVA: 0x1CC6490 Offset: 0x1CC6490 VA: 0x1CC6490
	private bool isPointerLike() { }

	// RVA: 0x1CC6A08 Offset: 0x1CC6A08 VA: 0x1CC6A08
	public bool isNumericType() { }

	// RVA: 0x1CC6AA4 Offset: 0x1CC6AA4 VA: 0x1CC6AA4
	public bool isStructOrEnum() { }

	// RVA: 0x1CC6B60 Offset: 0x1CC6B60 VA: 0x1CC6B60
	public bool isStructType() { }

	// RVA: 0x1CC6874 Offset: 0x1CC6874 VA: 0x1CC6874
	public bool isEnumType() { }

	// RVA: 0x1CC6C00 Offset: 0x1CC6C00 VA: 0x1CC6C00
	public bool isInterfaceType() { }

	// RVA: 0x1CC6C80 Offset: 0x1CC6C80 VA: 0x1CC6C80
	public bool isClassType() { }

	// RVA: 0x1CC6D00 Offset: 0x1CC6D00 VA: 0x1CC6D00
	public AggregateType underlyingEnumType() { }

	// RVA: 0x1CC6D20 Offset: 0x1CC6D20 VA: 0x1CC6D20
	public bool isUnsigned() { }

	// RVA: 0x1CC6DF8 Offset: 0x1CC6DF8 VA: 0x1CC6DF8
	public bool isUnsafe() { }

	// RVA: 0x1CC693C Offset: 0x1CC693C VA: 0x1CC693C
	public bool isPredefType(PredefinedType pt) { }

	// RVA: 0x1CC6514 Offset: 0x1CC6514 VA: 0x1CC6514
	public bool isPredefined() { }

	// RVA: 0x1CC6594 Offset: 0x1CC6594 VA: 0x1CC6594
	public PredefinedType getPredefType() { }

	// RVA: 0x1CC6EA0 Offset: 0x1CC6EA0 VA: 0x1CC6EA0
	public bool isStaticClass() { }

	// RVA: 0x1CC6EC8 Offset: 0x1CC6EC8 VA: 0x1CC6EC8
	public CType GetDelegateTypeOfPossibleExpression() { }

	// RVA: 0x1CC6F60 Offset: 0x1CC6F60 VA: 0x1CC6F60
	public bool IsValType() { }

	// RVA: 0x1CC7030 Offset: 0x1CC7030 VA: 0x1CC7030
	public bool IsNonNubValType() { }

	// RVA: 0x1CC70F0 Offset: 0x1CC70F0 VA: 0x1CC70F0
	public bool IsRefType() { }

	// RVA: 0x1CC71D0 Offset: 0x1CC71D0 VA: 0x1CC71D0
	public bool IsNeverSameType() { }

	// RVA: 0x1CC7278 Offset: 0x1CC7278 VA: 0x1CC7278
	protected void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
[DefaultMemberAttribute] // RVA: 0xE10F9C Offset: 0xE10F9C VA: 0xE10F9C
