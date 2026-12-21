// namespace: Newtonsoft.Json.Linq.JsonPath
// kind: class
// source: dump.cs lines 387734-387752

internal abstract class PathFilter // TypeDefIndex: 6968
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch);

	// RVA: 0x1AC96AC Offset: 0x1AC96AC VA: 0x1AC96AC
	protected static JToken GetTokenIndex(JToken t, bool errorWhenNoMatch, int index) { }

	[NullableContextAttribute] // RVA: 0xE1D1F8 Offset: 0xE1D1F8 VA: 0xE1D1F8
	// RVA: 0x1ACFD88 Offset: 0x1ACFD88 VA: 0x1ACFD88
	protected static JToken GetNextScanValue(JToken originalParent, JToken container, JToken value) { }

	// RVA: 0x1AC8F34 Offset: 0x1AC8F34 VA: 0x1AC8F34
	protected void .ctor() { }
}

// Namespace: Newtonsoft.Json.Linq.JsonPath
