// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 245823-245872

public sealed class IndexExpression : Expression, IArgumentProvider // TypeDefIndex: 3214
{
	// Fields
	private IReadOnlyList<Expression> _arguments; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA67DC Offset: 0xDA67DC VA: 0xDA67DC
	private readonly Expression <Object>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA67EC Offset: 0xDA67EC VA: 0xDA67EC
	private readonly PropertyInfo <Indexer>k__BackingField; // 0x20

	// Properties
	public sealed override ExpressionType NodeType { get; }
	public sealed override Type Type { get; }
	public Expression Object { get; }
	public PropertyInfo Indexer { get; }
	public int ArgumentCount { get; }

	// Methods

	// RVA: 0x1D8557C Offset: 0x1D8557C VA: 0x1D8557C
	internal void .ctor(Expression instance, PropertyInfo indexer, IReadOnlyList<Expression> arguments) { }

	// RVA: 0x1D8561C Offset: 0x1D8561C VA: 0x1D8561C Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	// RVA: 0x1D85624 Offset: 0x1D85624 VA: 0x1D85624 Slot: 5
	public sealed override Type get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9238 Offset: 0xDA9238 VA: 0xDA9238
	// RVA: 0x1D85694 Offset: 0x1D85694 VA: 0x1D85694
	public Expression get_Object() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9248 Offset: 0xDA9248 VA: 0xDA9248
	// RVA: 0x1D8569C Offset: 0x1D8569C VA: 0x1D8569C
	public PropertyInfo get_Indexer() { }

	// RVA: 0x1D856A4 Offset: 0x1D856A4 VA: 0x1D856A4 Slot: 10
	public Expression GetArgument(int index) { }

	// RVA: 0x1D85764 Offset: 0x1D85764 VA: 0x1D85764 Slot: 11
	public int get_ArgumentCount() { }

	// RVA: 0x1D85814 Offset: 0x1D85814 VA: 0x1D85814 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x1D84D98 Offset: 0x1D84D98 VA: 0x1D84D98
	internal Expression Rewrite(Expression instance, Expression[] arguments) { }
}

// Namespace: System.Linq.Expressions
[DebuggerTypeProxyAttribute] // RVA: 0xDA58F0 Offset: 0xDA58F0 VA: 0xDA58F0
