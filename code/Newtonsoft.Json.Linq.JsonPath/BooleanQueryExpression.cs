// namespace: Newtonsoft.Json.Linq.JsonPath
// kind: class
// source: dump.cs lines 387820-387853

internal class BooleanQueryExpression : QueryExpression // TypeDefIndex: 6972
{
	// Fields
	public readonly object Left; // 0x18
	[NullableAttribute] // RVA: 0xE19998 Offset: 0xE19998 VA: 0xE19998
	public readonly object Right; // 0x20

	// Methods

	// RVA: 0x1ACACAC Offset: 0x1ACACAC VA: 0x1ACACAC
	public void .ctor(QueryOperator operator, object left, object right) { }

	// RVA: 0x1ACAD18 Offset: 0x1ACAD18 VA: 0x1ACAD18
	private IEnumerable<JToken> GetResult(JToken root, JToken t, object o) { }

	// RVA: 0x1ACB084 Offset: 0x1ACB084 VA: 0x1ACB084 Slot: 4
	public override bool IsMatch(JToken root, JToken t) { }

	// RVA: 0x1ACB6B8 Offset: 0x1ACB6B8 VA: 0x1ACB6B8
	private bool MatchTokens(JToken leftResult, JToken rightResult) { }

	// RVA: 0x1ACB8A0 Offset: 0x1ACB8A0 VA: 0x1ACB8A0
	private static bool RegexEquals(JValue input, JValue pattern) { }

	// RVA: 0x1ACBA0C Offset: 0x1ACBA0C VA: 0x1ACBA0C
	internal static bool EqualsWithStringCoercion(JValue value, JValue queryValue) { }

	// RVA: 0x1ACBEB0 Offset: 0x1ACBEB0 VA: 0x1ACBEB0
	internal static bool EqualsWithStrictMatch(JValue value, JValue queryValue) { }
}

// Namespace: Newtonsoft.Json.Linq.JsonPath
[NullableAttribute] // RVA: 0xE14F38 Offset: 0xE14F38 VA: 0xE14F38
[NullableContextAttribute] // RVA: 0xE14F38 Offset: 0xE14F38 VA: 0xE14F38
