// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372896-372937

internal abstract class ExprOperator : ExprWithType // TypeDefIndex: 6634
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE114E4 Offset: 0xE114E4 VA: 0xE114E4
	private readonly Expr <OptionalUserDefinedCall>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE114F4 Offset: 0xE114F4 VA: 0xE114F4
	private MethWithInst <PredefinedMethodToCall>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE11504 Offset: 0xE11504 VA: 0xE11504
	private MethPropWithInst <UserDefinedCallMethod>k__BackingField; // 0x58

	// Properties
	public Expr OptionalUserDefinedCall { get; }
	public MethWithInst PredefinedMethodToCall { get; set; }
	public MethPropWithInst UserDefinedCallMethod { get; set; }

	// Methods

	// RVA: 0x1CC8DA4 Offset: 0x1CC8DA4 VA: 0x1CC8DA4
	protected void .ctor(ExpressionKind kind, CType type) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12068 Offset: 0xE12068 VA: 0xE12068
	// RVA: 0x1CCB0D8 Offset: 0x1CCB0D8 VA: 0x1CCB0D8
	public Expr get_OptionalUserDefinedCall() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12078 Offset: 0xE12078 VA: 0xE12078
	// RVA: 0x1CCB0E0 Offset: 0x1CCB0E0 VA: 0x1CCB0E0
	public MethWithInst get_PredefinedMethodToCall() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12088 Offset: 0xE12088 VA: 0xE12088
	// RVA: 0x1CCB0E8 Offset: 0x1CCB0E8 VA: 0x1CCB0E8
	public void set_PredefinedMethodToCall(MethWithInst value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12098 Offset: 0xE12098 VA: 0xE12098
	// RVA: 0x1CCB0F0 Offset: 0x1CCB0F0 VA: 0x1CCB0F0
	public MethPropWithInst get_UserDefinedCallMethod() { }

	[CompilerGeneratedAttribute] // RVA: 0xE120A8 Offset: 0xE120A8 VA: 0xE120A8
	// RVA: 0x1CCB0F8 Offset: 0x1CCB0F8 VA: 0x1CCB0F8
	public void set_UserDefinedCallMethod(MethPropWithInst value) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
