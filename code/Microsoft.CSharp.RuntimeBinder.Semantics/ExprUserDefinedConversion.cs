// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 373428-373466

internal sealed class ExprUserDefinedConversion : Expr // TypeDefIndex: 6653
{
	// Fields
	private Expr _userDefinedCall; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE116C4 Offset: 0xE116C4 VA: 0xE116C4
	private Expr <Argument>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE116D4 Offset: 0xE116D4 VA: 0xE116D4
	private readonly MethWithInst <UserDefinedCallMethod>k__BackingField; // 0x58

	// Properties
	public Expr Argument { get; set; }
	public Expr UserDefinedCall { get; set; }
	public MethWithInst UserDefinedCallMethod { get; }

	// Methods

	// RVA: 0x1CC9AC8 Offset: 0x1CC9AC8 VA: 0x1CC9AC8
	public void .ctor(Expr argument, Expr call, MethWithInst method) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12308 Offset: 0xE12308 VA: 0xE12308
	// RVA: 0x1CCB1A8 Offset: 0x1CCB1A8 VA: 0x1CCB1A8
	public Expr get_Argument() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12318 Offset: 0xE12318 VA: 0xE12318
	// RVA: 0x1CCB1B0 Offset: 0x1CCB1B0 VA: 0x1CCB1B0
	public void set_Argument(Expr value) { }

	// RVA: 0x1CCB1B8 Offset: 0x1CCB1B8 VA: 0x1CCB1B8
	public Expr get_UserDefinedCall() { }

	// RVA: 0x1CCB188 Offset: 0x1CCB188 VA: 0x1CCB188
	public void set_UserDefinedCall(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12328 Offset: 0xE12328 VA: 0xE12328
	// RVA: 0x1CCB1C0 Offset: 0x1CCB1C0 VA: 0x1CCB1C0
	public MethWithInst get_UserDefinedCallMethod() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
