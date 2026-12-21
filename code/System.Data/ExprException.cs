// namespace: System.Data
// kind: class
// source: dump.cs lines 325104-325268

internal sealed class ExprException // TypeDefIndex: 5378
{
	// Methods

	// RVA: 0x1F832D0 Offset: 0x1F832D0 VA: 0x1F832D0
	private static OverflowException _Overflow(string error) { }

	// RVA: 0x1F83334 Offset: 0x1F83334 VA: 0x1F83334
	private static InvalidExpressionException _Expr(string error) { }

	// RVA: 0x1F83398 Offset: 0x1F83398 VA: 0x1F83398
	private static SyntaxErrorException _Syntax(string error) { }

	// RVA: 0x1F833FC Offset: 0x1F833FC VA: 0x1F833FC
	private static EvaluateException _Eval(string error) { }

	// RVA: 0x1F83460 Offset: 0x1F83460 VA: 0x1F83460
	private static EvaluateException _Eval(string error, Exception innerException) { }

	// RVA: 0x1F834C4 Offset: 0x1F834C4 VA: 0x1F834C4
	public static Exception InvokeArgument() { }

	// RVA: 0x1F8350C Offset: 0x1F8350C VA: 0x1F8350C
	public static Exception NYI(string moreinfo) { }

	// RVA: 0x1F83564 Offset: 0x1F83564 VA: 0x1F83564
	public static Exception MissingOperand(OperatorInfo before) { }

	// RVA: 0x1F835F8 Offset: 0x1F835F8 VA: 0x1F835F8
	public static Exception MissingOperator(string token) { }

	// RVA: 0x1F83650 Offset: 0x1F83650 VA: 0x1F83650
	public static Exception TypeMismatch(string expr) { }

	// RVA: 0x1F836A8 Offset: 0x1F836A8 VA: 0x1F836A8
	public static Exception FunctionArgumentOutOfRange(string arg, string func) { }

	// RVA: 0x1F83714 Offset: 0x1F83714 VA: 0x1F83714
	public static Exception ExpressionTooComplex() { }

	// RVA: 0x1F8375C Offset: 0x1F8375C VA: 0x1F8375C
	public static Exception UnboundName(string name) { }

	// RVA: 0x1F837B4 Offset: 0x1F837B4 VA: 0x1F837B4
	public static Exception InvalidString(string str) { }

	// RVA: 0x1F8380C Offset: 0x1F8380C VA: 0x1F8380C
	public static Exception UndefinedFunction(string name) { }

	// RVA: 0x1F83864 Offset: 0x1F83864 VA: 0x1F83864
	public static Exception SyntaxError() { }

	// RVA: 0x1F838AC Offset: 0x1F838AC VA: 0x1F838AC
	public static Exception FunctionArgumentCount(string name) { }

	// RVA: 0x1F83904 Offset: 0x1F83904 VA: 0x1F83904
	public static Exception MissingRightParen() { }

	// RVA: 0x1F8394C Offset: 0x1F8394C VA: 0x1F8394C
	public static Exception UnknownToken(string token, int position) { }

	// RVA: 0x1F839F4 Offset: 0x1F839F4 VA: 0x1F839F4
	public static Exception UnknownToken(Tokens tokExpected, Tokens tokCurr, int position) { }

	// RVA: 0x1F83B20 Offset: 0x1F83B20 VA: 0x1F83B20
	public static Exception DatatypeConvertion(Type type1, Type type2) { }

	// RVA: 0x1F83BBC Offset: 0x1F83BBC VA: 0x1F83BBC
	public static Exception DatavalueConvertion(object value, Type type, Exception innerException) { }

	// RVA: 0x1F83C58 Offset: 0x1F83C58 VA: 0x1F83C58
	public static Exception InvalidName(string name) { }

	// RVA: 0x1F83CB0 Offset: 0x1F83CB0 VA: 0x1F83CB0
	public static Exception InvalidDate(string date) { }

	// RVA: 0x1F83D08 Offset: 0x1F83D08 VA: 0x1F83D08
	public static Exception NonConstantArgument() { }

	// RVA: 0x1F83D50 Offset: 0x1F83D50 VA: 0x1F83D50
	public static Exception InvalidPattern(string pat) { }

	// RVA: 0x1F83DA8 Offset: 0x1F83DA8 VA: 0x1F83DA8
	public static Exception InWithoutParentheses() { }

	// RVA: 0x1F83DF0 Offset: 0x1F83DF0 VA: 0x1F83DF0
	public static Exception InWithoutList() { }

	// RVA: 0x1F83E38 Offset: 0x1F83E38 VA: 0x1F83E38
	public static Exception InvalidIsSyntax() { }

	// RVA: 0x1F83E80 Offset: 0x1F83E80 VA: 0x1F83E80
	public static Exception Overflow(Type type) { }

	// RVA: 0x1F83EF4 Offset: 0x1F83EF4 VA: 0x1F83EF4
	public static Exception ArgumentType(string function, int arg, Type type) { }

	// RVA: 0x1F83FC0 Offset: 0x1F83FC0 VA: 0x1F83FC0
	public static Exception ArgumentTypeInteger(string function, int arg) { }

	// RVA: 0x1F84068 Offset: 0x1F84068 VA: 0x1F84068
	public static Exception TypeMismatchInBinop(int op, Type type1, Type type2) { }

	// RVA: 0x1F8413C Offset: 0x1F8413C VA: 0x1F8413C
	public static Exception AmbiguousBinop(int op, Type type1, Type type2) { }

	// RVA: 0x1F84210 Offset: 0x1F84210 VA: 0x1F84210
	public static Exception UnsupportedOperator(int op) { }

	// RVA: 0x1F84298 Offset: 0x1F84298 VA: 0x1F84298
	public static Exception InvalidNameBracketing(string name) { }

	// RVA: 0x1F842F0 Offset: 0x1F842F0 VA: 0x1F842F0
	public static Exception MissingOperandBefore(string op) { }

	// RVA: 0x1F84348 Offset: 0x1F84348 VA: 0x1F84348
	public static Exception TooManyRightParentheses() { }

	// RVA: 0x1F84390 Offset: 0x1F84390 VA: 0x1F84390
	public static Exception UnresolvedRelation(string name, string expr) { }

	// RVA: 0x1F843F8 Offset: 0x1F843F8 VA: 0x1F843F8
	internal static EvaluateException BindFailure(string relationName) { }

	// RVA: 0x1F84450 Offset: 0x1F84450 VA: 0x1F84450
	public static Exception AggregateArgument() { }

	// RVA: 0x1F84498 Offset: 0x1F84498 VA: 0x1F84498
	public static Exception AggregateUnbound(string expr) { }

	// RVA: 0x1F844F0 Offset: 0x1F844F0 VA: 0x1F844F0
	public static Exception EvalNoContext() { }

	// RVA: 0x1F84538 Offset: 0x1F84538 VA: 0x1F84538
	public static Exception ExpressionUnbound(string expr) { }

	// RVA: 0x1F84590 Offset: 0x1F84590 VA: 0x1F84590
	public static Exception ComputeNotAggregate(string expr) { }

	// RVA: 0x1F845E8 Offset: 0x1F845E8 VA: 0x1F845E8
	public static Exception FilterConvertion(string expr) { }

	// RVA: 0x1F84640 Offset: 0x1F84640 VA: 0x1F84640
	public static Exception LookupArgument() { }

	// RVA: 0x1F84688 Offset: 0x1F84688 VA: 0x1F84688
	public static Exception InvalidType(string typeName) { }

	// RVA: 0x1F846E0 Offset: 0x1F846E0 VA: 0x1F846E0
	public static Exception InvalidHoursArgument() { }

	// RVA: 0x1F84728 Offset: 0x1F84728 VA: 0x1F84728
	public static Exception InvalidMinutesArgument() { }

	// RVA: 0x1F84770 Offset: 0x1F84770 VA: 0x1F84770
	public static Exception InvalidTimeZoneRange() { }

	// RVA: 0x1F847B8 Offset: 0x1F847B8 VA: 0x1F847B8
	public static Exception MismatchKindandTimeSpan() { }

	// RVA: 0x1F84800 Offset: 0x1F84800 VA: 0x1F84800
	public static Exception UnsupportedDataType(Type type) { }
}

// Namespace: System.Data
