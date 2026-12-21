// namespace: Newtonsoft.Json.Linq.JsonPath
// kind: class
// source: dump.cs lines 387773-387790

internal abstract class QueryExpression // TypeDefIndex: 6970
{
	// Fields
	internal QueryOperator Operator; // 0x10

	// Methods

	// RVA: 0x1ACACEC Offset: 0x1ACACEC VA: 0x1ACACEC
	public void .ctor(QueryOperator operator) { }

	[NullableContextAttribute] // RVA: 0xE1D20C Offset: 0xE1D20C VA: 0xE1D20C
	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool IsMatch(JToken root, JToken t);
}

// Namespace: Newtonsoft.Json.Linq.JsonPath
[NullableContextAttribute] // RVA: 0xE14EB8 Offset: 0xE14EB8 VA: 0xE14EB8
[NullableAttribute] // RVA: 0xE14EB8 Offset: 0xE14EB8 VA: 0xE14EB8
