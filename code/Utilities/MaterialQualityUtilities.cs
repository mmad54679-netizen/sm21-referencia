// namespace: Utilities
// kind: class
// source: dump.cs lines 309019-309055

public static class MaterialQualityUtilities // TypeDefIndex: 5014
{
	// Fields
	public static string[] KeywordNames; // 0x0
	public static string[] EnumNames; // 0x8
	public static ShaderKeyword[] Keywords; // 0x10

	// Methods

	[ExtensionAttribute] // RVA: 0xDF583C Offset: 0xDF583C VA: 0xDF583C
	// RVA: 0x2B4E2F4 Offset: 0x2B4E2F4 VA: 0x2B4E2F4
	public static MaterialQuality GetHighestQuality(MaterialQuality levels) { }

	[ExtensionAttribute] // RVA: 0xDF584C Offset: 0xDF584C VA: 0xDF584C
	// RVA: 0x2B4E390 Offset: 0x2B4E390 VA: 0x2B4E390
	public static MaterialQuality GetClosestQuality(MaterialQuality availableLevels, MaterialQuality requestedLevel) { }

	[ExtensionAttribute] // RVA: 0xDF585C Offset: 0xDF585C VA: 0xDF585C
	// RVA: 0x2B4E5A0 Offset: 0x2B4E5A0 VA: 0x2B4E5A0
	public static void SetGlobalShaderKeywords(MaterialQuality level) { }

	[ExtensionAttribute] // RVA: 0xDF586C Offset: 0xDF586C VA: 0xDF586C
	// RVA: 0x2B4E6D0 Offset: 0x2B4E6D0 VA: 0x2B4E6D0
	public static void SetGlobalShaderKeywords(MaterialQuality level, CommandBuffer cmd) { }

	[ExtensionAttribute] // RVA: 0xDF587C Offset: 0xDF587C VA: 0xDF587C
	// RVA: 0x2B4E4E8 Offset: 0x2B4E4E8 VA: 0x2B4E4E8
	public static int ToFirstIndex(MaterialQuality level) { }

	// RVA: 0x2B4E594 Offset: 0x2B4E594 VA: 0x2B4E594
	public static MaterialQuality FromIndex(int index) { }

	// RVA: 0x2B4E81C Offset: 0x2B4E81C VA: 0x2B4E81C
	private static void .cctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering
