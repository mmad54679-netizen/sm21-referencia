using System.Collections.Generic;

namespace SQLite4Unity3d;

public class NotNullConstraintViolationException : SQLiteException
{
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public object obj;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}

		internal bool _003C_002Ector_003Eb__0(TableMapping.Column c)
		{
			throw null;
		}
	}

	private IEnumerable<TableMapping.Column> _003CColumns_003Ek__BackingField;

	public IEnumerable<TableMapping.Column> Columns
	{
		get
		{
			throw null;
		}
		protected set
		{
			throw null;
		}
	}

	protected NotNullConstraintViolationException(SQLite3.Result r, string message)
	{
		throw null;
	}

	protected NotNullConstraintViolationException(SQLite3.Result r, string message, TableMapping mapping, object obj)
	{
		throw null;
	}

	public new static NotNullConstraintViolationException New(SQLite3.Result r, string message)
	{
		throw null;
	}

	public static NotNullConstraintViolationException New(SQLite3.Result r, string message, TableMapping mapping, object obj)
	{
		throw null;
	}

	public static NotNullConstraintViolationException New(SQLiteException exception, TableMapping mapping, object obj)
	{
		throw null;
	}
}
