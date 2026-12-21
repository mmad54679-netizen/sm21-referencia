using System;

namespace SQLite4Unity3d;

public class NotNullAttribute : Attribute
{
	public NotNullAttribute()
	{
		throw null;
	}
}
