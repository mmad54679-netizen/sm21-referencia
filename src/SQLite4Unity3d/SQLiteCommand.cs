using System;
using System.Collections;
using System.Collections.Generic;

namespace SQLite4Unity3d;

public class SQLiteCommand
{
	private class Binding
	{
		private string _003CName_003Ek__BackingField;

		private object _003CValue_003Ek__BackingField;

		private int _003CIndex_003Ek__BackingField;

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

		public int Index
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

		public Binding()
		{
			throw null;
		}
	}

	private sealed class _003CExecuteDeferredQuery_003Ed__12<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public SQLiteCommand _003C_003E4__this;

		private TableMapping map;

		public TableMapping _003C_003E3__map;

		private object _003C_003E7__wrap1;

		private bool _003C_003E7__wrap2;

		private IntPtr _003Cstmt_003E5__4;

		private TableMapping.Column[] _003Ccols_003E5__5;

		T IEnumerator<T>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CExecuteDeferredQuery_003Ed__12(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			throw null;
		}

		private void _003C_003Em__Finally2()
		{
			throw null;
		}

		void IEnumerator.Reset()
		{
			throw null;
		}

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private SQLiteConnection _conn;

	private List<Binding> _bindings;

	private string _003CCommandText_003Ek__BackingField;

	internal static IntPtr NegativePointer;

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

	internal SQLiteCommand(SQLiteConnection conn)
	{
		throw null;
	}

	public int ExecuteNonQuery()
	{
		throw null;
	}

	public IEnumerable<T> ExecuteDeferredQuery<T>()
	{
		throw null;
	}

	public List<T> ExecuteQuery<T>()
	{
		throw null;
	}

	public List<T> ExecuteQuery<T>(TableMapping map)
	{
		throw null;
	}

	protected virtual void OnInstanceCreated(object obj)
	{
		throw null;
	}

	public IEnumerable<T> ExecuteDeferredQuery<T>(TableMapping map)
	{
		throw null;
	}

	public T ExecuteScalar<T>()
	{
		throw null;
	}

	public void Bind(string name, object val)
	{
		throw null;
	}

	public void Bind(object val)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	private IntPtr Prepare()
	{
		throw null;
	}

	private void Finalize(IntPtr stmt)
	{
		throw null;
	}

	private void BindAll(IntPtr stmt)
	{
		throw null;
	}

	internal static void BindParameter(IntPtr stmt, int index, object value, bool storeDateTimeAsTicks)
	{
		throw null;
	}

	private object ReadCol(IntPtr stmt, int index, SQLite3.ColType type, Type clrType)
	{
		throw null;
	}

	static SQLiteCommand()
	{
		throw null;
	}
}
