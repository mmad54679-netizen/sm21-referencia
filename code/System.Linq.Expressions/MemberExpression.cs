// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246717-246760

public class MemberExpression : Expression // TypeDefIndex: 3239
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA68EC Offset: 0xDA68EC VA: 0xDA68EC
	private readonly Expression <Expression>k__BackingField; // 0x10

	// Properties
	public MemberInfo Member { get; }
	public Expression Expression { get; }
	public sealed override ExpressionType NodeType { get; }

	// Methods

	// RVA: 0x210E370 Offset: 0x210E370 VA: 0x210E370
	public MemberInfo get_Member() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9398 Offset: 0xDA9398 VA: 0xDA9398
	// RVA: 0x210E37C Offset: 0x210E37C VA: 0x210E37C
	public Expression get_Expression() { }

	// RVA: 0x210E384 Offset: 0x210E384 VA: 0x210E384
	internal void .ctor(Expression expression) { }

	// RVA: 0x210E400 Offset: 0x210E400 VA: 0x210E400
	internal static PropertyExpression Make(Expression expression, PropertyInfo property) { }

	// RVA: 0x210E498 Offset: 0x210E498 VA: 0x210E498
	internal static FieldExpression Make(Expression expression, FieldInfo field) { }

	// RVA: 0x210E50C Offset: 0x210E50C VA: 0x210E50C Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA93A8 Offset: 0xDA93A8 VA: 0xDA93A8
	// RVA: 0x210E514 Offset: 0x210E514 VA: 0x210E514 Slot: 10
	internal virtual MemberInfo GetMember() { }

	// RVA: 0x210E55C Offset: 0x210E55C VA: 0x210E55C Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x210E588 Offset: 0x210E588 VA: 0x210E588
	public MemberExpression Update(Expression expression) { }
}

// Namespace: System.Linq.Expressions
