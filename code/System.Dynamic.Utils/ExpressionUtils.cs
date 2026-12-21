// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 259202-259269

internal static class ExpressionUtils // TypeDefIndex: 3728
{
	// Methods

	// RVA: -1 Offset: -1
	public static ReadOnlyCollection<T> ReturnReadOnly<T>(ref IReadOnlyList<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93FD4 Offset: 0x1C93FD4 VA: 0x1C93FD4
	|-ExpressionUtils.ReturnReadOnly<Expression>
	|-ExpressionUtils.ReturnReadOnly<ParameterExpression>
	|-ExpressionUtils.ReturnReadOnly<object>
	*/

	// RVA: 0x22B93E8 Offset: 0x22B93E8 VA: 0x22B93E8
	public static ReadOnlyCollection<Expression> ReturnReadOnly(IArgumentProvider provider, ref object collection) { }

	// RVA: -1 Offset: -1
	public static T ReturnObject<T>(object collectionOrT) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1722370 Offset: 0x1722370 VA: 0x1722370
	|-ExpressionUtils.ReturnObject<Expression>
	|-ExpressionUtils.ReturnObject<ParameterExpression>
	|-ExpressionUtils.ReturnObject<object>
	*/

	// RVA: 0x22B957C Offset: 0x22B957C VA: 0x22B957C
	public static void ValidateArgumentTypes(MethodBase method, ExpressionType nodeKind, ref ReadOnlyCollection<Expression> arguments, string methodParamName) { }

	// RVA: 0x22B9898 Offset: 0x22B9898 VA: 0x22B9898
	public static void ValidateArgumentCount(MethodBase method, ExpressionType nodeKind, int count, ParameterInfo[] pis) { }

	// RVA: 0x22B996C Offset: 0x22B996C VA: 0x22B996C
	public static Expression ValidateOneArgument(MethodBase method, ExpressionType nodeKind, Expression arguments, ParameterInfo pi, string methodParamName, string argumentParamName, int index = -1) { }

	// RVA: 0x22BA0D0 Offset: 0x22BA0D0 VA: 0x22BA0D0
	public static void RequiresCanRead(Expression expression, string paramName) { }

	// RVA: 0x22B9CC4 Offset: 0x22B9CC4 VA: 0x22B9CC4
	public static void RequiresCanRead(Expression expression, string paramName, int idx) { }

	// RVA: 0x22B9F24 Offset: 0x22B9F24 VA: 0x22B9F24
	public static bool TryQuote(Type parameterType, ref Expression argument) { }

	// RVA: 0x22B980C Offset: 0x22B980C VA: 0x22B980C
	internal static ParameterInfo[] GetParametersForValidation(MethodBase method, ExpressionType nodeKind) { }

	// RVA: -1 Offset: -1
	internal static bool SameElements<T>(ref IEnumerable<T> replacement, IReadOnlyList<T> current) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A5508 Offset: 0x16A5508 VA: 0x16A5508
	|-ExpressionUtils.SameElements<CatchBlock>
	|-ExpressionUtils.SameElements<Expression>
	|-ExpressionUtils.SameElements<object>
	*/

	// RVA: -1 Offset: -1
	private static bool SameElementsInCollection<T>(ICollection<T> replacement, IReadOnlyList<T> current) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A5640 Offset: 0x16A5640 VA: 0x16A5640
	|-ExpressionUtils.SameElementsInCollection<object>
	*/
}

// Namespace: System.Dynamic.Utils
