// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244320-244370

public class ConditionalExpression : Expression // TypeDefIndex: 3185
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA669C Offset: 0xDA669C VA: 0xDA669C
	private readonly Expression <Test>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA66AC Offset: 0xDA66AC VA: 0xDA66AC
	private readonly Expression <IfTrue>k__BackingField; // 0x18

	// Properties
	public sealed override ExpressionType NodeType { get; }
	public override Type Type { get; }
	public Expression Test { get; }
	public Expression IfTrue { get; }
	public Expression IfFalse { get; }

	// Methods

	// RVA: 0x22C2DFC Offset: 0x22C2DFC VA: 0x22C2DFC
	internal void .ctor(Expression test, Expression ifTrue) { }

	// RVA: 0x22C2E7C Offset: 0x22C2E7C VA: 0x22C2E7C
	internal static ConditionalExpression Make(Expression test, Expression ifTrue, Expression ifFalse, Type type) { }

	// RVA: 0x22C3064 Offset: 0x22C3064 VA: 0x22C3064 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	// RVA: 0x22C306C Offset: 0x22C306C VA: 0x22C306C Slot: 5
	public override Type get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA90C8 Offset: 0xDA90C8 VA: 0xDA90C8
	// RVA: 0x22C308C Offset: 0x22C308C VA: 0x22C308C
	public Expression get_Test() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA90D8 Offset: 0xDA90D8 VA: 0xDA90D8
	// RVA: 0x22C3094 Offset: 0x22C3094 VA: 0x22C3094
	public Expression get_IfTrue() { }

	// RVA: 0x22C309C Offset: 0x22C309C VA: 0x22C309C
	public Expression get_IfFalse() { }

	// RVA: 0x22C30A8 Offset: 0x22C30A8 VA: 0x22C30A8 Slot: 10
	internal virtual Expression GetFalse() { }

	// RVA: 0x22C3110 Offset: 0x22C3110 VA: 0x22C3110 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x22C3138 Offset: 0x22C3138 VA: 0x22C3138
	public ConditionalExpression Update(Expression test, Expression ifTrue, Expression ifFalse) { }
}

// Namespace: System.Linq.Expressions
