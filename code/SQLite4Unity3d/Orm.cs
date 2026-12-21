// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 553875-553909

public static class Orm // TypeDefIndex: 10983
{
	// Fields
	public const int DefaultMaxStringLength = 140;
	public const string ImplicitPkName = "Id";
	public const string ImplicitIndexSuffix = "Id";

	// Methods

	// RVA: 0x173EB74 Offset: 0x173EB74 VA: 0x173EB74
	public static string SqlDecl(TableMapping.Column p, bool storeDateTimeAsTicks) { }

	// RVA: 0x173EDB4 Offset: 0x173EDB4 VA: 0x173EDB4
	public static string SqlType(TableMapping.Column p, bool storeDateTimeAsTicks) { }

	// RVA: 0x173F3E0 Offset: 0x173F3E0 VA: 0x173F3E0
	public static bool IsPK(MemberInfo p) { }

	// RVA: 0x173F488 Offset: 0x173F488 VA: 0x173F488
	public static string Collation(MemberInfo p) { }

	// RVA: 0x173F598 Offset: 0x173F598 VA: 0x173F598
	public static bool IsAutoInc(MemberInfo p) { }

	// RVA: 0x173F640 Offset: 0x173F640 VA: 0x173F640
	public static IEnumerable<IndexedAttribute> GetIndices(MemberInfo p) { }

	// RVA: 0x173F6E4 Offset: 0x173F6E4 VA: 0x173F6E4
	public static Nullable<int> MaxStringLength(PropertyInfo p) { }

	// RVA: 0x173F80C Offset: 0x173F80C VA: 0x173F80C
	public static bool IsMarkedNotNull(MemberInfo p) { }
}

// Namespace: SQLite4Unity3d
