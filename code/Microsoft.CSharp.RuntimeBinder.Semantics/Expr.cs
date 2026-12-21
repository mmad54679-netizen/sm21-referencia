// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372796-372895

internal abstract class Expr // TypeDefIndex: 6633
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11464 Offset: 0xE11464 VA: 0xE11464
	private object <RuntimeObject>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE11474 Offset: 0xE11474 VA: 0xE11474
	private CType <RuntimeObjectActualType>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE11484 Offset: 0xE11484 VA: 0xE11484
	private readonly ExpressionKind <Kind>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE11494 Offset: 0xE11494 VA: 0xE11494
	private EXPRFLAG <Flags>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE114A4 Offset: 0xE114A4 VA: 0xE114A4
	private bool <IsOptionalArgument>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE114B4 Offset: 0xE114B4 VA: 0xE114B4
	private string <ErrorString>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE114C4 Offset: 0xE114C4 VA: 0xE114C4
	private CType <Type>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE114D4 Offset: 0xE114D4 VA: 0xE114D4
	private bool <HasError>k__BackingField; // 0x40

	// Properties
	internal object RuntimeObject { get; set; }
	internal CType RuntimeObjectActualType { get; set; }
	public ExpressionKind Kind { get; }
	public EXPRFLAG Flags { get; set; }
	public bool IsOptionalArgument { get; set; }
	public string ErrorString { get; }
	public CType Type { get; set; }
	public bool IsOK { get; }
	public bool HasError { get; set; }

	// Methods

	// RVA: 0x1CC8AC0 Offset: 0x1CC8AC0 VA: 0x1CC8AC0
	protected void .ctor(ExpressionKind kind) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F88 Offset: 0xE11F88 VA: 0xE11F88
	// RVA: 0x1CC8AEC Offset: 0x1CC8AEC VA: 0x1CC8AEC
	internal object get_RuntimeObject() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F98 Offset: 0xE11F98 VA: 0xE11F98
	// RVA: 0x1CC8AF4 Offset: 0x1CC8AF4 VA: 0x1CC8AF4
	internal void set_RuntimeObject(object value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11FA8 Offset: 0xE11FA8 VA: 0xE11FA8
	// RVA: 0x1CC8AFC Offset: 0x1CC8AFC VA: 0x1CC8AFC
	internal CType get_RuntimeObjectActualType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11FB8 Offset: 0xE11FB8 VA: 0xE11FB8
	// RVA: 0x1CC8B04 Offset: 0x1CC8B04 VA: 0x1CC8B04
	internal void set_RuntimeObjectActualType(CType value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11FC8 Offset: 0xE11FC8 VA: 0xE11FC8
	// RVA: 0x1CC8B0C Offset: 0x1CC8B0C VA: 0x1CC8B0C
	public ExpressionKind get_Kind() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11FD8 Offset: 0xE11FD8 VA: 0xE11FD8
	// RVA: 0x1CC8B14 Offset: 0x1CC8B14 VA: 0x1CC8B14
	public EXPRFLAG get_Flags() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11FE8 Offset: 0xE11FE8 VA: 0xE11FE8
	// RVA: 0x1CC8B1C Offset: 0x1CC8B1C VA: 0x1CC8B1C
	public void set_Flags(EXPRFLAG value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11FF8 Offset: 0xE11FF8 VA: 0xE11FF8
	// RVA: 0x1CC8B24 Offset: 0x1CC8B24 VA: 0x1CC8B24
	public bool get_IsOptionalArgument() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12008 Offset: 0xE12008 VA: 0xE12008
	// RVA: 0x1CC8B2C Offset: 0x1CC8B2C VA: 0x1CC8B2C
	public void set_IsOptionalArgument(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12018 Offset: 0xE12018 VA: 0xE12018
	// RVA: 0x1CC8B38 Offset: 0x1CC8B38 VA: 0x1CC8B38
	public string get_ErrorString() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12028 Offset: 0xE12028 VA: 0xE12028
	// RVA: 0x1CC8B40 Offset: 0x1CC8B40 VA: 0x1CC8B40
	public CType get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12038 Offset: 0xE12038 VA: 0xE12038
	// RVA: 0x1CC8B48 Offset: 0x1CC8B48 VA: 0x1CC8B48
	protected void set_Type(CType value) { }

	// RVA: 0x1CC86FC Offset: 0x1CC86FC VA: 0x1CC86FC
	public bool get_IsOK() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12048 Offset: 0xE12048 VA: 0xE12048
	// RVA: 0x1CC8B50 Offset: 0x1CC8B50 VA: 0x1CC8B50
	public bool get_HasError() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12058 Offset: 0xE12058 VA: 0xE12058
	// RVA: 0x1CC8B58 Offset: 0x1CC8B58 VA: 0x1CC8B58
	private void set_HasError(bool value) { }

	// RVA: 0x1CC8B64 Offset: 0x1CC8B64 VA: 0x1CC8B64
	public void SetError() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
