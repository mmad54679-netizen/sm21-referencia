// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 248221-248279

public sealed class TryExpression : Expression // TypeDefIndex: 3274
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA6A2C Offset: 0xDA6A2C VA: 0xDA6A2C
	private readonly Type <Type>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA6A3C Offset: 0xDA6A3C VA: 0xDA6A3C
	private readonly Expression <Body>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA6A4C Offset: 0xDA6A4C VA: 0xDA6A4C
	private readonly ReadOnlyCollection<CatchBlock> <Handlers>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA6A5C Offset: 0xDA6A5C VA: 0xDA6A5C
	private readonly Expression <Finally>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDA6A6C Offset: 0xDA6A6C VA: 0xDA6A6C
	private readonly Expression <Fault>k__BackingField; // 0x30

	// Properties
	public sealed override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public Expression Body { get; }
	public ReadOnlyCollection<CatchBlock> Handlers { get; }
	public Expression Finally { get; }
	public Expression Fault { get; }

	// Methods

	// RVA: 0x2113DC0 Offset: 0x2113DC0 VA: 0x2113DC0
	internal void .ctor(Type type, Expression body, Expression finally, Expression fault, ReadOnlyCollection<CatchBlock> handlers) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9518 Offset: 0xDA9518 VA: 0xDA9518
	// RVA: 0x2113E64 Offset: 0x2113E64 VA: 0x2113E64 Slot: 5
	public sealed override Type get_Type() { }

	// RVA: 0x2113E6C Offset: 0x2113E6C VA: 0x2113E6C Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9528 Offset: 0xDA9528 VA: 0xDA9528
	// RVA: 0x2113E74 Offset: 0x2113E74 VA: 0x2113E74
	public Expression get_Body() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9538 Offset: 0xDA9538 VA: 0xDA9538
	// RVA: 0x2113E7C Offset: 0x2113E7C VA: 0x2113E7C
	public ReadOnlyCollection<CatchBlock> get_Handlers() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9548 Offset: 0xDA9548 VA: 0xDA9548
	// RVA: 0x2113E84 Offset: 0x2113E84 VA: 0x2113E84
	public Expression get_Finally() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9558 Offset: 0xDA9558 VA: 0xDA9558
	// RVA: 0x2113E8C Offset: 0x2113E8C VA: 0x2113E8C
	public Expression get_Fault() { }

	// RVA: 0x2113E94 Offset: 0x2113E94 VA: 0x2113E94 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x2113EC0 Offset: 0x2113EC0 VA: 0x2113EC0
	public TryExpression Update(Expression body, IEnumerable<CatchBlock> handlers, Expression finally, Expression fault) { }
}

// Namespace: System.Linq.Expressions
[DebuggerTypeProxyAttribute] // RVA: 0xDA5EDC Offset: 0xDA5EDC VA: 0xDA5EDC
