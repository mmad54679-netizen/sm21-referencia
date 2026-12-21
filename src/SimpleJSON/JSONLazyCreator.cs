using System.IO;
using System.Text;

namespace SimpleJSON;

internal class JSONLazyCreator : JSONNode
{
	private JSONNode m_Node;

	private string m_Key;

	public override JSONNodeType Tag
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

	public override int AsInt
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

	public override float AsFloat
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

	public override double AsDouble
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

	public override long AsLong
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

	public override bool AsBool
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

	public override JSONArray AsArray
	{
		get
		{
			throw null;
		}
	}

	public override JSONObject AsObject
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

	public JSONLazyCreator(JSONNode aNode)
	{
		throw null;
	}

	public JSONLazyCreator(JSONNode aNode, string aKey)
	{
		throw null;
	}

	private T Set<T>(T aVal) where T : JSONNode
	{
		throw null;
	}

	public override void Add(JSONNode aItem)
	{
		throw null;
	}

	public override void Add(string aKey, JSONNode aItem)
	{
		throw null;
	}

	public static bool operator ==(JSONLazyCreator a, object b)
	{
		throw null;
	}

	public static bool operator !=(JSONLazyCreator a, object b)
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

	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
	{
		throw null;
	}

	public override void SerializeBinary(BinaryWriter aWriter)
	{
		throw null;
	}
}
