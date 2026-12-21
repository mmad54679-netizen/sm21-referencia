// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247269-247304

public class NewArrayExpression : Expression // TypeDefIndex: 3259
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA694C Offset: 0xDA694C VA: 0xDA694C
	private readonly Type <Type>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA695C Offset: 0xDA695C VA: 0xDA695C
	private readonly ReadOnlyCollection<Expression> <Expressions>k__BackingField; // 0x18

	// Properties
	public sealed override Type Type { get; }
	public ReadOnlyCollection<Expression> Expressions { get; }

	// Methods

	// RVA: 0x210FC40 Offset: 0x210FC40 VA: 0x210FC40
	internal void .ctor(Type type, ReadOnlyCollection<Expression> expressions) { }

	// RVA: 0x210FCC8 Offset: 0x210FCC8 VA: 0x210FCC8
	internal static NewArrayExpression Make(ExpressionType nodeType, Type type, ReadOnlyCollection<Expression> expressions) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9438 Offset: 0xDA9438 VA: 0xDA9438
	// RVA: 0x210FD54 Offset: 0x210FD54 VA: 0x210FD54 Slot: 5
	public sealed override Type get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9448 Offset: 0xDA9448 VA: 0xDA9448
	// RVA: 0x210FD5C Offset: 0x210FD5C VA: 0x210FD5C
	public ReadOnlyCollection<Expression> get_Expressions() { }

	// RVA: 0x210FD64 Offset: 0x210FD64 VA: 0x210FD64 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x210FD90 Offset: 0x210FD90 VA: 0x210FD90
	public NewArrayExpression Update(IEnumerable<Expression> expressions) { }
}

// Namespace: System.Linq.Expressions
