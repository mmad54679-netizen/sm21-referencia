using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace UTNotifications;

public class JSONNode
{
	private sealed class _003Cget_Childs_003Ed__17 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private JSONNode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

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

		public _003Cget_Childs_003Ed__17(int _003C_003E1__state)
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

	private sealed class _003Cget_DeepChilds_003Ed__19 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private JSONNode _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public JSONNode _003C_003E4__this;

		private IEnumerator<JSONNode> _003C_003E7__wrap1;

		private IEnumerator<JSONNode> _003C_003E7__wrap2;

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

		public _003Cget_DeepChilds_003Ed__19(int _003C_003E1__state)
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

		IEnumerator<JSONNode> IEnumerable<JSONNode>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	public virtual JSONNode Item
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

	public virtual JSONNode Item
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

	public virtual string Value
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

	public virtual int Count
	{
		get
		{
			throw null;
		}
	}

	public virtual IEnumerable<JSONNode> Childs
	{
		get
		{
			throw null;
		}
	}

	public IEnumerable<JSONNode> DeepChilds
	{
		get
		{
			throw null;
		}
	}

	public virtual int AsInt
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

	public virtual float AsFloat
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

	public virtual double AsDouble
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

	public virtual bool AsBool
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

	public virtual JSONArray AsArray
	{
		get
		{
			throw null;
		}
	}

	public virtual JSONClass AsObject
	{
		get
		{
			throw null;
		}
	}

	public virtual void Add(string aKey, JSONNode aItem)
	{
		throw null;
	}

	public virtual void Add(JSONNode aItem)
	{
		throw null;
	}

	public virtual JSONNode Remove(string aKey)
	{
		throw null;
	}

	public virtual JSONNode Remove(int aIndex)
	{
		throw null;
	}

	public virtual JSONNode Remove(JSONNode aNode)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	public virtual string ToString(string aPrefix)
	{
		throw null;
	}

	public static implicit operator JSONNode(string s)
	{
		throw null;
	}

	public static implicit operator string(JSONNode d)
	{
		throw null;
	}

	public static bool operator ==(JSONNode a, object b)
	{
		throw null;
	}

	public static bool operator !=(JSONNode a, object b)
	{
		throw null;
	}

	public override bool Equals(object obj)
	{
		throw null;
	}

	public override int GetHashCode()
	{
		throw null;
	}

	internal static string Escape(string aText)
	{
		throw null;
	}

	public static JSONNode Parse(string aJSON)
	{
		throw null;
	}

	public virtual void Serialize(BinaryWriter aWriter)
	{
		throw null;
	}

	public void SaveToStream(Stream aData)
	{
		throw null;
	}

	public void SaveToCompressedStream(Stream aData)
	{
		throw null;
	}

	public void SaveToCompressedFile(string aFileName)
	{
		throw null;
	}

	public string SaveToCompressedBase64()
	{
		throw null;
	}

	public void SaveToFile(string aFileName)
	{
		throw null;
	}

	public string SaveToBase64()
	{
		throw null;
	}

	public static JSONNode Deserialize(BinaryReader aReader)
	{
		throw null;
	}

	public static JSONNode LoadFromCompressedFile(string aFileName)
	{
		throw null;
	}

	public static JSONNode LoadFromCompressedStream(Stream aData)
	{
		throw null;
	}

	public static JSONNode LoadFromCompressedBase64(string aBase64)
	{
		throw null;
	}

	public static JSONNode LoadFromStream(Stream aData)
	{
		throw null;
	}

	public static JSONNode LoadFromFile(string aFileName)
	{
		throw null;
	}

	public static JSONNode LoadFromBase64(string aBase64)
	{
		throw null;
	}

	public JSONNode()
	{
		throw null;
	}
}
