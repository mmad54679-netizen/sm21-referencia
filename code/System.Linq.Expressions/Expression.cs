// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 242889-243690

public abstract class Expression // TypeDefIndex: 3140
{
	// Fields
	private static readonly CacheDict<Type, MethodInfo> s_lambdaDelegateCache; // 0x0
	private static CacheDict<Type, Func<Expression, string, bool, ReadOnlyCollection<ParameterExpression>, LambdaExpression>> s_lambdaFactories; // 0x8
	private static ConditionalWeakTable<Expression, Expression.ExtensionInfo> s_legacyCtorSupportTable; // 0x10

	// Properties
	public virtual ExpressionType NodeType { get; }
	public virtual Type Type { get; }
	public virtual bool CanReduce { get; }

	// Methods

	// RVA: 0x25AD0BC Offset: 0x25AD0BC VA: 0x25AD0BC
	public static BinaryExpression Assign(Expression left, Expression right) { }

	// RVA: 0x25AD480 Offset: 0x25AD480 VA: 0x25AD480
	private static BinaryExpression GetUserDefinedBinaryOperator(ExpressionType binaryType, string name, Expression left, Expression right, bool liftToNull) { }

	// RVA: 0x25AD9E8 Offset: 0x25AD9E8 VA: 0x25AD9E8
	private static BinaryExpression GetMethodBasedBinaryOperator(ExpressionType binaryType, Expression left, Expression right, MethodInfo method, bool liftToNull) { }

	// RVA: 0x25AE134 Offset: 0x25AE134 VA: 0x25AE134
	private static BinaryExpression GetMethodBasedAssignOperator(ExpressionType binaryType, Expression left, Expression right, MethodInfo method, LambdaExpression conversion, bool liftToNull) { }

	// RVA: 0x25AE58C Offset: 0x25AE58C VA: 0x25AE58C
	private static BinaryExpression GetUserDefinedBinaryOperatorOrThrow(ExpressionType binaryType, string name, Expression left, Expression right, bool liftToNull) { }

	// RVA: 0x25AE7BC Offset: 0x25AE7BC VA: 0x25AE7BC
	private static BinaryExpression GetUserDefinedAssignOperatorOrThrow(ExpressionType binaryType, string name, Expression left, Expression right, LambdaExpression conversion, bool liftToNull) { }

	// RVA: 0x25AD7C0 Offset: 0x25AD7C0 VA: 0x25AD7C0
	private static MethodInfo GetUserDefinedBinaryOperator(ExpressionType binaryType, Type leftType, Type rightType, string name) { }

	// RVA: 0x25AE9F4 Offset: 0x25AE9F4 VA: 0x25AE9F4
	private static bool IsLiftingConditionalLogicalOperator(Type left, Type right, MethodInfo method, ExpressionType binaryType) { }

	// RVA: 0x25AE01C Offset: 0x25AE01C VA: 0x25AE01C
	internal static bool ParameterIsAssignable(ParameterInfo pi, Type argType) { }

	// RVA: 0x25AE084 Offset: 0x25AE084 VA: 0x25AE084
	private static void ValidateParamswithOperandsOrThrow(Type paramType, Type operandType, ExpressionType exprType, string name) { }

	// RVA: 0x25ADEEC Offset: 0x25ADEEC VA: 0x25ADEEC
	private static void ValidateOperator(MethodInfo method) { }

	// RVA: 0x25AEA70 Offset: 0x25AEA70 VA: 0x25AEA70
	private static void ValidateMethodInfo(MethodInfo method, string paramName) { }

	// RVA: 0x25AEB28 Offset: 0x25AEB28 VA: 0x25AEB28
	private static bool IsNullComparison(Expression left, Expression right) { }

	// RVA: 0x25AEC28 Offset: 0x25AEC28 VA: 0x25AEC28
	private static bool IsNullConstant(Expression e) { }

	// RVA: 0x25AECC0 Offset: 0x25AECC0 VA: 0x25AECC0
	private static void ValidateUserDefinedConditionalLogicOperator(ExpressionType nodeType, Type left, Type right, MethodInfo method) { }

	// RVA: 0x25AF334 Offset: 0x25AF334 VA: 0x25AF334
	private static void VerifyOpTrueFalse(ExpressionType nodeType, Type left, MethodInfo opTrue, string paramName) { }

	// RVA: 0x25AF298 Offset: 0x25AF298 VA: 0x25AF298
	private static bool IsValidLiftedConditionalLogicalOperator(Type left, Type right, ParameterInfo[] pms) { }

	// RVA: 0x25AF4DC Offset: 0x25AF4DC VA: 0x25AF4DC
	public static BinaryExpression MakeBinary(ExpressionType binaryType, Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	// RVA: 0x25AF574 Offset: 0x25AF574 VA: 0x25AF574
	public static BinaryExpression MakeBinary(ExpressionType binaryType, Expression left, Expression right, bool liftToNull, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B5124 Offset: 0x25B5124 VA: 0x25B5124
	public static BinaryExpression Equal(Expression left, Expression right) { }

	// RVA: 0x25B2390 Offset: 0x25B2390 VA: 0x25B2390
	public static BinaryExpression Equal(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	// RVA: 0x25B5508 Offset: 0x25B5508 VA: 0x25B5508
	public static BinaryExpression ReferenceEqual(Expression left, Expression right) { }

	// RVA: 0x25B5648 Offset: 0x25B5648 VA: 0x25B5648
	public static BinaryExpression NotEqual(Expression left, Expression right) { }

	// RVA: 0x25B24AC Offset: 0x25B24AC VA: 0x25B24AC
	public static BinaryExpression NotEqual(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	// RVA: 0x25B56C4 Offset: 0x25B56C4 VA: 0x25B56C4
	public static BinaryExpression ReferenceNotEqual(Expression left, Expression right) { }

	// RVA: 0x25B51A0 Offset: 0x25B51A0 VA: 0x25B51A0
	private static BinaryExpression GetEqualityComparisonOperator(ExpressionType binaryType, string opName, Expression left, Expression right, bool liftToNull) { }

	// RVA: 0x25B5804 Offset: 0x25B5804 VA: 0x25B5804
	public static BinaryExpression GreaterThan(Expression left, Expression right) { }

	// RVA: 0x25B2158 Offset: 0x25B2158 VA: 0x25B2158
	public static BinaryExpression GreaterThan(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	// RVA: 0x25B5A70 Offset: 0x25B5A70 VA: 0x25B5A70
	public static BinaryExpression LessThan(Expression left, Expression right) { }

	// RVA: 0x25B1F20 Offset: 0x25B1F20 VA: 0x25B1F20
	public static BinaryExpression LessThan(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	// RVA: 0x25B5AEC Offset: 0x25B5AEC VA: 0x25B5AEC
	public static BinaryExpression GreaterThanOrEqual(Expression left, Expression right) { }

	// RVA: 0x25B2274 Offset: 0x25B2274 VA: 0x25B2274
	public static BinaryExpression GreaterThanOrEqual(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	// RVA: 0x25B5B68 Offset: 0x25B5B68 VA: 0x25B5B68
	public static BinaryExpression LessThanOrEqual(Expression left, Expression right) { }

	// RVA: 0x25B203C Offset: 0x25B203C VA: 0x25B203C
	public static BinaryExpression LessThanOrEqual(Expression left, Expression right, bool liftToNull, MethodInfo method) { }

	// RVA: 0x25B5880 Offset: 0x25B5880 VA: 0x25B5880
	private static BinaryExpression GetComparisonOperator(ExpressionType binaryType, string opName, Expression left, Expression right, bool liftToNull) { }

	// RVA: 0x25B5BE4 Offset: 0x25B5BE4 VA: 0x25B5BE4
	public static BinaryExpression AndAlso(Expression left, Expression right) { }

	// RVA: 0x25B13C0 Offset: 0x25B13C0 VA: 0x25B13C0
	public static BinaryExpression AndAlso(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B5C5C Offset: 0x25B5C5C VA: 0x25B5C5C
	public static BinaryExpression OrElse(Expression left, Expression right) { }

	// RVA: 0x25B1A20 Offset: 0x25B1A20 VA: 0x25B1A20
	public static BinaryExpression OrElse(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B27BC Offset: 0x25B27BC VA: 0x25B27BC
	public static BinaryExpression Coalesce(Expression left, Expression right, LambdaExpression conversion) { }

	// RVA: 0x25B5CD4 Offset: 0x25B5CD4 VA: 0x25B5CD4
	private static Type ValidateCoalesceArgTypes(Type left, Type right) { }

	// RVA: 0x25B5DD8 Offset: 0x25B5DD8 VA: 0x25B5DD8
	public static BinaryExpression Add(Expression left, Expression right) { }

	// RVA: 0x25B00C8 Offset: 0x25B00C8 VA: 0x25B00C8
	public static BinaryExpression Add(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B31B4 Offset: 0x25B31B4 VA: 0x25B31B4
	public static BinaryExpression AddAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25AE36C Offset: 0x25AE36C VA: 0x25AE36C
	private static void ValidateOpAssignConversionLambda(LambdaExpression conversion, Expression left, MethodInfo method, ExpressionType nodeType) { }

	// RVA: 0x25B4A4C Offset: 0x25B4A4C VA: 0x25B4A4C
	public static BinaryExpression AddAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B5E50 Offset: 0x25B5E50 VA: 0x25B5E50
	public static BinaryExpression AddChecked(Expression left, Expression right) { }

	// RVA: 0x25B02BC Offset: 0x25B02BC VA: 0x25B02BC
	public static BinaryExpression AddChecked(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B5EC8 Offset: 0x25B5EC8 VA: 0x25B5EC8
	public static BinaryExpression Subtract(Expression left, Expression right) { }

	// RVA: 0x25B04B0 Offset: 0x25B04B0 VA: 0x25B04B0
	public static BinaryExpression Subtract(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B4804 Offset: 0x25B4804 VA: 0x25B4804
	public static BinaryExpression SubtractAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B4C94 Offset: 0x25B4C94 VA: 0x25B4C94
	public static BinaryExpression SubtractAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B5F40 Offset: 0x25B5F40 VA: 0x25B5F40
	public static BinaryExpression SubtractChecked(Expression left, Expression right) { }

	// RVA: 0x25B06A4 Offset: 0x25B06A4 VA: 0x25B06A4
	public static BinaryExpression SubtractChecked(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B5FB8 Offset: 0x25B5FB8 VA: 0x25B5FB8
	public static BinaryExpression Divide(Expression left, Expression right) { }

	// RVA: 0x25B0C80 Offset: 0x25B0C80 VA: 0x25B0C80
	public static BinaryExpression Divide(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B3644 Offset: 0x25B3644 VA: 0x25B3644
	public static BinaryExpression DivideAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B6030 Offset: 0x25B6030 VA: 0x25B6030
	public static BinaryExpression Modulo(Expression left, Expression right) { }

	// RVA: 0x25B0E74 Offset: 0x25B0E74 VA: 0x25B0E74
	public static BinaryExpression Modulo(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B3D34 Offset: 0x25B3D34 VA: 0x25B3D34
	public static BinaryExpression ModuloAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B60A8 Offset: 0x25B60A8 VA: 0x25B60A8
	public static BinaryExpression Multiply(Expression left, Expression right) { }

	// RVA: 0x25B0898 Offset: 0x25B0898 VA: 0x25B0898
	public static BinaryExpression Multiply(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B3F7C Offset: 0x25B3F7C VA: 0x25B3F7C
	public static BinaryExpression MultiplyAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B4EDC Offset: 0x25B4EDC VA: 0x25B4EDC
	public static BinaryExpression MultiplyAssignChecked(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B6120 Offset: 0x25B6120 VA: 0x25B6120
	public static BinaryExpression MultiplyChecked(Expression left, Expression right) { }

	// RVA: 0x25B0A8C Offset: 0x25B0A8C VA: 0x25B0A8C
	public static BinaryExpression MultiplyChecked(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B6198 Offset: 0x25B6198 VA: 0x25B6198
	private static bool IsSimpleShift(Type left, Type right) { }

	// RVA: 0x25B6260 Offset: 0x25B6260 VA: 0x25B6260
	private static Type GetResultTypeOfShift(Type left, Type right) { }

	// RVA: 0x25B6394 Offset: 0x25B6394 VA: 0x25B6394
	public static BinaryExpression LeftShift(Expression left, Expression right) { }

	// RVA: 0x25B2F98 Offset: 0x25B2F98 VA: 0x25B2F98
	public static BinaryExpression LeftShift(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B3AD4 Offset: 0x25B3AD4 VA: 0x25B3AD4
	public static BinaryExpression LeftShiftAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B640C Offset: 0x25B640C VA: 0x25B640C
	public static BinaryExpression RightShift(Expression left, Expression right) { }

	// RVA: 0x25B2D7C Offset: 0x25B2D7C VA: 0x25B2D7C
	public static BinaryExpression RightShift(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B45A4 Offset: 0x25B45A4 VA: 0x25B45A4
	public static BinaryExpression RightShiftAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B6484 Offset: 0x25B6484 VA: 0x25B6484
	public static BinaryExpression And(Expression left, Expression right) { }

	// RVA: 0x25B11CC Offset: 0x25B11CC VA: 0x25B11CC
	public static BinaryExpression And(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B33FC Offset: 0x25B33FC VA: 0x25B33FC
	public static BinaryExpression AndAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B64FC Offset: 0x25B64FC VA: 0x25B64FC
	public static BinaryExpression Or(Expression left, Expression right) { }

	// RVA: 0x25B182C Offset: 0x25B182C VA: 0x25B182C
	public static BinaryExpression Or(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B41C4 Offset: 0x25B41C4 VA: 0x25B41C4
	public static BinaryExpression OrAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B6574 Offset: 0x25B6574 VA: 0x25B6574
	public static BinaryExpression ExclusiveOr(Expression left, Expression right) { }

	// RVA: 0x25B25C8 Offset: 0x25B25C8 VA: 0x25B25C8
	public static BinaryExpression ExclusiveOr(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B388C Offset: 0x25B388C VA: 0x25B388C
	public static BinaryExpression ExclusiveOrAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B1068 Offset: 0x25B1068 VA: 0x25B1068
	public static BinaryExpression Power(Expression left, Expression right, MethodInfo method) { }

	// RVA: 0x25B440C Offset: 0x25B440C VA: 0x25B440C
	public static BinaryExpression PowerAssign(Expression left, Expression right, MethodInfo method, LambdaExpression conversion) { }

	// RVA: 0x25B2BC4 Offset: 0x25B2BC4 VA: 0x25B2BC4
	public static BinaryExpression ArrayIndex(Expression array, Expression index) { }

	// RVA: 0x25B65EC Offset: 0x25B65EC VA: 0x25B65EC
	public static BlockExpression Block(Expression arg0, Expression arg1) { }

	// RVA: 0x25B6690 Offset: 0x25B6690 VA: 0x25B6690
	public static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x25B6754 Offset: 0x25B6754 VA: 0x25B6754
	public static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x25B6840 Offset: 0x25B6840 VA: 0x25B6840
	public static BlockExpression Block(Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	// RVA: 0x25B694C Offset: 0x25B694C VA: 0x25B694C
	public static BlockExpression Block(IEnumerable<Expression> expressions) { }

	// RVA: 0x25B6B44 Offset: 0x25B6B44 VA: 0x25B6B44
	public static BlockExpression Block(Type type, Expression[] expressions) { }

	// RVA: 0x25B6BD0 Offset: 0x25B6BD0 VA: 0x25B6BD0
	public static BlockExpression Block(Type type, IEnumerable<Expression> expressions) { }

	// RVA: 0x25B6E60 Offset: 0x25B6E60 VA: 0x25B6E60
	public static BlockExpression Block(IEnumerable<ParameterExpression> variables, Expression[] expressions) { }

	// RVA: 0x25B6ED4 Offset: 0x25B6ED4 VA: 0x25B6ED4
	public static BlockExpression Block(Type type, IEnumerable<ParameterExpression> variables, Expression[] expressions) { }

	// RVA: 0x25B69E4 Offset: 0x25B69E4 VA: 0x25B69E4
	public static BlockExpression Block(IEnumerable<ParameterExpression> variables, IEnumerable<Expression> expressions) { }

	// RVA: 0x25B6C78 Offset: 0x25B6C78 VA: 0x25B6C78
	public static BlockExpression Block(Type type, IEnumerable<ParameterExpression> variables, IEnumerable<Expression> expressions) { }

	// RVA: 0x25B7970 Offset: 0x25B7970 VA: 0x25B7970
	private static BlockExpression BlockCore(Type type, ReadOnlyCollection<ParameterExpression> variables, ReadOnlyCollection<Expression> expressions) { }

	// RVA: 0x25B7C6C Offset: 0x25B7C6C VA: 0x25B7C6C
	internal static void ValidateVariables(ReadOnlyCollection<ParameterExpression> varList, string collectionName) { }

	// RVA: 0x25B70AC Offset: 0x25B70AC VA: 0x25B70AC
	private static BlockExpression GetOptimizedBlockExpression(IReadOnlyList<Expression> expressions) { }

	// RVA: 0x25B7DE0 Offset: 0x25B7DE0 VA: 0x25B7DE0
	public static CatchBlock MakeCatchBlock(Type type, ParameterExpression variable, Expression body, Expression filter) { }

	// RVA: 0x25B7FE0 Offset: 0x25B7FE0 VA: 0x25B7FE0
	public static ConditionalExpression Condition(Expression test, Expression ifTrue, Expression ifFalse) { }

	// RVA: 0x25B8178 Offset: 0x25B8178 VA: 0x25B8178
	public static ConditionalExpression Condition(Expression test, Expression ifTrue, Expression ifFalse, Type type) { }

	// RVA: 0x25B8378 Offset: 0x25B8378 VA: 0x25B8378
	public static ConditionalExpression IfThen(Expression test, Expression ifTrue) { }

	// RVA: 0x25B84D8 Offset: 0x25B84D8 VA: 0x25B84D8
	public static ConstantExpression Constant(object value) { }

	// RVA: 0x25B853C Offset: 0x25B853C VA: 0x25B853C
	public static ConstantExpression Constant(object value, Type type) { }

	// RVA: 0x25B8438 Offset: 0x25B8438 VA: 0x25B8438
	public static DefaultExpression Empty() { }

	// RVA: 0x25B872C Offset: 0x25B872C VA: 0x25B872C
	public static DefaultExpression Default(Type type) { }

	// RVA: 0x25B87B8 Offset: 0x25B87B8 VA: 0x25B87B8
	protected void .ctor() { }

	// RVA: 0x25B87C0 Offset: 0x25B87C0 VA: 0x25B87C0 Slot: 4
	public virtual ExpressionType get_NodeType() { }

	// RVA: 0x25B88B4 Offset: 0x25B88B4 VA: 0x25B88B4 Slot: 5
	public virtual Type get_Type() { }

	// RVA: 0x25B89A8 Offset: 0x25B89A8 VA: 0x25B89A8 Slot: 6
	public virtual bool get_CanReduce() { }

	// RVA: 0x25B89B0 Offset: 0x25B89B0 VA: 0x25B89B0 Slot: 7
	public virtual Expression Reduce() { }

	// RVA: 0x25B8A20 Offset: 0x25B8A20 VA: 0x25B8A20 Slot: 8
	protected internal virtual Expression VisitChildren(ExpressionVisitor visitor) { }

	// RVA: 0x25B8B98 Offset: 0x25B8B98 VA: 0x25B8B98 Slot: 9
	protected internal virtual Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x25B8AB8 Offset: 0x25B8AB8 VA: 0x25B8AB8
	public Expression ReduceAndCheck() { }

	// RVA: 0x25B8BC0 Offset: 0x25B8BC0 VA: 0x25B8BC0 Slot: 3
	public override string ToString() { }

	// RVA: 0x25B6F50 Offset: 0x25B6F50 VA: 0x25B6F50
	private static void RequiresCanRead(IReadOnlyList<Expression> items, string paramName) { }

	// RVA: 0x25AD25C Offset: 0x25AD25C VA: 0x25AD25C
	private static void RequiresCanWrite(Expression expression, string paramName) { }

	// RVA: 0x25B8C44 Offset: 0x25B8C44 VA: 0x25B8C44
	public static GotoExpression Break(LabelTarget target) { }

	// RVA: 0x25B8DCC Offset: 0x25B8DCC VA: 0x25B8DCC
	public static GotoExpression Return(LabelTarget target) { }

	// RVA: 0x25B8E7C Offset: 0x25B8E7C VA: 0x25B8E7C
	public static GotoExpression Return(LabelTarget target, Expression value) { }

	// RVA: 0x25B8F38 Offset: 0x25B8F38 VA: 0x25B8F38
	public static GotoExpression Goto(LabelTarget target, Type type) { }

	// RVA: 0x25B8FB4 Offset: 0x25B8FB4 VA: 0x25B8FB4
	public static GotoExpression Goto(LabelTarget target, Expression value) { }

	// RVA: 0x25B8CF4 Offset: 0x25B8CF4 VA: 0x25B8CF4
	public static GotoExpression MakeGoto(GotoExpressionKind kind, LabelTarget target, Expression value, Type type) { }

	// RVA: 0x25B9070 Offset: 0x25B9070 VA: 0x25B9070
	private static void ValidateGoto(LabelTarget target, ref Expression value, string targetParameter, string valueParameter, Type type) { }

	// RVA: 0x25B91F8 Offset: 0x25B91F8 VA: 0x25B91F8
	private static void ValidateGotoType(Type expectedType, ref Expression value, string paramName) { }

	// RVA: 0x25B9344 Offset: 0x25B9344 VA: 0x25B9344
	public static IndexExpression MakeIndex(Expression instance, PropertyInfo indexer, IEnumerable<Expression> arguments) { }

	// RVA: 0x25B9854 Offset: 0x25B9854 VA: 0x25B9854
	public static IndexExpression ArrayAccess(Expression array, Expression[] indexes) { }

	// RVA: 0x25B94A8 Offset: 0x25B94A8 VA: 0x25B94A8
	public static IndexExpression ArrayAccess(Expression array, IEnumerable<Expression> indexes) { }

	// RVA: 0x25B98C8 Offset: 0x25B98C8 VA: 0x25B98C8
	public static IndexExpression Property(Expression instance, PropertyInfo indexer, Expression[] arguments) { }

	// RVA: 0x25B9404 Offset: 0x25B9404 VA: 0x25B9404
	public static IndexExpression Property(Expression instance, PropertyInfo indexer, IEnumerable<Expression> arguments) { }

	// RVA: 0x25B9944 Offset: 0x25B9944 VA: 0x25B9944
	private static IndexExpression MakeIndexProperty(Expression instance, PropertyInfo indexer, string paramName, ReadOnlyCollection<Expression> argList) { }

	// RVA: 0x25B9A04 Offset: 0x25B9A04 VA: 0x25B9A04
	private static void ValidateIndexedProperty(Expression instance, PropertyInfo indexer, string paramName, ref ReadOnlyCollection<Expression> argList) { }

	// RVA: 0x25B9FB0 Offset: 0x25B9FB0 VA: 0x25B9FB0
	private static void ValidateAccessor(Expression instance, MethodInfo method, ParameterInfo[] indexes, ref ReadOnlyCollection<Expression> arguments, string paramName) { }

	// RVA: 0x25BA1E8 Offset: 0x25BA1E8 VA: 0x25BA1E8
	private static void ValidateAccessorArgumentTypes(MethodInfo method, ParameterInfo[] indexes, ref ReadOnlyCollection<Expression> arguments, string paramName) { }

	// RVA: 0x25BA58C Offset: 0x25BA58C VA: 0x25BA58C
	internal static InvocationExpression Invoke(Expression expression) { }

	// RVA: 0x25BA85C Offset: 0x25BA85C VA: 0x25BA85C
	internal static InvocationExpression Invoke(Expression expression, Expression arg0) { }

	// RVA: 0x25BA9C0 Offset: 0x25BA9C0 VA: 0x25BA9C0
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1) { }

	// RVA: 0x25BAB5C Offset: 0x25BAB5C VA: 0x25BAB5C
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x25BAD44 Offset: 0x25BAD44 VA: 0x25BAD44
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x25BAF70 Offset: 0x25BAF70 VA: 0x25BAF70
	internal static InvocationExpression Invoke(Expression expression, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	// RVA: 0x25BB1F0 Offset: 0x25BB1F0 VA: 0x25BB1F0
	public static InvocationExpression Invoke(Expression expression, Expression[] arguments) { }

	// RVA: 0x25BB264 Offset: 0x25BB264 VA: 0x25BB264
	public static InvocationExpression Invoke(Expression expression, IEnumerable<Expression> arguments) { }

	// RVA: 0x25BA688 Offset: 0x25BA688 VA: 0x25BA688
	internal static MethodInfo GetInvokeMethod(Expression expression) { }

	// RVA: 0x25BBBC8 Offset: 0x25BBBC8 VA: 0x25BBBC8
	public static LabelExpression Label(LabelTarget target) { }

	// RVA: 0x25BBC30 Offset: 0x25BBC30 VA: 0x25BBC30
	public static LabelExpression Label(LabelTarget target, Expression defaultValue) { }

	// RVA: 0x25BBCF0 Offset: 0x25BBCF0 VA: 0x25BBCF0
	public static LabelTarget Label() { }

	// RVA: 0x25BBE30 Offset: 0x25BBE30 VA: 0x25BBE30
	public static LabelTarget Label(string name) { }

	// RVA: 0x25BBED8 Offset: 0x25BBED8 VA: 0x25BBED8
	public static LabelTarget Label(Type type) { }

	// RVA: 0x25BBD94 Offset: 0x25BBD94 VA: 0x25BBD94
	public static LabelTarget Label(Type type, string name) { }

	// RVA: 0x25BBF40 Offset: 0x25BBF40 VA: 0x25BBF40
	internal static LambdaExpression CreateLambda(Type delegateType, Expression body, string name, bool tailCall, ReadOnlyCollection<ParameterExpression> parameters) { }

	// RVA: -1 Offset: -1
	public static Expression<TDelegate> Lambda<TDelegate>(Expression body, ParameterExpression[] parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB9354 Offset: 0x1FB9354 VA: 0x1FB9354
	|-Expression.Lambda<Func<BestTeamAwardRec, bool>>
	|-Expression.Lambda<Func<CareerItemRec, bool>>
	|-Expression.Lambda<Func<ContinentalCompScheduleRec, bool>>
	|-Expression.Lambda<Func<CupScheduleRec, bool>>
	|-Expression.Lambda<Func<FixtureClubRec, bool>>
	|-Expression.Lambda<Func<FixturePlayerRec, bool>>
	|-Expression.Lambda<Func<FixtureRec, bool>>
	|-Expression.Lambda<Func<GameAssistEventRec, bool>>
	|-Expression.Lambda<Func<GameDisciplinaryEventRec, bool>>
	|-Expression.Lambda<Func<GameGoalEventRec, bool>>
	|-Expression.Lambda<Func<GameInjuryEventRec, bool>>
	|-Expression.Lambda<Func<GameSubEventRec, bool>>
	|-Expression.Lambda<Func<LeagueScheduleRec, bool>>
	|-Expression.Lambda<Func<PlayerAwardRec, bool>>
	|-Expression.Lambda<Func<RetiredPlayerRec, bool>>
	|-Expression.Lambda<Func<MemberInfo, MemberInfo, bool>>
	|-Expression.Lambda<object>
	*/

	// RVA: -1 Offset: -1
	public static Expression<TDelegate> Lambda<TDelegate>(Expression body, IEnumerable<ParameterExpression> parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB92C8 Offset: 0x1FB92C8 VA: 0x1FB92C8
	|-Expression.Lambda<object>
	*/

	// RVA: -1 Offset: -1
	public static Expression<TDelegate> Lambda<TDelegate>(Expression body, bool tailCall, IEnumerable<ParameterExpression> parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB9230 Offset: 0x1FB9230 VA: 0x1FB9230
	|-Expression.Lambda<object>
	*/

	// RVA: -1 Offset: -1
	public static Expression<TDelegate> Lambda<TDelegate>(Expression body, string name, bool tailCall, IEnumerable<ParameterExpression> parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB93DC Offset: 0x1FB93DC VA: 0x1FB93DC
	|-Expression.Lambda<object>
	*/

	// RVA: 0x25BC338 Offset: 0x25BC338 VA: 0x25BC338
	public static LambdaExpression Lambda(Type delegateType, Expression body, ParameterExpression[] parameters) { }

	// RVA: 0x25BC3BC Offset: 0x25BC3BC VA: 0x25BC3BC
	public static LambdaExpression Lambda(Type delegateType, Expression body, string name, bool tailCall, IEnumerable<ParameterExpression> parameters) { }

	// RVA: 0x25BC48C Offset: 0x25BC48C VA: 0x25BC48C
	private static void ValidateLambdaArgs(Type delegateType, ref Expression body, ReadOnlyCollection<ParameterExpression> parameters, string paramName) { }

	// RVA: 0x25BCA30 Offset: 0x25BCA30 VA: 0x25BCA30
	private static Expression.TryGetFuncActionArgsResult ValidateTryGetFuncActionArgs(Type[] typeArgs) { }

	// RVA: 0x25BCB84 Offset: 0x25BCB84 VA: 0x25BCB84
	public static Type GetFuncType(Type[] typeArgs) { }

	// RVA: 0x25BCCE0 Offset: 0x25BCCE0 VA: 0x25BCCE0
	public static Type GetActionType(Type[] typeArgs) { }

	// RVA: 0x25BCE3C Offset: 0x25BCE3C VA: 0x25BCE3C
	public static LoopExpression Loop(Expression body, LabelTarget break, LabelTarget continue) { }

	// RVA: 0x25BCF50 Offset: 0x25BCF50 VA: 0x25BCF50
	public static MemberExpression Field(Expression expression, FieldInfo field) { }

	// RVA: 0x25BD0C4 Offset: 0x25BD0C4 VA: 0x25BD0C4
	public static MemberExpression Field(Expression expression, string fieldName) { }

	// RVA: 0x25BD220 Offset: 0x25BD220 VA: 0x25BD220
	public static MemberExpression Property(Expression expression, string propertyName) { }

	// RVA: 0x25BD370 Offset: 0x25BD370 VA: 0x25BD370
	public static MemberExpression Property(Expression expression, PropertyInfo property) { }

	// RVA: 0x25BD5BC Offset: 0x25BD5BC VA: 0x25BD5BC
	public static MemberExpression Property(Expression expression, MethodInfo propertyAccessor) { }

	// RVA: 0x25BD664 Offset: 0x25BD664 VA: 0x25BD664
	private static PropertyInfo GetProperty(MethodInfo mi, string paramName, int index = -1) { }

	// RVA: 0x25BD8BC Offset: 0x25BD8BC VA: 0x25BD8BC
	private static bool CheckMethod(MethodInfo method, MethodInfo propertyMethod) { }

	// RVA: 0x25BD998 Offset: 0x25BD998 VA: 0x25BD998
	public static MemberExpression MakeMemberAccess(Expression expression, MemberInfo member) { }

	// RVA: 0x25BDB24 Offset: 0x25BDB24 VA: 0x25BDB24
	internal static MethodCallExpression Call(MethodInfo method) { }

	// RVA: 0x25BDC7C Offset: 0x25BDC7C VA: 0x25BDC7C
	public static MethodCallExpression Call(MethodInfo method, Expression arg0) { }

	// RVA: 0x25BDDB8 Offset: 0x25BDDB8 VA: 0x25BDDB8
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1) { }

	// RVA: 0x25BDF50 Offset: 0x25BDF50 VA: 0x25BDF50
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x25BE144 Offset: 0x25BE144 VA: 0x25BE144
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x25BE394 Offset: 0x25BE394 VA: 0x25BE394
	public static MethodCallExpression Call(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	// RVA: 0x25BE648 Offset: 0x25BE648 VA: 0x25BE648
	public static MethodCallExpression Call(MethodInfo method, Expression[] arguments) { }

	// RVA: 0x25BE73C Offset: 0x25BE73C VA: 0x25BE73C
	public static MethodCallExpression Call(MethodInfo method, IEnumerable<Expression> arguments) { }

	// RVA: 0x25BF154 Offset: 0x25BF154 VA: 0x25BF154
	public static MethodCallExpression Call(Expression instance, MethodInfo method) { }

	// RVA: 0x25BE6C0 Offset: 0x25BE6C0 VA: 0x25BE6C0
	public static MethodCallExpression Call(Expression instance, MethodInfo method, Expression[] arguments) { }

	// RVA: 0x25BF24C Offset: 0x25BF24C VA: 0x25BF24C
	internal static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0) { }

	// RVA: 0x25BF3B8 Offset: 0x25BF3B8 VA: 0x25BF3B8
	public static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0, Expression arg1) { }

	// RVA: 0x25BF584 Offset: 0x25BF584 VA: 0x25BF584
	public static MethodCallExpression Call(Expression instance, MethodInfo method, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x25BF7B0 Offset: 0x25BF7B0 VA: 0x25BF7B0
	public static MethodCallExpression Call(Expression instance, string methodName, Type[] typeArguments, Expression[] arguments) { }

	// RVA: 0x25BE7B4 Offset: 0x25BE7B4 VA: 0x25BE7B4
	public static MethodCallExpression Call(Expression instance, MethodInfo method, IEnumerable<Expression> arguments) { }

	// RVA: 0x25BDBE4 Offset: 0x25BDBE4 VA: 0x25BDBE4
	private static ParameterInfo[] ValidateMethodAndGetParameters(Expression instance, MethodInfo method) { }

	// RVA: 0x25BFBA0 Offset: 0x25BFBA0 VA: 0x25BFBA0
	private static void ValidateStaticOrInstanceMethod(Expression instance, MethodInfo method) { }

	// RVA: 0x25BA14C Offset: 0x25BA14C VA: 0x25BA14C
	private static void ValidateCallInstanceType(Type instanceType, MethodInfo method) { }

	// RVA: 0x25BBBC0 Offset: 0x25BBBC0 VA: 0x25BBBC0
	private static void ValidateArgumentTypes(MethodBase method, ExpressionType nodeKind, ref ReadOnlyCollection<Expression> arguments, string methodParamName) { }

	// RVA: 0x25BA84C Offset: 0x25BA84C VA: 0x25BA84C
	private static ParameterInfo[] GetParametersForValidation(MethodBase method, ExpressionType nodeKind) { }

	// RVA: 0x25BA854 Offset: 0x25BA854 VA: 0x25BA854
	private static void ValidateArgumentCount(MethodBase method, ExpressionType nodeKind, int count, ParameterInfo[] pis) { }

	// RVA: 0x25BA9B4 Offset: 0x25BA9B4 VA: 0x25BA9B4
	private static Expression ValidateOneArgument(MethodBase method, ExpressionType nodeKind, Expression arg, ParameterInfo pi, string methodParamName, string argumentParamName) { }

	// RVA: 0x25B933C Offset: 0x25B933C VA: 0x25B933C
	private static bool TryQuote(Type parameterType, ref Expression argument) { }

	// RVA: 0x25BF930 Offset: 0x25BF930 VA: 0x25BF930
	private static MethodInfo FindMethod(Type type, string methodName, Type[] typeArgs, Expression[] args, BindingFlags flags) { }

	// RVA: 0x25BFD44 Offset: 0x25BFD44 VA: 0x25BFD44
	private static bool IsCompatible(MethodBase m, Expression[] arguments) { }

	// RVA: 0x25BFC8C Offset: 0x25BFC8C VA: 0x25BFC8C
	private static MethodInfo ApplyTypeArgs(MethodInfo m, Type[] typeArgs) { }

	// RVA: 0x25BFF40 Offset: 0x25BFF40 VA: 0x25BFF40
	public static NewArrayExpression NewArrayInit(Type type, Expression[] initializers) { }

	// RVA: 0x25BFFB4 Offset: 0x25BFFB4 VA: 0x25BFFB4
	public static NewArrayExpression NewArrayInit(Type type, IEnumerable<Expression> initializers) { }

	// RVA: 0x25C0314 Offset: 0x25C0314 VA: 0x25C0314
	public static NewArrayExpression NewArrayBounds(Type type, IEnumerable<Expression> bounds) { }

	// RVA: 0x25C051C Offset: 0x25C051C VA: 0x25C051C
	public static NewExpression New(ConstructorInfo constructor, Expression[] arguments) { }

	// RVA: 0x25C0590 Offset: 0x25C0590 VA: 0x25C0590
	public static NewExpression New(ConstructorInfo constructor, IEnumerable<Expression> arguments) { }

	// RVA: 0x25C0754 Offset: 0x25C0754 VA: 0x25C0754
	public static NewExpression New(ConstructorInfo constructor, IEnumerable<Expression> arguments, IEnumerable<MemberInfo> members) { }

	// RVA: 0x25C08B4 Offset: 0x25C08B4 VA: 0x25C08B4
	private static void ValidateNewArgs(ConstructorInfo constructor, ref ReadOnlyCollection<Expression> arguments, ref ReadOnlyCollection<MemberInfo> members) { }

	// RVA: 0x25C103C Offset: 0x25C103C VA: 0x25C103C
	private static void ValidateAnonymousTypeMember(ref MemberInfo member, out Type memberType, string paramName, int index) { }

	// RVA: 0x25C06D4 Offset: 0x25C06D4 VA: 0x25C06D4
	private static void ValidateConstructor(ConstructorInfo constructor, string paramName) { }

	// RVA: 0x25C12C0 Offset: 0x25C12C0 VA: 0x25C12C0
	public static ParameterExpression Parameter(Type type) { }

	// RVA: 0x25C1328 Offset: 0x25C1328 VA: 0x25C1328
	public static ParameterExpression Parameter(Type type, string name) { }

	// RVA: 0x25C14C8 Offset: 0x25C14C8 VA: 0x25C14C8
	public static ParameterExpression Variable(Type type, string name) { }

	// RVA: 0x25C13E4 Offset: 0x25C13E4 VA: 0x25C13E4
	private static void Validate(Type type, bool allowByRef) { }

	// RVA: 0x25C1550 Offset: 0x25C1550 VA: 0x25C1550
	public static TryExpression TryFinally(Expression body, Expression finally) { }

	// RVA: 0x25C15D0 Offset: 0x25C15D0 VA: 0x25C15D0
	public static TryExpression MakeTry(Type type, Expression body, Expression finally, Expression fault, IEnumerable<CatchBlock> handlers) { }

	// RVA: 0x25C17A0 Offset: 0x25C17A0 VA: 0x25C17A0
	private static void ValidateTryAndCatchHaveSameType(Type type, Expression tryBody, ReadOnlyCollection<CatchBlock> handlers) { }

	// RVA: 0x25C1FD4 Offset: 0x25C1FD4 VA: 0x25C1FD4
	public static TypeBinaryExpression TypeIs(Expression expression, Type type) { }

	// RVA: 0x25C20B0 Offset: 0x25C20B0 VA: 0x25C20B0
	public static TypeBinaryExpression TypeEqual(Expression expression, Type type) { }

	// RVA: 0x25C218C Offset: 0x25C218C VA: 0x25C218C
	public static UnaryExpression MakeUnary(ExpressionType unaryType, Expression operand, Type type, MethodInfo method) { }

	// RVA: 0x25C3FC4 Offset: 0x25C3FC4 VA: 0x25C3FC4
	private static UnaryExpression GetUserDefinedUnaryOperatorOrThrow(ExpressionType unaryType, string name, Expression operand) { }

	// RVA: 0x25C4160 Offset: 0x25C4160 VA: 0x25C4160
	private static UnaryExpression GetUserDefinedUnaryOperator(ExpressionType unaryType, string name, Expression operand) { }

	// RVA: 0x25C4400 Offset: 0x25C4400 VA: 0x25C4400
	private static UnaryExpression GetMethodBasedUnaryOperator(ExpressionType unaryType, Expression operand, MethodInfo method) { }

	// RVA: 0x25C4730 Offset: 0x25C4730 VA: 0x25C4730
	private static UnaryExpression GetUserDefinedCoercionOrThrow(ExpressionType coercionType, Expression expression, Type convertToType) { }

	// RVA: 0x25C47E8 Offset: 0x25C47E8 VA: 0x25C47E8
	private static UnaryExpression GetUserDefinedCoercion(ExpressionType coercionType, Expression expression, Type convertToType) { }

	// RVA: 0x25C48AC Offset: 0x25C48AC VA: 0x25C48AC
	private static UnaryExpression GetMethodBasedCoercionOperator(ExpressionType unaryType, Expression operand, Type convertToType, MethodInfo method) { }

	// RVA: 0x25C4BAC Offset: 0x25C4BAC VA: 0x25C4BAC
	public static UnaryExpression Negate(Expression expression) { }

	// RVA: 0x25C2760 Offset: 0x25C2760 VA: 0x25C2760
	public static UnaryExpression Negate(Expression expression, MethodInfo method) { }

	// RVA: 0x25C3830 Offset: 0x25C3830 VA: 0x25C3830
	public static UnaryExpression UnaryPlus(Expression expression, MethodInfo method) { }

	// RVA: 0x25C4C14 Offset: 0x25C4C14 VA: 0x25C4C14
	public static UnaryExpression NegateChecked(Expression expression) { }

	// RVA: 0x25C28E0 Offset: 0x25C28E0 VA: 0x25C28E0
	public static UnaryExpression NegateChecked(Expression expression, MethodInfo method) { }

	// RVA: 0x25C4C7C Offset: 0x25C4C7C VA: 0x25C4C7C
	public static UnaryExpression Not(Expression expression) { }

	// RVA: 0x25C2A60 Offset: 0x25C2A60 VA: 0x25C2A60
	public static UnaryExpression Not(Expression expression, MethodInfo method) { }

	// RVA: 0x25C2C00 Offset: 0x25C2C00 VA: 0x25C2C00
	public static UnaryExpression IsFalse(Expression expression, MethodInfo method) { }

	// RVA: 0x25C2D64 Offset: 0x25C2D64 VA: 0x25C2D64
	public static UnaryExpression IsTrue(Expression expression, MethodInfo method) { }

	// RVA: 0x25C2EC8 Offset: 0x25C2EC8 VA: 0x25C2EC8
	public static UnaryExpression OnesComplement(Expression expression, MethodInfo method) { }

	// RVA: 0x25C3630 Offset: 0x25C3630 VA: 0x25C3630
	public static UnaryExpression TypeAs(Expression expression, Type type) { }

	// RVA: 0x25C3994 Offset: 0x25C3994 VA: 0x25C3994
	public static UnaryExpression Unbox(Expression expression, Type type) { }

	// RVA: 0x25C4CE4 Offset: 0x25C4CE4 VA: 0x25C4CE4
	public static UnaryExpression Convert(Expression expression, Type type) { }

	// RVA: 0x25C31E4 Offset: 0x25C31E4 VA: 0x25C31E4
	public static UnaryExpression Convert(Expression expression, Type type, MethodInfo method) { }

	// RVA: 0x25C4D5C Offset: 0x25C4D5C VA: 0x25C4D5C
	public static UnaryExpression ConvertChecked(Expression expression, Type type) { }

	// RVA: 0x25C337C Offset: 0x25C337C VA: 0x25C337C
	public static UnaryExpression ConvertChecked(Expression expression, Type type, MethodInfo method) { }

	// RVA: 0x25C302C Offset: 0x25C302C VA: 0x25C302C
	public static UnaryExpression ArrayLength(Expression array) { }

	// RVA: 0x25C3734 Offset: 0x25C3734 VA: 0x25C3734
	public static UnaryExpression Quote(Expression expression) { }

	// RVA: 0x25C3530 Offset: 0x25C3530 VA: 0x25C3530
	public static UnaryExpression Throw(Expression value, Type type) { }

	// RVA: 0x25C3B1C Offset: 0x25C3B1C VA: 0x25C3B1C
	public static UnaryExpression Increment(Expression expression, MethodInfo method) { }

	// RVA: 0x25C3C80 Offset: 0x25C3C80 VA: 0x25C3C80
	public static UnaryExpression Decrement(Expression expression, MethodInfo method) { }

	// RVA: 0x25C4DD4 Offset: 0x25C4DD4 VA: 0x25C4DD4
	public static UnaryExpression PreIncrementAssign(Expression expression) { }

	// RVA: 0x25C3DE4 Offset: 0x25C3DE4 VA: 0x25C3DE4
	public static UnaryExpression PreIncrementAssign(Expression expression, MethodInfo method) { }

	// RVA: 0x25C3ED4 Offset: 0x25C3ED4 VA: 0x25C3ED4
	public static UnaryExpression PreDecrementAssign(Expression expression, MethodInfo method) { }

	// RVA: 0x25C3E5C Offset: 0x25C3E5C VA: 0x25C3E5C
	public static UnaryExpression PostIncrementAssign(Expression expression, MethodInfo method) { }

	// RVA: 0x25C3F4C Offset: 0x25C3F4C VA: 0x25C3F4C
	public static UnaryExpression PostDecrementAssign(Expression expression, MethodInfo method) { }

	// RVA: 0x25C4E40 Offset: 0x25C4E40 VA: 0x25C4E40
	private static UnaryExpression MakeOpAssignUnary(ExpressionType kind, Expression expression, MethodInfo method) { }

	// RVA: 0x25C5070 Offset: 0x25C5070 VA: 0x25C5070
	private static void .cctor() { }
}

// Namespace: 
