using System;

namespace SQLite4Unity3d;

public class IgnoreAttribute : Attribute
{
	public IgnoreAttribute()
	{
		throw null;
	}
}
