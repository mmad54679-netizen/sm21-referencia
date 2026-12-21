// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372493-372527

internal sealed class ExprBoundLambda : ExprWithType // TypeDefIndex: 6625
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11354 Offset: 0xE11354 VA: 0xE11354
	private ExprBlock <OptionalBody>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE11364 Offset: 0xE11364 VA: 0xE11364
	private readonly Scope <ArgumentScope>k__BackingField; // 0x50

	// Properties
	public ExprBlock OptionalBody { get; set; }
	public AggregateType DelegateType { get; }
	public Scope ArgumentScope { get; }

	// Methods

	// RVA: 0x1CC8E7C Offset: 0x1CC8E7C VA: 0x1CC8E7C
	public void .ctor(CType type, Scope argumentScope) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11D98 Offset: 0xE11D98 VA: 0xE11D98
	// RVA: 0x1CC8EC0 Offset: 0x1CC8EC0 VA: 0x1CC8EC0
	public ExprBlock get_OptionalBody() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11DA8 Offset: 0xE11DA8 VA: 0xE11DA8
	// RVA: 0x1CC8EC8 Offset: 0x1CC8EC8 VA: 0x1CC8EC8
	public void set_OptionalBody(ExprBlock value) { }

	// RVA: 0x1CC8ED0 Offset: 0x1CC8ED0 VA: 0x1CC8ED0
	public AggregateType get_DelegateType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11DB8 Offset: 0xE11DB8 VA: 0xE11DB8
	// RVA: 0x1CC8F38 Offset: 0x1CC8F38 VA: 0x1CC8F38
	public Scope get_ArgumentScope() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
