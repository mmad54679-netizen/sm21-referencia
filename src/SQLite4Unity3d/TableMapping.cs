using System;
using System.Collections.Generic;
using System.Reflection;

namespace SQLite4Unity3d;

public class TableMapping
{
	public class Column
	{
		private PropertyInfo _prop;

		private string _003CName_003Ek__BackingField;

		private Type _003CColumnType_003Ek__BackingField;

		private string _003CCollation_003Ek__BackingField;

		private bool _003CIsAutoInc_003Ek__BackingField;

		private bool _003CIsAutoGuid_003Ek__BackingField;

		private bool _003CIsPK_003Ek__BackingField;

		private IEnumerable<IndexedAttribute> _003CIndices_003Ek__BackingField;

		private bool _003CIsNullable_003Ek__BackingField;

		private int? _003CMaxStringLength_003Ek__BackingField;

		public string Name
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

		public string PropertyName
		{
			get
			{
				throw null;
			}
		}

		public Type ColumnType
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

		public string Collation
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

		public bool IsAutoInc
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

		public bool IsAutoGuid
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

		public bool IsPK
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

		public IEnumerable<IndexedAttribute> Indices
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

		public bool IsNullable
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

		public int? MaxStringLength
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

		public Column(PropertyInfo prop, CreateFlags createFlags = CreateFlags.None)
		{
			throw null;
		}

		public void SetValue(object obj, object val)
		{
			throw null;
		}

		public object GetValue(object obj)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<Column, bool> _003C_003E9__30_0;

		public static Func<Column, string> _003C_003E9__38_0;

		public static Func<Column, string> _003C_003E9__38_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003Cget_InsertColumns_003Eb__30_0(Column c)
		{
			throw null;
		}

		internal string _003CCreateInsertCommand_003Eb__38_0(Column c)
		{
			throw null;
		}

		internal string _003CCreateInsertCommand_003Eb__38_1(Column c)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public string propertyName;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}

		internal bool _003CFindColumnWithPropertyName_003Eb__0(Column c)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public string columnName;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal bool _003CFindColumn_003Eb__0(Column c)
		{
			throw null;
		}
	}

	private Type _003CMappedType_003Ek__BackingField;

	private string _003CTableName_003Ek__BackingField;

	private Column[] _003CColumns_003Ek__BackingField;

	private Column _003CPK_003Ek__BackingField;

	private string _003CGetByPrimaryKeySql_003Ek__BackingField;

	private Column _autoPk;

	private Column[] _insertColumns;

	private Column[] _insertOrReplaceColumns;

	private bool _003CHasAutoIncPK_003Ek__BackingField;

	private PreparedSqlLiteInsertCommand _insertCommand;

	private string _insertCommandExtra;

	public Type MappedType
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

	public string TableName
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

	public Column[] Columns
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

	public Column PK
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

	public string GetByPrimaryKeySql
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

	public bool HasAutoIncPK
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

	public Column[] InsertColumns
	{
		get
		{
			throw null;
		}
	}

	public Column[] InsertOrReplaceColumns
	{
		get
		{
			throw null;
		}
	}

	public TableMapping(Type type, CreateFlags createFlags = CreateFlags.None)
	{
		throw null;
	}

	public void SetAutoIncPK(object obj, long id)
	{
		throw null;
	}

	public Column FindColumnWithPropertyName(string propertyName)
	{
		throw null;
	}

	public Column FindColumn(string columnName)
	{
		throw null;
	}

	public PreparedSqlLiteInsertCommand GetInsertCommand(SQLiteConnection conn, string extra)
	{
		throw null;
	}

	private PreparedSqlLiteInsertCommand CreateInsertCommand(SQLiteConnection conn, string extra)
	{
		throw null;
	}

	protected internal void Dispose()
	{
		throw null;
	}
}
