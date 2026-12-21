// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246863-246921

public class MethodCallExpression : Expression, IArgumentProvider // TypeDefIndex: 3245
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA693C Offset: 0xDA693C VA: 0xDA693C
	private readonly MethodInfo <Method>k__BackingField; // 0x10

	// Properties
	public sealed override ExpressionType NodeType { get; }
	public sealed override Type Type { get; }
	public MethodInfo Method { get; }
	public Expression Object { get; }
	public ReadOnlyCollection<Expression> Arguments { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA634 Offset: 0xDAA634 VA: 0xDAA634
	public virtual int ArgumentCount { get; }

	// Methods

	// RVA: 0x210E6EC Offset: 0x210E6EC VA: 0x210E6EC
	internal void .ctor(MethodInfo method) { }

	// RVA: 0x210E768 Offset: 0x210E768 VA: 0x210E768 Slot: 12
	internal virtual Expression GetInstance() { }

	// RVA: 0x210E770 Offset: 0x210E770 VA: 0x210E770 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	// RVA: 0x210E778 Offset: 0x210E778 VA: 0x210E778 Slot: 5
	public sealed override Type get_Type() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA93F8 Offset: 0xDA93F8 VA: 0xDA93F8
	// RVA: 0x210E79C Offset: 0x210E79C VA: 0x210E79C
	public MethodInfo get_Method() { }

	// RVA: 0x210E7A4 Offset: 0x210E7A4 VA: 0x210E7A4
	public Expression get_Object() { }

	// RVA: 0x210E7B0 Offset: 0x210E7B0 VA: 0x210E7B0
	public ReadOnlyCollection<Expression> get_Arguments() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9408 Offset: 0xDA9408 VA: 0xDA9408
	// RVA: 0x210E7C0 Offset: 0x210E7C0 VA: 0x210E7C0 Slot: 13
	internal virtual ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x210E808 Offset: 0x210E808 VA: 0x210E808 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9418 Offset: 0xDA9418 VA: 0xDA9418
	// RVA: 0x210E834 Offset: 0x210E834 VA: 0x210E834 Slot: 14
	internal virtual MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9428 Offset: 0xDA9428 VA: 0xDA9428
	// RVA: 0x210E87C Offset: 0x210E87C VA: 0x210E87C Slot: 15
	public virtual Expression GetArgument(int index) { }

	// RVA: 0x210E8C4 Offset: 0x210E8C4 VA: 0x210E8C4 Slot: 16
	public virtual int get_ArgumentCount() { }
}

// Namespace: System.Linq.Expressions
