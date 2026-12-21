// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244231-244278

public sealed class CatchBlock // TypeDefIndex: 3181
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA665C Offset: 0xDA665C VA: 0xDA665C
	private readonly ParameterExpression <Variable>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA666C Offset: 0xDA666C VA: 0xDA666C
	private readonly Type <Test>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA667C Offset: 0xDA667C VA: 0xDA667C
	private readonly Expression <Body>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA668C Offset: 0xDA668C VA: 0xDA668C
	private readonly Expression <Filter>k__BackingField; // 0x28

	// Properties
	public ParameterExpression Variable { get; }
	public Type Test { get; }
	public Expression Body { get; }
	public Expression Filter { get; }

	// Methods

	// RVA: 0x22C202C Offset: 0x22C202C VA: 0x22C202C
	internal void .ctor(Type test, ParameterExpression variable, Expression body, Expression filter) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9078 Offset: 0xDA9078 VA: 0xDA9078
	// RVA: 0x22C2078 Offset: 0x22C2078 VA: 0x22C2078
	public ParameterExpression get_Variable() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9088 Offset: 0xDA9088 VA: 0xDA9088
	// RVA: 0x22C2080 Offset: 0x22C2080 VA: 0x22C2080
	public Type get_Test() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9098 Offset: 0xDA9098 VA: 0xDA9098
	// RVA: 0x22C2088 Offset: 0x22C2088 VA: 0x22C2088
	public Expression get_Body() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA90A8 Offset: 0xDA90A8 VA: 0xDA90A8
	// RVA: 0x22C2090 Offset: 0x22C2090 VA: 0x22C2090
	public Expression get_Filter() { }

	// RVA: 0x22C2098 Offset: 0x22C2098 VA: 0x22C2098 Slot: 3
	public override string ToString() { }

	// RVA: 0x22C20A0 Offset: 0x22C20A0 VA: 0x22C20A0
	public CatchBlock Update(ParameterExpression variable, Expression filter, Expression body) { }
}

// Namespace: System.Linq.Expressions
[ExtensionAttribute] // RVA: 0xDA5688 Offset: 0xDA5688 VA: 0xDA5688
