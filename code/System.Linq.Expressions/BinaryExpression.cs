// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 242676-242763

public class BinaryExpression : Expression // TypeDefIndex: 3133
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA65FC Offset: 0xDA65FC VA: 0xDA65FC
	private readonly Expression <Right>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA660C Offset: 0xDA660C VA: 0xDA660C
	private readonly Expression <Left>k__BackingField; // 0x18

	// Properties
	public override bool CanReduce { get; }
	public Expression Right { get; }
	public Expression Left { get; }
	public MethodInfo Method { get; }
	public LambdaExpression Conversion { get; }
	public bool IsLifted { get; }
	public bool IsLiftedToNull { get; }
	internal bool IsLiftedLogical { get; }
	internal bool IsReferenceComparison { get; }

	// Methods

	// RVA: 0x22BEA5C Offset: 0x22BEA5C VA: 0x22BEA5C
	internal void .ctor(Expression left, Expression right) { }

	// RVA: 0x22BEB04 Offset: 0x22BEB04 VA: 0x22BEB04 Slot: 6
	public override bool get_CanReduce() { }

	// RVA: 0x22BEB2C Offset: 0x22BEB2C VA: 0x22BEB2C
	private static bool IsOpAssignment(ExpressionType op) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA7ED4 Offset: 0xDA7ED4 VA: 0xDA7ED4
	// RVA: 0x22BEB3C Offset: 0x22BEB3C VA: 0x22BEB3C
	public Expression get_Right() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA7EE4 Offset: 0xDA7EE4 VA: 0xDA7EE4
	// RVA: 0x22BEB44 Offset: 0x22BEB44 VA: 0x22BEB44
	public Expression get_Left() { }

	// RVA: 0x22BEB4C Offset: 0x22BEB4C VA: 0x22BEB4C
	public MethodInfo get_Method() { }

	// RVA: 0x22BEB58 Offset: 0x22BEB58 VA: 0x22BEB58 Slot: 10
	internal virtual MethodInfo GetMethod() { }

	// RVA: 0x22BEB60 Offset: 0x22BEB60 VA: 0x22BEB60
	public BinaryExpression Update(Expression left, LambdaExpression conversion, Expression right) { }

	// RVA: 0x22BEE28 Offset: 0x22BEE28 VA: 0x22BEE28 Slot: 7
	public override Expression Reduce() { }

	// RVA: 0x22BF83C Offset: 0x22BF83C VA: 0x22BF83C
	private static ExpressionType GetBinaryOpFromAssignmentOp(ExpressionType op) { }

	// RVA: 0x22BF70C Offset: 0x22BF70C VA: 0x22BF70C
	private Expression ReduceVariable() { }

	// RVA: 0x22BEEB8 Offset: 0x22BEEB8 VA: 0x22BEEB8
	private Expression ReduceMember() { }

	// RVA: 0x22BF2B0 Offset: 0x22BF2B0 VA: 0x22BF2B0
	private Expression ReduceIndex() { }

	// RVA: 0x22BED00 Offset: 0x22BED00 VA: 0x22BED00
	public LambdaExpression get_Conversion() { }

	// RVA: 0x22BF8A8 Offset: 0x22BF8A8 VA: 0x22BF8A8 Slot: 11
	internal virtual LambdaExpression GetConversion() { }

	// RVA: 0x22BF8B0 Offset: 0x22BF8B0 VA: 0x22BF8B0
	public bool get_IsLifted() { }

	// RVA: 0x22BEDE4 Offset: 0x22BEDE4 VA: 0x22BEDE4
	public bool get_IsLiftedToNull() { }

	// RVA: 0x22BF9FC Offset: 0x22BF9FC VA: 0x22BF9FC Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x22BFA24 Offset: 0x22BFA24 VA: 0x22BFA24
	internal bool get_IsLiftedLogical() { }

	// RVA: 0x22BED0C Offset: 0x22BED0C VA: 0x22BED0C
	internal bool get_IsReferenceComparison() { }

	// RVA: 0x22BFB24 Offset: 0x22BFB24 VA: 0x22BFB24
	internal Expression ReduceUserdefinedLifted() { }
}

// Namespace: System.Linq.Expressions
