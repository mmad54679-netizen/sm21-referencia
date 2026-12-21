// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 245597-245728

public abstract class ExpressionVisitor // TypeDefIndex: 3209
{
	// Methods

	// RVA: 0x1D843D0 Offset: 0x1D843D0 VA: 0x1D843D0
	protected void .ctor() { }

	// RVA: 0x1D843D8 Offset: 0x1D843D8 VA: 0x1D843D8 Slot: 4
	public virtual Expression Visit(Expression node) { }

	// RVA: 0x1D843FC Offset: 0x1D843FC VA: 0x1D843FC
	public ReadOnlyCollection<Expression> Visit(ReadOnlyCollection<Expression> nodes) { }

	// RVA: 0x1D84628 Offset: 0x1D84628 VA: 0x1D84628
	private Expression[] VisitArguments(IArgumentProvider nodes) { }

	// RVA: 0x1D84630 Offset: 0x1D84630 VA: 0x1D84630
	private ParameterExpression[] VisitParameters(IParameterProvider nodes, string callerName) { }

	// RVA: -1 Offset: -1
	public static ReadOnlyCollection<T> Visit<T>(ReadOnlyCollection<T> nodes, Func<T, T> elementVisitor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9410C Offset: 0x1C9410C VA: 0x1C9410C
	|-ExpressionVisitor.Visit<CatchBlock>
	|-ExpressionVisitor.Visit<object>
	*/

	// RVA: -1 Offset: -1
	public T VisitAndConvert<T>(T node, string callerName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1722490 Offset: 0x1722490 VA: 0x1722490
	|-ExpressionVisitor.VisitAndConvert<LambdaExpression>
	|-ExpressionVisitor.VisitAndConvert<ParameterExpression>
	|-ExpressionVisitor.VisitAndConvert<object>
	*/

	// RVA: -1 Offset: -1
	public ReadOnlyCollection<T> VisitAndConvert<T>(ReadOnlyCollection<T> nodes, string callerName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94320 Offset: 0x1C94320 VA: 0x1C94320
	|-ExpressionVisitor.VisitAndConvert<ParameterExpression>
	|-ExpressionVisitor.VisitAndConvert<object>
	*/

	// RVA: 0x1D84638 Offset: 0x1D84638 VA: 0x1D84638 Slot: 5
	protected internal virtual Expression VisitBinary(BinaryExpression node) { }

	// RVA: 0x1D84868 Offset: 0x1D84868 VA: 0x1D84868 Slot: 6
	protected internal virtual Expression VisitBlock(BlockExpression node) { }

	// RVA: 0x1D84948 Offset: 0x1D84948 VA: 0x1D84948 Slot: 7
	protected internal virtual Expression VisitConditional(ConditionalExpression node) { }

	// RVA: 0x1D849D8 Offset: 0x1D849D8 VA: 0x1D849D8 Slot: 8
	protected internal virtual Expression VisitConstant(ConstantExpression node) { }

	// RVA: 0x1D849E0 Offset: 0x1D849E0 VA: 0x1D849E0 Slot: 9
	protected internal virtual Expression VisitDefault(DefaultExpression node) { }

	// RVA: 0x1D849E8 Offset: 0x1D849E8 VA: 0x1D849E8 Slot: 10
	protected internal virtual Expression VisitExtension(Expression node) { }

	// RVA: 0x1D84A10 Offset: 0x1D84A10 VA: 0x1D84A10 Slot: 11
	protected internal virtual Expression VisitGoto(GotoExpression node) { }

	// RVA: 0x1D84B44 Offset: 0x1D84B44 VA: 0x1D84B44 Slot: 12
	protected internal virtual Expression VisitInvocation(InvocationExpression node) { }

	// RVA: 0x1D84BD4 Offset: 0x1D84BD4 VA: 0x1D84BD4 Slot: 13
	protected virtual LabelTarget VisitLabelTarget(LabelTarget node) { }

	// RVA: 0x1D84BDC Offset: 0x1D84BDC VA: 0x1D84BDC Slot: 14
	protected internal virtual Expression VisitLabel(LabelExpression node) { }

	// RVA: -1 Offset: -1 Slot: 15
	protected internal virtual Expression VisitLambda<T>(Expression<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB8B24 Offset: 0x1FB8B24 VA: 0x1FB8B24
	|-ExpressionVisitor.VisitLambda<object>
	*/

	// RVA: 0x1D84C48 Offset: 0x1D84C48 VA: 0x1D84C48 Slot: 16
	protected internal virtual Expression VisitLoop(LoopExpression node) { }

	// RVA: 0x1D84CD4 Offset: 0x1D84CD4 VA: 0x1D84CD4 Slot: 17
	protected internal virtual Expression VisitMember(MemberExpression node) { }

	// RVA: 0x1D84D14 Offset: 0x1D84D14 VA: 0x1D84D14 Slot: 18
	protected internal virtual Expression VisitIndex(IndexExpression node) { }

	// RVA: 0x1D84E24 Offset: 0x1D84E24 VA: 0x1D84E24 Slot: 19
	protected internal virtual Expression VisitMethodCall(MethodCallExpression node) { }

	// RVA: 0x1D84ED0 Offset: 0x1D84ED0 VA: 0x1D84ED0 Slot: 20
	protected internal virtual Expression VisitNewArray(NewArrayExpression node) { }

	// RVA: 0x1D84F08 Offset: 0x1D84F08 VA: 0x1D84F08 Slot: 21
	protected internal virtual Expression VisitNew(NewExpression node) { }

	// RVA: 0x1D84F54 Offset: 0x1D84F54 VA: 0x1D84F54 Slot: 22
	protected internal virtual Expression VisitParameter(ParameterExpression node) { }

	// RVA: 0x1D84F5C Offset: 0x1D84F5C VA: 0x1D84F5C Slot: 23
	protected virtual CatchBlock VisitCatchBlock(CatchBlock node) { }

	// RVA: 0x1D85018 Offset: 0x1D85018 VA: 0x1D85018 Slot: 24
	protected internal virtual Expression VisitTry(TryExpression node) { }

	// RVA: 0x1D85128 Offset: 0x1D85128 VA: 0x1D85128 Slot: 25
	protected internal virtual Expression VisitTypeBinary(TypeBinaryExpression node) { }

	// RVA: 0x1D85168 Offset: 0x1D85168 VA: 0x1D85168 Slot: 26
	protected internal virtual Expression VisitUnary(UnaryExpression node) { }

	// RVA: 0x1D851B4 Offset: 0x1D851B4 VA: 0x1D851B4
	private static UnaryExpression ValidateUnary(UnaryExpression before, UnaryExpression after) { }

	// RVA: 0x1D8470C Offset: 0x1D8470C VA: 0x1D8470C
	private static BinaryExpression ValidateBinary(BinaryExpression before, BinaryExpression after) { }

	// RVA: 0x1D852C0 Offset: 0x1D852C0 VA: 0x1D852C0
	private static void ValidateChildType(Type before, Type after, string methodName) { }

	// RVA: 0x1D85374 Offset: 0x1D85374 VA: 0x1D85374 Slot: 27
	protected internal virtual Expression VisitDynamic(DynamicExpression node) { }
}

// Namespace: System.Linq.Expressions
