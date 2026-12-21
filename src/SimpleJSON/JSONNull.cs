using System.IO;
using System.Text;

namespace SimpleJSON;

public class JSONNull : JSONNode
{
	private static JSONNull m_StaticInstance;

	public static bool reuseSameInstance;

	public override JSONNodeType Tag
	{
		get
		{
			throw null;
		}
	}

	public override bool IsNull
	{
		get
		{
			throw null;
		}
	}

	public override string Value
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

	public static JSONNull CreateOrGet()
	{
		throw null;
	}

	private JSONNull()
	{
		throw null;
	}

	public override Enumerator GetEnumerator()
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

	static JSONNull()
	{
		throw null;
	}
}
