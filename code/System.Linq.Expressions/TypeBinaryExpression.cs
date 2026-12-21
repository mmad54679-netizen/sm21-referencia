// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 248280-248324

public sealed class TypeBinaryExpression : Expression // TypeDefIndex: 3275
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6A7C Offset: 0xDA6A7C VA: 0xDA6A7C
	private readonly ExpressionType <NodeType>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA6A8C Offset: 0xDA6A8C VA: 0xDA6A8C
	private readonly Expression <Expression>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6A9C Offset: 0xDA6A9C VA: 0xDA6A9C
	private readonly Type <TypeOperand>k__BackingField; // 0x20

	// Properties
	public sealed override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public Expression Expression { get; }
	public Type TypeOperand { get; }

	// Methods

	// RVA: 0x2113FC0 Offset: 0x2113FC0 VA: 0x2113FC0
	internal void .ctor(Expression expression, Type typeOperand, ExpressionType nodeType) { }

	// RVA: 0x2114050 Offset: 0x2114050 VA: 0x2114050 Slot: 5
	public sealed override Type get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9568 Offset: 0xDA9568 VA: 0xDA9568
	// RVA: 0x21140C0 Offset: 0x21140C0 VA: 0x21140C0 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9578 Offset: 0xDA9578 VA: 0xDA9578
	// RVA: 0x21140C8 Offset: 0x21140C8 VA: 0x21140C8
	public Expression get_Expression() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9588 Offset: 0xDA9588 VA: 0xDA9588
	// RVA: 0x21140D0 Offset: 0x21140D0 VA: 0x21140D0
	public Type get_TypeOperand() { }

	// RVA: 0x21140D8 Offset: 0x21140D8 VA: 0x21140D8 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x2114104 Offset: 0x2114104 VA: 0x2114104
	public TypeBinaryExpression Update(Expression expression) { }
}

// Namespace: System.Linq.Expressions
[DebuggerTypeProxyAttribute] // RVA: 0xDA5F40 Offset: 0xDA5F40 VA: 0xDA5F40
