// namespace: Newtonsoft.Json.Linq.JsonPath
// kind: class
// source: dump.cs lines 387645-387733

internal class JPath // TypeDefIndex: 6967
{
	// Fields
	private static readonly char[] FloatCharacters; // 0x0
	private readonly string _expression; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE19978 Offset: 0xE19978 VA: 0xE19978
	private readonly List<PathFilter> <Filters>k__BackingField; // 0x18
	private int _currentIndex; // 0x20

	// Properties
	public List<PathFilter> Filters { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE1D1D4 Offset: 0xE1D1D4 VA: 0xE1D1D4
	// RVA: 0x1ACD690 Offset: 0x1ACD690 VA: 0x1ACD690
	public List<PathFilter> get_Filters() { }

	// RVA: 0x1ACD698 Offset: 0x1ACD698 VA: 0x1ACD698
	public void .ctor(string expression) { }

	// RVA: 0x1ACD738 Offset: 0x1ACD738 VA: 0x1ACD738
	private void ParseMain() { }

	// RVA: 0x1ACD924 Offset: 0x1ACD924 VA: 0x1ACD924
	private bool ParsePath(List<PathFilter> filters, int currentPartStartIndex, bool query) { }

	// RVA: 0x1ACDE38 Offset: 0x1ACDE38 VA: 0x1ACDE38
	private static PathFilter CreatePathFilter(string member, bool scan) { }

	// RVA: 0x1ACDEB8 Offset: 0x1ACDEB8 VA: 0x1ACDEB8
	private PathFilter ParseIndexer(char indexerOpenChar, bool scan) { }

	// RVA: 0x1ACE4D0 Offset: 0x1ACE4D0 VA: 0x1ACE4D0
	private PathFilter ParseArrayIndexer(char indexerCloseChar) { }

	// RVA: 0x1ACD8C4 Offset: 0x1ACD8C4 VA: 0x1ACD8C4
	private void EatWhitespace() { }

	// RVA: 0x1ACE31C Offset: 0x1ACE31C VA: 0x1ACE31C
	private PathFilter ParseQuery(char indexerCloseChar, bool scan) { }

	// RVA: 0x1ACEEFC Offset: 0x1ACEEFC VA: 0x1ACEEFC
	private bool TryParseExpression(out List<PathFilter> expressionPath) { }

	// RVA: 0x1ACF08C Offset: 0x1ACF08C VA: 0x1ACF08C
	private JsonException CreateUnexpectedCharacterException() { }

	// RVA: 0x1ACF148 Offset: 0x1ACF148 VA: 0x1ACF148
	private object ParseSide() { }

	// RVA: 0x1ACEB84 Offset: 0x1ACEB84 VA: 0x1ACEB84
	private QueryExpression ParseExpression() { }

	[NullableContextAttribute] // RVA: 0xE1D1E4 Offset: 0xE1D1E4 VA: 0xE1D1E4
	// RVA: 0x1ACF24C Offset: 0x1ACF24C VA: 0x1ACF24C
	private bool TryParseValue(out object value) { }

	// RVA: 0x1ACF828 Offset: 0x1ACF828 VA: 0x1ACF828
	private string ReadQuotedString() { }

	// RVA: 0x1ACFAE0 Offset: 0x1ACFAE0 VA: 0x1ACFAE0
	private string ReadRegexString() { }

	// RVA: 0x1ACF77C Offset: 0x1ACF77C VA: 0x1ACF77C
	private bool Match(string s) { }

	// RVA: 0x1ACF590 Offset: 0x1ACF590 VA: 0x1ACF590
	private QueryOperator ParseOperator() { }

	// RVA: 0x1ACE090 Offset: 0x1ACE090 VA: 0x1ACE090
	private PathFilter ParseQuotedField(char indexerCloseChar, bool scan) { }

	// RVA: 0x1ACDFF4 Offset: 0x1ACDFF4 VA: 0x1ACDFF4
	private void EnsureLength(string message) { }

	// RVA: 0x1ACFC7C Offset: 0x1ACFC7C VA: 0x1ACFC7C
	internal IEnumerable<JToken> Evaluate(JToken root, JToken t, bool errorWhenNoMatch) { }

	// RVA: 0x1ACAEF8 Offset: 0x1ACAEF8 VA: 0x1ACAEF8
	internal static IEnumerable<JToken> Evaluate(List<PathFilter> filters, JToken root, JToken t, bool errorWhenNoMatch) { }

	// RVA: 0x1ACFD0C Offset: 0x1ACFD0C VA: 0x1ACFD0C
	private static void .cctor() { }
}

// Namespace: Newtonsoft.Json.Linq.JsonPath
[NullableContextAttribute] // RVA: 0xE14E78 Offset: 0xE14E78 VA: 0xE14E78
[NullableAttribute] // RVA: 0xE14E78 Offset: 0xE14E78 VA: 0xE14E78
