using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;

namespace SQLite4Unity3d;

public class SQLiteConnection : IDisposable
{
	public delegate void TraceHandler(string message);

	public delegate void TimeExecutionHandler(TimeSpan executionTime, TimeSpan totalExecutionTime);

	private struct IndexedColumn
	{
		public int Order;

		public string ColumnName;
	}

	private struct IndexInfo
	{
		public string IndexName;

		public string TableName;

		public bool Unique;

		public List<IndexedColumn> Columns;
	}

	public class ColumnInfo
	{
		private string _003CName_003Ek__BackingField;

		private int _003Cnotnull_003Ek__BackingField;

		public string Name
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

		public int notnull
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

		public override string ToString()
		{
			throw null;
		}

		public ColumnInfo()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<IndexedColumn> _003C_003E9__60_1;

		public static Func<TableMapping.Column, string> _003C_003E9__105_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CCreateTable_003Eb__60_1(IndexedColumn lhs, IndexedColumn rhs)
		{
			throw null;
		}

		internal string _003CUpdate_003Eb__105_2(TableMapping.Column c)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass95_0
	{
		public IEnumerable objects;

		public int c;

		public SQLiteConnection _003C_003E4__this;

		public _003C_003Ec__DisplayClass95_0()
		{
			throw null;
		}

		internal void _003CInsertAll_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass96_0
	{
		public IEnumerable objects;

		public int c;

		public SQLiteConnection _003C_003E4__this;

		public string extra;

		public _003C_003Ec__DisplayClass96_0()
		{
			throw null;
		}

		internal void _003CInsertAll_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass97_0
	{
		public IEnumerable objects;

		public int c;

		public SQLiteConnection _003C_003E4__this;

		public Type objType;

		public _003C_003Ec__DisplayClass97_0()
		{
			throw null;
		}

		internal void _003CInsertAll_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass105_0
	{
		public TableMapping.Column pk;

		public object obj;

		public _003C_003Ec__DisplayClass105_0()
		{
			throw null;
		}

		internal bool _003CUpdate_003Eb__0(TableMapping.Column p)
		{
			throw null;
		}

		internal object _003CUpdate_003Eb__1(TableMapping.Column c)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass106_0
	{
		public IEnumerable objects;

		public int c;

		public SQLiteConnection _003C_003E4__this;

		public _003C_003Ec__DisplayClass106_0()
		{
			throw null;
		}

		internal void _003CUpdateAll_003Eb__0()
		{
			throw null;
		}
	}

	private bool _open;

	private TimeSpan _busyTimeout;

	private Dictionary<string, TableMapping> _mappings;

	private Dictionary<string, TableMapping> _tables;

	private Stopwatch _sw;

	private TimeSpan _elapsed;

	private int _transactionDepth;

	private Random _rand;

	private IntPtr _003CHandle_003Ek__BackingField;

	internal static readonly IntPtr NullHandle;

	private string _003CDatabasePath_003Ek__BackingField;

	private static Dictionary<string, object> syncObjects;

	private bool _003CTrace_003Ek__BackingField;

	private bool _003CTimeExecution_003Ek__BackingField;

	private bool _003CStoreDateTimeAsTicks_003Ek__BackingField;

	private static bool _preserveDuringLinkMagic;

	public IntPtr Handle
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public string DatabasePath
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public bool Trace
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

	public bool TimeExecution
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

	public bool StoreDateTimeAsTicks
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public object SyncObject
	{
		get
		{
			throw null;
		}
	}

	public TimeSpan BusyTimeout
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

	public IEnumerable<TableMapping> TableMappings
	{
		get
		{
			throw null;
		}
	}

	public bool IsInTransaction
	{
		get
		{
			throw null;
		}
	}

	public event TraceHandler TraceEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public event TimeExecutionHandler TimeExecutionEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	internal void InvokeTrace(string message)
	{
		throw null;
	}

	internal void InvokeTimeExecution(TimeSpan executionTime, TimeSpan totalExecutionTime)
	{
		throw null;
	}

	public SQLiteConnection(string databasePath, bool storeDateTimeAsTicks = false)
	{
		throw null;
	}

	public SQLiteConnection(string databasePath, SQLiteOpenFlags openFlags, bool storeDateTimeAsTicks = false)
	{
		throw null;
	}

	static SQLiteConnection()
	{
		throw null;
	}

	private void mayCreateSyncObject(string databasePath)
	{
		throw null;
	}

	public void EnableLoadExtension(int onoff)
	{
		throw null;
	}

	private static byte[] GetNullTerminatedUtf8(string s)
	{
		throw null;
	}

	public TableMapping GetMapping(Type type, CreateFlags createFlags = CreateFlags.None)
	{
		throw null;
	}

	public TableMapping GetMapping<T>()
	{
		throw null;
	}

	public int DropTable<T>()
	{
		throw null;
	}

	public int CreateTable<T>(CreateFlags createFlags = CreateFlags.None)
	{
		throw null;
	}

	public int CreateTable(Type ty, CreateFlags createFlags = CreateFlags.None)
	{
		throw null;
	}

	public int CreateIndex(string indexName, string tableName, string[] columnNames, bool unique = false)
	{
		throw null;
	}

	public int CreateIndex(string indexName, string tableName, string columnName, bool unique = false)
	{
		throw null;
	}

	public int CreateIndex(string tableName, string columnName, bool unique = false)
	{
		throw null;
	}

	public int CreateIndex(string tableName, string[] columnNames, bool unique = false)
	{
		throw null;
	}

	public void CreateIndex<T>(Expression<Func<T, object>> property, bool unique = false)
	{
		throw null;
	}

	public List<ColumnInfo> GetTableInfo(string tableName)
	{
		throw null;
	}

	private void MigrateTable(TableMapping map)
	{
		throw null;
	}

	protected virtual SQLiteCommand NewCommand()
	{
		throw null;
	}

	public SQLiteCommand CreateCommand(string cmdText, object[] ps)
	{
		throw null;
	}

	public int Execute(string query, object[] args)
	{
		throw null;
	}

	public T ExecuteScalar<T>(string query, object[] args)
	{
		throw null;
	}

	public List<T> Query<T>(string query, object[] args) where T : new()
	{
		throw null;
	}

	public IEnumerable<T> DeferredQuery<T>(string query, object[] args) where T : new()
	{
		throw null;
	}

	public List<object> Query(TableMapping map, string query, object[] args)
	{
		throw null;
	}

	public IEnumerable<object> DeferredQuery(TableMapping map, string query, object[] args)
	{
		throw null;
	}

	public TableQuery<T> Table<T>() where T : new()
	{
		throw null;
	}

	public T Get<T>(object pk) where T : new()
	{
		throw null;
	}

	public T Get<T>(Expression<Func<T, bool>> predicate) where T : new()
	{
		throw null;
	}

	public T Find<T>(object pk) where T : new()
	{
		throw null;
	}

	public object Find(object pk, TableMapping map)
	{
		throw null;
	}

	public T Find<T>(Expression<Func<T, bool>> predicate) where T : new()
	{
		throw null;
	}

	public void BeginTransaction()
	{
		throw null;
	}

	public string SaveTransactionPoint()
	{
		throw null;
	}

	public void Rollback()
	{
		throw null;
	}

	public void RollbackTo(string savepoint)
	{
		throw null;
	}

	private void RollbackTo(string savepoint, bool noThrow)
	{
		throw null;
	}

	public void Release(string savepoint)
	{
		throw null;
	}

	private void DoSavePointExecute(string savepoint, string cmd)
	{
		throw null;
	}

	public void Commit()
	{
		throw null;
	}

	public void RunInTransaction(Action action)
	{
		throw null;
	}

	public void RunInDatabaseLock(Action action)
	{
		throw null;
	}

	public int InsertAll(IEnumerable objects)
	{
		throw null;
	}

	public int InsertAll(IEnumerable objects, string extra)
	{
		throw null;
	}

	public int InsertAll(IEnumerable objects, Type objType)
	{
		throw null;
	}

	public int Insert(object obj)
	{
		throw null;
	}

	public int InsertOrReplace(object obj)
	{
		throw null;
	}

	public int Insert(object obj, Type objType)
	{
		throw null;
	}

	public int InsertOrReplace(object obj, Type objType)
	{
		throw null;
	}

	public int Insert(object obj, string extra)
	{
		throw null;
	}

	public int Insert(object obj, string extra, Type objType)
	{
		throw null;
	}

	public int Update(object obj)
	{
		throw null;
	}

	public int Update(object obj, Type objType)
	{
		throw null;
	}

	public int UpdateAll(IEnumerable objects)
	{
		throw null;
	}

	public int Delete(object objectToDelete)
	{
		throw null;
	}

	public int Delete<T>(object primaryKey)
	{
		throw null;
	}

	public int DeleteAll<T>()
	{
		throw null;
	}

	~SQLiteConnection()
	{
		throw null;
	}

	public void Dispose()
	{
		throw null;
	}

	protected virtual void Dispose(bool disposing)
	{
		throw null;
	}

	public void Close()
	{
		throw null;
	}

	private string _003CCreateTable_003Eb__60_0(TableMapping.Column p)
	{
		throw null;
	}
}
