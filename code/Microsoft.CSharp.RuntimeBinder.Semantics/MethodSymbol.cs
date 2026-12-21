// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371552-371633

internal sealed class MethodSymbol : MethodOrPropertySymbol // TypeDefIndex: 6600
{
	// Fields
	private MethodKindEnum _methKind; // 0xB0
	private bool _inferenceMustFail; // 0xB4
	private bool _checkedInfMustFail; // 0xB5
	private MethodSymbol _convNext; // 0xB8
	private PropertySymbol _prop; // 0xC0
	private EventSymbol _evt; // 0xC8
	public bool isVirtual; // 0xD0
	public bool isAbstract; // 0xD1
	public bool isVarargs; // 0xD2
	public MemberInfo AssociatedMemberInfo; // 0xD8
	public TypeArray typeVars; // 0xE0

	// Methods

	// RVA: 0x20C3F10 Offset: 0x20C3F10 VA: 0x20C3F10
	public bool InferenceMustFail() { }

	// RVA: 0x20C072C Offset: 0x20C072C VA: 0x20C072C
	public bool IsConstructor() { }

	// RVA: 0x20C4048 Offset: 0x20C4048 VA: 0x20C4048
	public bool IsNullableConstructor() { }

	// RVA: 0x20C4104 Offset: 0x20C4104 VA: 0x20C4104
	public bool IsDestructor() { }

	// RVA: 0x20C2298 Offset: 0x20C2298 VA: 0x20C2298
	public bool isPropertyAccessor() { }

	// RVA: 0x20C4114 Offset: 0x20C4114 VA: 0x20C4114
	public bool isEventAccessor() { }

	// RVA: 0x20C4124 Offset: 0x20C4124 VA: 0x20C4124
	private bool isExplicit() { }

	// RVA: 0x20C4134 Offset: 0x20C4134 VA: 0x20C4134
	public bool isImplicit() { }

	// RVA: 0x20C4144 Offset: 0x20C4144 VA: 0x20C4144
	public bool isInvoke() { }

	// RVA: 0x20C4154 Offset: 0x20C4154 VA: 0x20C4154
	public void SetMethKind(MethodKindEnum mk) { }

	// RVA: 0x20C415C Offset: 0x20C415C VA: 0x20C415C
	public MethodSymbol ConvNext() { }

	// RVA: 0x20C4164 Offset: 0x20C4164 VA: 0x20C4164
	public void SetConvNext(MethodSymbol conv) { }

	// RVA: 0x20C416C Offset: 0x20C416C VA: 0x20C416C
	public PropertySymbol getProperty() { }

	// RVA: 0x20C4174 Offset: 0x20C4174 VA: 0x20C4174
	public void SetProperty(PropertySymbol prop) { }

	// RVA: 0x20C417C Offset: 0x20C417C VA: 0x20C417C
	public EventSymbol getEvent() { }

	// RVA: 0x20C4184 Offset: 0x20C4184 VA: 0x20C4184
	public void SetEvent(EventSymbol evt) { }

	// RVA: 0x20C418C Offset: 0x20C418C VA: 0x20C418C
	public bool isConversionOperator() { }

	// RVA: 0x20C41A0 Offset: 0x20C41A0 VA: 0x20C41A0
	public bool isUserCallable() { }

	// RVA: 0x20C41C4 Offset: 0x20C41C4 VA: 0x20C41C4
	private bool isAnyAccessor() { }

	// RVA: 0x20C41D8 Offset: 0x20C41D8 VA: 0x20C41D8
	public bool isSetAccessor() { }

	// RVA: 0x20C4204 Offset: 0x20C4204 VA: 0x20C4204
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
