// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247336-247389

public class NewExpression : Expression, IArgumentProvider // TypeDefIndex: 3262
{
	// Fields
	private IReadOnlyList<Expression> _arguments; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA696C Offset: 0xDA696C VA: 0xDA696C
	private readonly ConstructorInfo <Constructor>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA697C Offset: 0xDA697C VA: 0xDA697C
	private readonly ReadOnlyCollection<MemberInfo> <Members>k__BackingField; // 0x20

	// Properties
	public override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public ConstructorInfo Constructor { get; }
	public ReadOnlyCollection<Expression> Arguments { get; }
	public int ArgumentCount { get; }
	public ReadOnlyCollection<MemberInfo> Members { get; }

	// Methods

	// RVA: 0x210FECC Offset: 0x210FECC VA: 0x210FECC
	internal void .ctor(ConstructorInfo constructor, IReadOnlyList<Expression> arguments, ReadOnlyCollection<MemberInfo> members) { }

	// RVA: 0x210FF5C Offset: 0x210FF5C VA: 0x210FF5C Slot: 5
	public override Type get_Type() { }

	// RVA: 0x210FF7C Offset: 0x210FF7C VA: 0x210FF7C Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9458 Offset: 0xDA9458 VA: 0xDA9458
	// RVA: 0x210FF84 Offset: 0x210FF84 VA: 0x210FF84
	public ConstructorInfo get_Constructor() { }

	// RVA: 0x210FF8C Offset: 0x210FF8C VA: 0x210FF8C
	public ReadOnlyCollection<Expression> get_Arguments() { }

	// RVA: 0x210FFDC Offset: 0x210FFDC VA: 0x210FFDC Slot: 10
	public Expression GetArgument(int index) { }

	// RVA: 0x211009C Offset: 0x211009C VA: 0x211009C Slot: 11
	public int get_ArgumentCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9468 Offset: 0xDA9468 VA: 0xDA9468
	// RVA: 0x211014C Offset: 0x211014C VA: 0x211014C
	public ReadOnlyCollection<MemberInfo> get_Members() { }

	// RVA: 0x2110154 Offset: 0x2110154 VA: 0x2110154 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x2110180 Offset: 0x2110180 VA: 0x2110180
	public NewExpression Update(IEnumerable<Expression> arguments) { }
}

// Namespace: System.Linq.Expressions
[DebuggerTypeProxyAttribute] // RVA: 0xDA5CD8 Offset: 0xDA5CD8 VA: 0xDA5CD8
