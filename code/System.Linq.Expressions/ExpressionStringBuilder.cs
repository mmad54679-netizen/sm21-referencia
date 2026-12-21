// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 245374-245504

internal sealed class ExpressionStringBuilder : ExpressionVisitor // TypeDefIndex: 3207
{
	// Fields
	private readonly StringBuilder _out; // 0x10
	private Dictionary<object, int> _ids; // 0x18

	// Methods

	// RVA: 0x25C630C Offset: 0x25C630C VA: 0x25C630C
	private void .ctor() { }

	// RVA: 0x25C6378 Offset: 0x25C6378 VA: 0x25C6378 Slot: 3
	public override string ToString() { }

	// RVA: 0x25C6398 Offset: 0x25C6398 VA: 0x25C6398
	private int GetLabelId(LabelTarget label) { }

	// RVA: 0x25C6484 Offset: 0x25C6484 VA: 0x25C6484
	private int GetParamId(ParameterExpression p) { }

	// RVA: 0x25C639C Offset: 0x25C639C VA: 0x25C639C
	private int GetId(object o) { }

	// RVA: 0x25C6488 Offset: 0x25C6488 VA: 0x25C6488
	private void Out(string s) { }

	// RVA: 0x25C64A4 Offset: 0x25C64A4 VA: 0x25C64A4
	private void Out(char c) { }

	// RVA: 0x25B8BC4 Offset: 0x25B8BC4 VA: 0x25B8BC4
	internal static string ExpressionToString(Expression node) { }

	// RVA: 0x25C64C0 Offset: 0x25C64C0 VA: 0x25C64C0
	internal static string CatchBlockToString(CatchBlock node) { }

	// RVA: -1 Offset: -1
	private void VisitExpressions<T>(char open, ReadOnlyCollection<T> expressions, char close) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4FEF0 Offset: 0x1C4FEF0 VA: 0x1C4FEF0
	|-ExpressionStringBuilder.VisitExpressions<Expression>
	|-ExpressionStringBuilder.VisitExpressions<object>
	*/

	// RVA: -1 Offset: -1
	private void VisitExpressions<T>(char open, ReadOnlyCollection<T> expressions, char close, string seperator) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4FF80 Offset: 0x1C4FF80 VA: 0x1C4FF80
	|-ExpressionStringBuilder.VisitExpressions<object>
	*/

	// RVA: 0x25C6544 Offset: 0x25C6544 VA: 0x25C6544 Slot: 5
	protected internal override Expression VisitBinary(BinaryExpression node) { }

	// RVA: 0x25C69CC Offset: 0x25C69CC VA: 0x25C69CC Slot: 22
	protected internal override Expression VisitParameter(ParameterExpression node) { }

	// RVA: -1 Offset: -1 Slot: 15
	protected internal override Expression VisitLambda<T>(Expression<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB89A8 Offset: 0x1FB89A8 VA: 0x1FB89A8
	|-ExpressionStringBuilder.VisitLambda<object>
	*/

	// RVA: 0x25C6AD0 Offset: 0x25C6AD0 VA: 0x25C6AD0 Slot: 7
	protected internal override Expression VisitConditional(ConditionalExpression node) { }

	// RVA: 0x25C6BD0 Offset: 0x25C6BD0 VA: 0x25C6BD0 Slot: 8
	protected internal override Expression VisitConstant(ConstantExpression node) { }

	// RVA: 0x25C6D40 Offset: 0x25C6D40 VA: 0x25C6D40
	private void OutMember(Expression instance, MemberInfo member) { }

	// RVA: 0x25C6E04 Offset: 0x25C6E04 VA: 0x25C6E04 Slot: 17
	protected internal override Expression VisitMember(MemberExpression node) { }

	// RVA: 0x25C6E58 Offset: 0x25C6E58 VA: 0x25C6E58 Slot: 12
	protected internal override Expression VisitInvocation(InvocationExpression node) { }

	// RVA: 0x25C6F84 Offset: 0x25C6F84 VA: 0x25C6F84 Slot: 19
	protected internal override Expression VisitMethodCall(MethodCallExpression node) { }

	// RVA: 0x25C7174 Offset: 0x25C7174 VA: 0x25C7174 Slot: 20
	protected internal override Expression VisitNewArray(NewArrayExpression node) { }

	// RVA: 0x25C7294 Offset: 0x25C7294 VA: 0x25C7294 Slot: 21
	protected internal override Expression VisitNew(NewExpression node) { }

	// RVA: 0x25C7450 Offset: 0x25C7450 VA: 0x25C7450 Slot: 25
	protected internal override Expression VisitTypeBinary(TypeBinaryExpression node) { }

	// RVA: 0x25C7560 Offset: 0x25C7560 VA: 0x25C7560 Slot: 26
	protected internal override Expression VisitUnary(UnaryExpression node) { }

	// RVA: 0x25C790C Offset: 0x25C790C VA: 0x25C790C Slot: 6
	protected internal override Expression VisitBlock(BlockExpression node) { }

	// RVA: 0x25C7BAC Offset: 0x25C7BAC VA: 0x25C7BAC Slot: 9
	protected internal override Expression VisitDefault(DefaultExpression node) { }

	// RVA: 0x25C7C6C Offset: 0x25C7C6C VA: 0x25C7C6C Slot: 14
	protected internal override Expression VisitLabel(LabelExpression node) { }

	// RVA: 0x25C7DE0 Offset: 0x25C7DE0 VA: 0x25C7DE0 Slot: 11
	protected internal override Expression VisitGoto(GotoExpression node) { }

	// RVA: 0x25C7F08 Offset: 0x25C7F08 VA: 0x25C7F08 Slot: 16
	protected internal override Expression VisitLoop(LoopExpression node) { }

	// RVA: 0x25C7F78 Offset: 0x25C7F78 VA: 0x25C7F78 Slot: 23
	protected override CatchBlock VisitCatchBlock(CatchBlock node) { }

	// RVA: 0x25C8084 Offset: 0x25C8084 VA: 0x25C8084 Slot: 24
	protected internal override Expression VisitTry(TryExpression node) { }

	// RVA: 0x25C80F4 Offset: 0x25C80F4 VA: 0x25C80F4 Slot: 18
	protected internal override Expression VisitIndex(IndexExpression node) { }

	// RVA: 0x25C829C Offset: 0x25C829C VA: 0x25C829C Slot: 10
	protected internal override Expression VisitExtension(Expression node) { }

	// RVA: 0x25C7D00 Offset: 0x25C7D00 VA: 0x25C7D00
	private void DumpLabel(LabelTarget target) { }

	// RVA: 0x25C68B0 Offset: 0x25C68B0 VA: 0x25C68B0
	private static bool IsBool(Expression node) { }
}

// Namespace: System.Linq.Expressions
