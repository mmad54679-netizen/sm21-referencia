// namespace: System.Data
// kind: class
// source: dump.cs lines 324901-325001

internal sealed class ExpressionParser // TypeDefIndex: 5371
{
	// Fields
	private static readonly ExpressionParser.ReservedWords[] s_reservedwords; // 0x0
	private char _escape; // 0x10
	private char _decimalSeparator; // 0x12
	private char _listSeparator; // 0x14
	private char _exponentL; // 0x16
	private char _exponentU; // 0x18
	internal char[] _text; // 0x20
	internal int _pos; // 0x28
	internal int _start; // 0x2C
	internal Tokens _token; // 0x30
	internal int _op; // 0x34
	internal OperatorInfo[] _ops; // 0x38
	internal int _topOperator; // 0x40
	internal int _topNode; // 0x44
	private readonly DataTable _table; // 0x48
	internal ExpressionNode[] _nodeStack; // 0x50
	internal int _prevOperand; // 0x58
	internal ExpressionNode _expression; // 0x60

	// Methods

	// RVA: 0x1F84B84 Offset: 0x1F84B84 VA: 0x1F84B84
	internal void .ctor(DataTable table) { }

	// RVA: 0x1F84C24 Offset: 0x1F84C24 VA: 0x1F84C24
	internal void LoadExpression(string data) { }

	// RVA: 0x1F84D08 Offset: 0x1F84D08 VA: 0x1F84D08
	internal void StartScan() { }

	// RVA: 0x1F84DC8 Offset: 0x1F84DC8 VA: 0x1F84DC8
	internal ExpressionNode Parse() { }

	// RVA: 0x1F86450 Offset: 0x1F86450 VA: 0x1F86450
	private ExpressionNode ParseAggregateArgument(FunctionId aggregate) { }

	// RVA: 0x1F86354 Offset: 0x1F86354 VA: 0x1F86354
	private ExpressionNode NodePop() { }

	// RVA: 0x1F86304 Offset: 0x1F86304 VA: 0x1F86304
	private ExpressionNode NodePeek() { }

	// RVA: 0x1F86100 Offset: 0x1F86100 VA: 0x1F86100
	private void NodePush(ExpressionNode node) { }

	// RVA: 0x1F85E50 Offset: 0x1F85E50 VA: 0x1F85E50
	private void BuildExpression(int pri) { }

	// RVA: 0x1F8608C Offset: 0x1F8608C VA: 0x1F8608C
	internal void CheckToken(Tokens token) { }

	// RVA: 0x1F85AB4 Offset: 0x1F85AB4 VA: 0x1F85AB4
	internal Tokens Scan() { }

	// RVA: 0x1F86E44 Offset: 0x1F86E44 VA: 0x1F86E44
	private void ScanNumeric() { }

	// RVA: 0x1F8720C Offset: 0x1F8720C VA: 0x1F8720C
	private void ScanName() { }

	// RVA: 0x1F86D08 Offset: 0x1F86D08 VA: 0x1F86D08
	private void ScanName(char chEnd, char esc, string charsToEscape) { }

	// RVA: 0x1F86B40 Offset: 0x1F86B40 VA: 0x1F86B40
	private void ScanDate() { }

	// RVA: 0x1F86F90 Offset: 0x1F86F90 VA: 0x1F86F90
	private void ScanBinaryConstant() { }

	// RVA: 0x1F86FA8 Offset: 0x1F86FA8 VA: 0x1F86FA8
	private void ScanReserved() { }

	// RVA: 0x1F86C00 Offset: 0x1F86C00 VA: 0x1F86C00
	private void ScanString(char escape) { }

	// RVA: 0x1F86060 Offset: 0x1F86060 VA: 0x1F86060
	internal void ScanToken(Tokens token) { }

	// RVA: 0x1F86AE0 Offset: 0x1F86AE0 VA: 0x1F86AE0
	private void ScanWhite() { }

	// RVA: 0x1F872A8 Offset: 0x1F872A8 VA: 0x1F872A8
	private bool IsWhiteSpace(char ch) { }

	// RVA: 0x1F871D4 Offset: 0x1F871D4 VA: 0x1F871D4
	private bool IsAlphaNumeric(char ch) { }

	// RVA: 0x1F86F94 Offset: 0x1F86F94 VA: 0x1F86F94
	private bool IsDigit(char ch) { }

	// RVA: 0x1F8727C Offset: 0x1F8727C VA: 0x1F8727C
	private bool IsAlpha(char ch) { }

	// RVA: 0x1F872BC Offset: 0x1F872BC VA: 0x1F872BC
	private static void .cctor() { }
}

// Namespace: 
