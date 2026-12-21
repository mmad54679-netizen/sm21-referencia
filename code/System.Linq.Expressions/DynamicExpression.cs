// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244519-244599

public class DynamicExpression : Expression, IArgumentProvider // TypeDefIndex: 3192
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA670C Offset: 0xDA670C VA: 0xDA670C
	private readonly CallSiteBinder <Binder>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA671C Offset: 0xDA671C VA: 0xDA671C
	private readonly Type <DelegateType>k__BackingField; // 0x18

	// Properties
	public override bool CanReduce { get; }
	public override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public CallSiteBinder Binder { get; }
	public Type DelegateType { get; }
	public ReadOnlyCollection<Expression> Arguments { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA5F4 Offset: 0xDAA5F4 VA: 0xDAA5F4
	private int System.Linq.Expressions.IArgumentProvider.ArgumentCount { get; }

	// Methods

	// RVA: 0x22C36C4 Offset: 0x22C36C4 VA: 0x22C36C4
	internal void .ctor(Type delegateType, CallSiteBinder binder) { }

	// RVA: 0x22C3744 Offset: 0x22C3744 VA: 0x22C3744 Slot: 6
	public override bool get_CanReduce() { }

	// RVA: 0x22C374C Offset: 0x22C374C VA: 0x22C374C Slot: 7
	public override Expression Reduce() { }

	// RVA: 0x22B38E0 Offset: 0x22B38E0 VA: 0x22B38E0
	internal static DynamicExpression Make(Type returnType, Type delegateType, CallSiteBinder binder, ReadOnlyCollection<Expression> arguments) { }

	// RVA: 0x22C385C Offset: 0x22C385C VA: 0x22C385C
	internal static DynamicExpression Make(Type returnType, Type delegateType, CallSiteBinder binder, Expression arg0) { }

	// RVA: 0x22C3984 Offset: 0x22C3984 VA: 0x22C3984
	internal static DynamicExpression Make(Type returnType, Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1) { }

	// RVA: 0x22C3AC0 Offset: 0x22C3AC0 VA: 0x22C3AC0
	internal static DynamicExpression Make(Type returnType, Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x22C3C18 Offset: 0x22C3C18 VA: 0x22C3C18
	internal static DynamicExpression Make(Type returnType, Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x22C3D8C Offset: 0x22C3D8C VA: 0x22C3D8C Slot: 5
	public override Type get_Type() { }

	// RVA: 0x22C3DFC Offset: 0x22C3DFC VA: 0x22C3DFC Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9138 Offset: 0xDA9138 VA: 0xDA9138
	// RVA: 0x22C3E04 Offset: 0x22C3E04 VA: 0x22C3E04
	public CallSiteBinder get_Binder() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9148 Offset: 0xDA9148 VA: 0xDA9148
	// RVA: 0x22C3E0C Offset: 0x22C3E0C VA: 0x22C3E0C Slot: 12
	public Type get_DelegateType() { }

	// RVA: 0x22C3824 Offset: 0x22C3824 VA: 0x22C3824
	public ReadOnlyCollection<Expression> get_Arguments() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9158 Offset: 0xDA9158 VA: 0xDA9158
	// RVA: 0x22C3E14 Offset: 0x22C3E14 VA: 0x22C3E14 Slot: 13
	internal virtual ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x22C3E58 Offset: 0x22C3E58 VA: 0x22C3E58 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9168 Offset: 0xDA9168 VA: 0xDA9168
	// RVA: 0x22C3F08 Offset: 0x22C3F08 VA: 0x22C3F08 Slot: 14
	internal virtual DynamicExpression Rewrite(Expression[] args) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA9178 Offset: 0xDA9178 VA: 0xDA9178
	// RVA: 0x22C3F4C Offset: 0x22C3F4C VA: 0x22C3F4C Slot: 10
	private Expression System.Linq.Expressions.IArgumentProvider.GetArgument(int index) { }

	// RVA: 0x22C3F90 Offset: 0x22C3F90 VA: 0x22C3F90 Slot: 11
	private int System.Linq.Expressions.IArgumentProvider.get_ArgumentCount() { }
}

// Namespace: System.Linq.Expressions
