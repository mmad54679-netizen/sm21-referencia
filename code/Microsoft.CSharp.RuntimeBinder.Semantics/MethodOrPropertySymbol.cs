// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371466-371551

internal abstract class MethodOrPropertySymbol : ParentSymbol // TypeDefIndex: 6599
{
	// Fields
	public uint modOptCount; // 0x48
	public bool isStatic; // 0x4C
	public bool isOverride; // 0x4D
	public bool isOperator; // 0x4E
	public bool isParamArray; // 0x4F
	public bool isHideByName; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE11214 Offset: 0xE11214 VA: 0xE11214
	private List<Name> <ParameterNames>k__BackingField; // 0x58
	private bool[] _optionalParameterIndex; // 0x60
	private bool[] _defaultParameterIndex; // 0x68
	private ConstVal[] _defaultParameters; // 0x70
	private CType[] _defaultParameterConstValTypes; // 0x78
	private bool[] _marshalAsIndex; // 0x80
	private UnmanagedType[] _marshalAsBuffer; // 0x88
	public SymWithType swtSlot; // 0x90
	public ErrorType errExpImpl; // 0x98
	public CType RetType; // 0xA0
	private TypeArray _Params; // 0xA8

	// Properties
	public List<Name> ParameterNames { get; set; }
	public TypeArray Params { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE11B68 Offset: 0xE11B68 VA: 0xE11B68
	// RVA: 0x20C3AC0 Offset: 0x20C3AC0 VA: 0x20C3AC0
	public List<Name> get_ParameterNames() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11B78 Offset: 0xE11B78 VA: 0xE11B78
	// RVA: 0x20C3AC8 Offset: 0x20C3AC8 VA: 0x20C3AC8
	private void set_ParameterNames(List<Name> value) { }

	// RVA: 0x20C3AD0 Offset: 0x20C3AD0 VA: 0x20C3AD0
	public TypeArray get_Params() { }

	// RVA: 0x20C3AD8 Offset: 0x20C3AD8 VA: 0x20C3AD8
	public void set_Params(TypeArray value) { }

	// RVA: 0x20C3C38 Offset: 0x20C3C38 VA: 0x20C3C38
	public void .ctor() { }

	// RVA: 0x20BB350 Offset: 0x20BB350 VA: 0x20BB350
	public bool IsParameterOptional(int index) { }

	// RVA: 0x20C3CAC Offset: 0x20C3CAC VA: 0x20C3CAC
	public void SetOptionalParameter(int index) { }

	// RVA: 0x20BBB08 Offset: 0x20BBB08 VA: 0x20BBB08
	public bool HasOptionalParameters() { }

	// RVA: 0x20BB7B0 Offset: 0x20BB7B0 VA: 0x20BB7B0
	public bool HasDefaultParameterValue(int index) { }

	// RVA: 0x20C3CEC Offset: 0x20C3CEC VA: 0x20C3CEC
	public void SetDefaultParameterValue(int index, CType type, ConstVal cv) { }

	// RVA: 0x20BB828 Offset: 0x20BB828 VA: 0x20BB828
	public ConstVal GetDefaultParameterValue(int index) { }

	// RVA: 0x20BB7EC Offset: 0x20BB7EC VA: 0x20BB7EC
	public CType GetDefaultParameterValueConstValType(int index) { }

	// RVA: 0x20C3DA4 Offset: 0x20C3DA4 VA: 0x20C3DA4
	private bool IsMarshalAsParameter(int index) { }

	// RVA: 0x20C3DE0 Offset: 0x20C3DE0 VA: 0x20C3DE0
	public void SetMarshalAsParameter(int index, UnmanagedType umt) { }

	// RVA: 0x20C3E40 Offset: 0x20C3E40 VA: 0x20C3E40
	private UnmanagedType GetMarshalAsParameterValue(int index) { }

	// RVA: 0x20BB864 Offset: 0x20BB864 VA: 0x20BB864
	public bool MarshalAsObject(int index) { }

	// RVA: 0x20C3E7C Offset: 0x20C3E7C VA: 0x20C3E7C
	public AggregateSymbol getClass() { }

	// RVA: 0x20C3F00 Offset: 0x20C3F00 VA: 0x20C3F00
	public bool IsExpImpl() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
