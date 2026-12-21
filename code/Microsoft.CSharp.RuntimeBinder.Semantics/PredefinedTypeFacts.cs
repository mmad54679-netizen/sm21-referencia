// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374270-374306

internal static class PredefinedTypeFacts // TypeDefIndex: 6671
{
	// Fields
	private static readonly PredefinedTypeFacts.PredefinedTypeInfo[] s_types; // 0x0
	private static readonly Dictionary<string, PredefinedType> s_typesByName; // 0x8

	// Methods

	// RVA: 0x1C64F40 Offset: 0x1C64F40 VA: 0x1C64F40
	internal static string GetName(PredefinedType type) { }

	// RVA: 0x1C64FDC Offset: 0x1C64FDC VA: 0x1C64FDC
	internal static FUNDTYPE GetFundType(PredefinedType type) { }

	// RVA: 0x1C65078 Offset: 0x1C65078 VA: 0x1C65078
	internal static Type GetAssociatedSystemType(PredefinedType type) { }

	// RVA: 0x1C65114 Offset: 0x1C65114 VA: 0x1C65114
	internal static bool IsSimpleType(PredefinedType type) { }

	// RVA: 0x1C65120 Offset: 0x1C65120 VA: 0x1C65120
	internal static bool IsNumericType(PredefinedType type) { }

	// RVA: 0x1C65140 Offset: 0x1C65140 VA: 0x1C65140
	internal static string GetNiceName(PredefinedType type) { }

	// RVA: 0x1C65258 Offset: 0x1C65258 VA: 0x1C65258
	public static PredefinedType TryGetPredefTypeIndex(string name) { }

	// RVA: 0x1C652FC Offset: 0x1C652FC VA: 0x1C652FC
	private static Dictionary<string, PredefinedType> CreatePredefinedTypeFacts() { }

	// RVA: 0x1C653F8 Offset: 0x1C653F8 VA: 0x1C653F8
	private static void .cctor() { }
}

// Namespace: 
