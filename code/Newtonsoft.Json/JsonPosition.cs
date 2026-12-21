// namespace: Newtonsoft.Json
// kind: struct
// source: dump.cs lines 376393-376431

internal struct JsonPosition // TypeDefIndex: 6754
{
	// Fields
	private static readonly char[] SpecialCharacters; // 0x0
	internal JsonContainerType Type; // 0x0
	internal int Position; // 0x4
	[NullableAttribute] // RVA: 0xE15A4C Offset: 0xE15A4C VA: 0xE15A4C
	internal string PropertyName; // 0x8
	internal bool HasIndex; // 0x10

	// Methods

	// RVA: 0xF3C740 Offset: 0xF3C740 VA: 0xF3C740
	public void .ctor(JsonContainerType type) { }

	// RVA: 0xF3C748 Offset: 0xF3C748 VA: 0xF3C748
	internal int CalculateLength() { }

	[NullableContextAttribute] // RVA: 0xE1A5C4 Offset: 0xE1A5C4 VA: 0xE1A5C4
	// RVA: 0xF3C750 Offset: 0xF3C750 VA: 0xF3C750
	internal void WriteTo(StringBuilder sb, ref StringWriter writer, ref char[] buffer) { }

	// RVA: 0x1A55B5C Offset: 0x1A55B5C VA: 0x1A55B5C
	internal static bool TypeHasIndex(JsonContainerType type) { }

	// RVA: 0x1A55E2C Offset: 0x1A55E2C VA: 0x1A55E2C
	internal static string BuildPath(List<JsonPosition> positions, Nullable<JsonPosition> currentPosition) { }

	// RVA: 0x1A56070 Offset: 0x1A56070 VA: 0x1A56070
	internal static string FormatMessage(IJsonLineInfo lineInfo, string path, string message) { }

	// RVA: 0x1A56384 Offset: 0x1A56384 VA: 0x1A56384
	private static void .cctor() { }
}

// Namespace: Newtonsoft.Json
[NullableAttribute] // RVA: 0xE12ED0 Offset: 0xE12ED0 VA: 0xE12ED0
[AttributeUsageAttribute] // RVA: 0xE12ED0 Offset: 0xE12ED0 VA: 0xE12ED0
[NullableContextAttribute] // RVA: 0xE12ED0 Offset: 0xE12ED0 VA: 0xE12ED0
