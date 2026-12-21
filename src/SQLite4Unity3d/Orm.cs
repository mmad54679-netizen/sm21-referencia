using System.Collections.Generic;
using System.Reflection;

namespace SQLite4Unity3d;

public static class Orm
{
	public const int DefaultMaxStringLength = 140;

	public const string ImplicitPkName = "Id";

	public const string ImplicitIndexSuffix = "Id";

	public static string SqlDecl(TableMapping.Column p, bool storeDateTimeAsTicks)
	{
		throw null;
	}

	public static string SqlType(TableMapping.Column p, bool storeDateTimeAsTicks)
	{
		throw null;
	}

	public static bool IsPK(MemberInfo p)
	{
		throw null;
	}

	public static string Collation(MemberInfo p)
	{
		throw null;
	}

	public static bool IsAutoInc(MemberInfo p)
	{
		throw null;
	}

	public static IEnumerable<IndexedAttribute> GetIndices(MemberInfo p)
	{
		throw null;
	}

	public static int? MaxStringLength(PropertyInfo p)
	{
		throw null;
	}

	public static bool IsMarkedNotNull(MemberInfo p)
	{
		throw null;
	}
}
