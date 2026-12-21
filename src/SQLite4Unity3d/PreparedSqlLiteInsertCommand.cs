using System;

namespace SQLite4Unity3d;

public class PreparedSqlLiteInsertCommand : IDisposable
{
	private bool _003CInitialized_003Ek__BackingField;

	private SQLiteConnection _003CConnection_003Ek__BackingField;

	private string _003CCommandText_003Ek__BackingField;

	private IntPtr _003CStatement_003Ek__BackingField;

	internal static readonly IntPtr NullStatement;

	public bool Initialized
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	protected SQLiteConnection Connection
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string CommandText
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	protected IntPtr Statement
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	internal PreparedSqlLiteInsertCommand(SQLiteConnection conn)
	{
		throw null;
	}

	public int ExecuteNonQuery(object[] source)
	{
		throw null;
	}

	protected virtual IntPtr Prepare()
	{
		throw null;
	}

	public void Dispose()
	{
		throw null;
	}

	private void Dispose(bool disposing)
	{
		throw null;
	}

	~PreparedSqlLiteInsertCommand()
	{
		throw null;
	}

	static PreparedSqlLiteInsertCommand()
	{
		throw null;
	}
}
