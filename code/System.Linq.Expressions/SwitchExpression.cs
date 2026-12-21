// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 248161-248198

public sealed class SwitchExpression : Expression // TypeDefIndex: 3272
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA69DC Offset: 0xDA69DC VA: 0xDA69DC
	private readonly Expression <SwitchValue>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA69EC Offset: 0xDA69EC VA: 0xDA69EC
	private readonly ReadOnlyCollection<SwitchCase> <Cases>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA69FC Offset: 0xDA69FC VA: 0xDA69FC
	private readonly Expression <DefaultBody>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA6A0C Offset: 0xDA6A0C VA: 0xDA6A0C
	private readonly MethodInfo <Comparison>k__BackingField; // 0x28

	// Properties
	public Expression SwitchValue { get; }
	public ReadOnlyCollection<SwitchCase> Cases { get; }
	public Expression DefaultBody { get; }
	public MethodInfo Comparison { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDA94C8 Offset: 0xDA94C8 VA: 0xDA94C8
	// RVA: 0x2113CEC Offset: 0x2113CEC VA: 0x2113CEC
	public Expression get_SwitchValue() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA94D8 Offset: 0xDA94D8 VA: 0xDA94D8
	// RVA: 0x2113CF4 Offset: 0x2113CF4 VA: 0x2113CF4
	public ReadOnlyCollection<SwitchCase> get_Cases() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA94E8 Offset: 0xDA94E8 VA: 0xDA94E8
	// RVA: 0x2113CFC Offset: 0x2113CFC VA: 0x2113CFC
	public Expression get_DefaultBody() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA94F8 Offset: 0xDA94F8 VA: 0xDA94F8
	// RVA: 0x2113D04 Offset: 0x2113D04 VA: 0x2113D04
	public MethodInfo get_Comparison() { }
}

// Namespace: System.Linq.Expressions
