using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace UTNotifications;

public class JSONClass : JSONNode, IEnumerable
{
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public JSONNode aNode;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal bool _003CRemove_003Eb__0(KeyValuePair<string, JSONNode> k)
		{
			throw null;
		}
	}

	private sealed class _003Cget_Childs_003Ed__14 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private JSONNode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public JSONClass _003C_003E4__this;

		private Dictionary<string, JSONNode>.Enumerator _003C_003E7__wrap1;

		JSONNode IEnumerator<JSONNode>.Current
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

		public _003Cget_Childs_003Ed__14(int _003C_003E1__state)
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

		void IEnumerator.Reset()
		{
			throw null;
		}

		IEnumerator<JSONNode> IEnumerable<JSONNode>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private sealed class _003CGetEnumerator_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public JSONClass _003C_003E4__this;

		private Dictionary<string, JSONNode>.Enumerator _003C_003E7__wrap1;

		object IEnumerator<object>.Current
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

		public _003CGetEnumerator_003Ed__15(int _003C_003E1__state)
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

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private Dictionary<string, JSONNode> m_Dict;

	public override JSONNode Item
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

	public override JSONNode Item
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

	public override int Count
	{
		get
		{
			throw null;
		}
	}

	public override IEnumerable<JSONNode> Childs
	{
		get
		{
			throw null;
		}
	}

	public override void Add(string aKey, JSONNode aItem)
	{
		throw null;
	}

	public override JSONNode Remove(string aKey)
	{
		throw null;
	}

	public override JSONNode Remove(int aIndex)
	{
		throw null;
	}

	public override JSONNode Remove(JSONNode aNode)
	{
		throw null;
	}

	public IEnumerator GetEnumerator()
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	public override string ToString(string aPrefix)
	{
		throw null;
	}

	public override void Serialize(BinaryWriter aWriter)
	{
		throw null;
	}

	public JSONClass()
	{
		throw null;
	}
}
