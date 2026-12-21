// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244841-244873

internal static class ExpressionExtension // TypeDefIndex: 3203
{
	// Methods

	// RVA: 0x25C50E8 Offset: 0x25C50E8 VA: 0x25C50E8
	public static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression[] arguments) { }

	// RVA: 0x25C50EC Offset: 0x25C50EC VA: 0x25C50EC
	public static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, IEnumerable<Expression> arguments) { }

	// RVA: 0x25C5798 Offset: 0x25C5798 VA: 0x25C5798
	public static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0) { }

	// RVA: 0x25C5968 Offset: 0x25C5968 VA: 0x25C5968
	public static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1) { }

	// RVA: 0x25C5B88 Offset: 0x25C5B88 VA: 0x25C5B88
	public static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x25C5E00 Offset: 0x25C5E00 VA: 0x25C5E00
	public static DynamicExpression MakeDynamic(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x25C60C8 Offset: 0x25C60C8 VA: 0x25C60C8
	private static MethodInfo GetValidMethodForDynamic(Type delegateType) { }

	// RVA: 0x25C61F4 Offset: 0x25C61F4 VA: 0x25C61F4
	private static void ValidateDynamicArgument(Expression arg, string paramName) { }

	// RVA: 0x25C61FC Offset: 0x25C61FC VA: 0x25C61FC
	private static void ValidateDynamicArgument(Expression arg, string paramName, int index) { }
}

// Namespace: System.Linq.Expressions
