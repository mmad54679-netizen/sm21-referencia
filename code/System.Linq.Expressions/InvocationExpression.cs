// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 245873-245919

public class InvocationExpression : Expression, IArgumentProvider // TypeDefIndex: 3215
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA67FC Offset: 0xDA67FC VA: 0xDA67FC
	private readonly Type <Type>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA680C Offset: 0xDA680C VA: 0xDA680C
	private readonly Expression <Expression>k__BackingField; // 0x18

	// Properties
	public sealed override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public Expression Expression { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA604 Offset: 0xDAA604 VA: 0xDAA604
	public virtual int ArgumentCount { get; }

	// Methods

	// RVA: 0x210CD44 Offset: 0x210CD44 VA: 0x210CD44
	internal void .ctor(Expression expression, Type returnType) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9258 Offset: 0xDA9258 VA: 0xDA9258
	// RVA: 0x210CDC4 Offset: 0x210CDC4 VA: 0x210CDC4 Slot: 5
	public sealed override Type get_Type() { }

	// RVA: 0x210CDCC Offset: 0x210CDCC VA: 0x210CDCC Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9268 Offset: 0xDA9268 VA: 0xDA9268
	// RVA: 0x210CDD4 Offset: 0x210CDD4 VA: 0x210CDD4
	public Expression get_Expression() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9278 Offset: 0xDA9278 VA: 0xDA9278
	// RVA: 0x210CDDC Offset: 0x210CDDC VA: 0x210CDDC Slot: 12
	public virtual Expression GetArgument(int index) { }

	// RVA: 0x210CE24 Offset: 0x210CE24 VA: 0x210CE24 Slot: 13
	public virtual int get_ArgumentCount() { }

	// RVA: 0x210CE6C Offset: 0x210CE6C VA: 0x210CE6C Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9288 Offset: 0xDA9288 VA: 0xDA9288
	// RVA: 0x210CE94 Offset: 0x210CE94 VA: 0x210CE94 Slot: 14
	internal virtual InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }
}

// Namespace: System.Linq.Expressions
