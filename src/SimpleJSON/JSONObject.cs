using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SimpleJSON;

public class JSONObject : JSONNode
{
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public JSONNode aNode;

		public _003C_003Ec__DisplayClass21_0()
		{
			throw null;
		}

		internal bool _003CRemove_003Eb__0(KeyValuePair<string, JSONNode> k)
		{
			throw null;
		}
	}

	private sealed class _003Cget_Children_003Ed__23 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private JSONNode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public JSONObject _003C_003E4__this;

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

		public _003Cget_Children_003Ed__23(int _003C_003E1__state)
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

	private Dictionary<string, JSONNode> m_Dict;

	private bool inline;

	public override bool Inline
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

	public override JSONNodeType Tag
	{
		get
		{
			throw null;
		}
	}

	public override bool IsObject
	{
		get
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

	public override IEnumerable<JSONNode> Children
	{
		get
		{
			throw null;
		}
	}

	public override Enumerator GetEnumerator()
	{
		throw null;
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

	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
	{
		throw null;
	}

	public override void SerializeBinary(BinaryWriter aWriter)
	{
		throw null;
	}

	public JSONObject()
	{
		throw null;
	}
}
