// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244407-244437

public class ConstantExpression : Expression // TypeDefIndex: 3188
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA66CC Offset: 0xDA66CC VA: 0xDA66CC
	private readonly object <Value>k__BackingField; // 0x10

	// Properties
	public override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public object Value { get; }

	// Methods

	// RVA: 0x22C33FC Offset: 0x22C33FC VA: 0x22C33FC
	internal void .ctor(object value) { }

	// RVA: 0x22C3478 Offset: 0x22C3478 VA: 0x22C3478 Slot: 5
	public override Type get_Type() { }

	// RVA: 0x22C3504 Offset: 0x22C3504 VA: 0x22C3504 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA90F8 Offset: 0xDA90F8 VA: 0xDA90F8
	// RVA: 0x22C350C Offset: 0x22C350C VA: 0x22C350C
	public object get_Value() { }

	// RVA: 0x22C3514 Offset: 0x22C3514 VA: 0x22C3514 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }
}

// Namespace: System.Linq.Expressions
