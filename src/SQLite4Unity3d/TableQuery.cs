using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SQLite4Unity3d;

public class TableQuery<T> : BaseTableQuery, IEnumerable<T>, IEnumerable
{
	private class CompileResult
	{
		private string _003CCommandText_003Ek__BackingField;

		private object _003CValue_003Ek__BackingField;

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

		public object Value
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

		public CompileResult()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<Ordering, string> _003C_003E9__35_0;

		public static Func<CompileResult, string> _003C_003E9__37_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CGenerateCommand_003Eb__35_0(Ordering o)
		{
			throw null;
		}

		internal string _003CCompileExpr_003Eb__37_0(CompileResult a)
		{
			throw null;
		}
	}

	private SQLiteConnection _003CConnection_003Ek__BackingField;

	private TableMapping _003CTable_003Ek__BackingField;

	private Expression _where;

	private List<Ordering> _orderBys;

	private int? _limit;

	private int? _offset;

	private BaseTableQuery _joinInner;

	private Expression _joinInnerKeySelector;

	private BaseTableQuery _joinOuter;

	private Expression _joinOuterKeySelector;

	private Expression _joinSelector;

	private Expression _selector;

	private bool _deferred;

	public SQLiteConnection Connection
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

	public TableMapping Table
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

	private TableQuery(SQLiteConnection conn, TableMapping table)
	{
		throw null;
	}

	public TableQuery(SQLiteConnection conn)
	{
		throw null;
	}

	public TableQuery<U> Clone<U>()
	{
		throw null;
	}

	public TableQuery<T> Where(Expression<Func<T, bool>> predExpr)
	{
		throw null;
	}

	public TableQuery<T> Take(int n)
	{
		throw null;
	}

	public TableQuery<T> Skip(int n)
	{
		throw null;
	}

	public T ElementAt(int index)
	{
		throw null;
	}

	public TableQuery<T> Deferred()
	{
		throw null;
	}

	public TableQuery<T> OrderBy<U>(Expression<Func<T, U>> orderExpr)
	{
		throw null;
	}

	public TableQuery<T> OrderByDescending<U>(Expression<Func<T, U>> orderExpr)
	{
		throw null;
	}

	public TableQuery<T> ThenBy<U>(Expression<Func<T, U>> orderExpr)
	{
		throw null;
	}

	public TableQuery<T> ThenByDescending<U>(Expression<Func<T, U>> orderExpr)
	{
		throw null;
	}

	private TableQuery<T> AddOrderBy<U>(Expression<Func<T, U>> orderExpr, bool asc)
	{
		throw null;
	}

	private void AddWhere(Expression pred)
	{
		throw null;
	}

	public TableQuery<TResult> Join<TInner, TKey, TResult>(TableQuery<TInner> inner, Expression<Func<T, TKey>> outerKeySelector, Expression<Func<TInner, TKey>> innerKeySelector, Expression<Func<T, TInner, TResult>> resultSelector)
	{
		throw null;
	}

	public TableQuery<TResult> Select<TResult>(Expression<Func<T, TResult>> selector)
	{
		throw null;
	}

	private SQLiteCommand GenerateCommand(string selectionList)
	{
		throw null;
	}

	private CompileResult CompileExpr(Expression expr, List<object> queryArgs)
	{
		throw null;
	}

	private static object ConvertTo(object obj, Type t)
	{
		throw null;
	}

	private string CompileNullBinaryExpression(BinaryExpression expression, CompileResult parameter)
	{
		throw null;
	}

	private string GetSqlName(Expression expr)
	{
		throw null;
	}

	public int Count()
	{
		throw null;
	}

	public int Count(Expression<Func<T, bool>> predExpr)
	{
		throw null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		throw null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		throw null;
	}

	public T First()
	{
		throw null;
	}

	public T FirstOrDefault()
	{
		throw null;
	}
}
