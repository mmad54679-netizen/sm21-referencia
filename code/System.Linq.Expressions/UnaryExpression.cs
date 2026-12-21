// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 248325-248402

public sealed class UnaryExpression : Expression // TypeDefIndex: 3276
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6AAC Offset: 0xDA6AAC VA: 0xDA6AAC
	private readonly Type <Type>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA6ABC Offset: 0xDA6ABC VA: 0xDA6ABC
	private readonly ExpressionType <NodeType>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6ACC Offset: 0xDA6ACC VA: 0xDA6ACC
	private readonly Expression <Operand>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA6ADC Offset: 0xDA6ADC VA: 0xDA6ADC
	private readonly MethodInfo <Method>k__BackingField; // 0x28

	// Properties
	public sealed override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public Expression Operand { get; }
	public MethodInfo Method { get; }
	public bool IsLifted { get; }
	public bool IsLiftedToNull { get; }
	public override bool CanReduce { get; }
	private bool IsPrefix { get; }

	// Methods

	// RVA: 0x2114380 Offset: 0x2114380 VA: 0x2114380
	internal void .ctor(ExpressionType nodeType, Expression expression, Type type, MethodInfo method) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9598 Offset: 0xDA9598 VA: 0xDA9598
	// RVA: 0x2114418 Offset: 0x2114418 VA: 0x2114418 Slot: 5
	public sealed override Type get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA95A8 Offset: 0xDA95A8 VA: 0xDA95A8
	// RVA: 0x2114420 Offset: 0x2114420 VA: 0x2114420 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA95B8 Offset: 0xDA95B8 VA: 0xDA95B8
	// RVA: 0x2114428 Offset: 0x2114428 VA: 0x2114428
	public Expression get_Operand() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA95C8 Offset: 0xDA95C8 VA: 0xDA95C8
	// RVA: 0x2114430 Offset: 0x2114430 VA: 0x2114430
	public MethodInfo get_Method() { }

	// RVA: 0x2114438 Offset: 0x2114438 VA: 0x2114438
	public bool get_IsLifted() { }

	// RVA: 0x2114614 Offset: 0x2114614 VA: 0x2114614
	public bool get_IsLiftedToNull() { }

	// RVA: 0x211465C Offset: 0x211465C VA: 0x211465C Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x2114688 Offset: 0x2114688 VA: 0x2114688 Slot: 6
	public override bool get_CanReduce() { }

	// RVA: 0x21146B0 Offset: 0x21146B0 VA: 0x21146B0 Slot: 7
	public override Expression Reduce() { }

	// RVA: 0x2115490 Offset: 0x2115490 VA: 0x2115490
	private bool get_IsPrefix() { }

	// RVA: 0x21154E0 Offset: 0x21154E0 VA: 0x21154E0
	private UnaryExpression FunctionalOp(Expression operand) { }

	// RVA: 0x21151E4 Offset: 0x21151E4 VA: 0x21151E4
	private Expression ReduceVariable() { }

	// RVA: 0x2114D1C Offset: 0x2114D1C VA: 0x2114D1C
	private Expression ReduceMember() { }

	// RVA: 0x2114738 Offset: 0x2114738 VA: 0x2114738
	private Expression ReduceIndex() { }

	// RVA: 0x21155BC Offset: 0x21155BC VA: 0x21155BC
	public UnaryExpression Update(Expression operand) { }
}

// Namespace: System.Linq.Expressions
