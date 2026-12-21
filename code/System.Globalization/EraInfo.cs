// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71572-71597

internal class EraInfo // TypeDefIndex: 711
{
	// Fields
	internal int era; // 0x10
	internal long ticks; // 0x18
	internal int yearOffset; // 0x20
	internal int minEraYear; // 0x24
	internal int maxEraYear; // 0x28
	[OptionalFieldAttribute] // RVA: 0xD966EC Offset: 0xD966EC VA: 0xD966EC
	internal string eraName; // 0x30
	[OptionalFieldAttribute] // RVA: 0xD96724 Offset: 0xD96724 VA: 0xD96724
	internal string abbrevEraName; // 0x38
	[OptionalFieldAttribute] // RVA: 0xD9675C Offset: 0xD9675C VA: 0xD9675C
	internal string englishEraName; // 0x40

	// Methods

	// RVA: 0x2420DE0 Offset: 0x2420DE0 VA: 0x2420DE0
	internal void .ctor(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear) { }

	// RVA: 0x2420E80 Offset: 0x2420E80 VA: 0x2420E80
	internal void .ctor(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear, string eraName, string abbrevEraName, string englishEraName) { }
}

// Namespace: System.Globalization
[Serializable]
