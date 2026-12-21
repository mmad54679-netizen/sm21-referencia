using System.IO;
using System.Text;

namespace SimpleJSON;

public class JSONString : JSONNode
{
	private string m_Data;

	public override JSONNodeType Tag
	{
		get
		{
			throw null;
		}
	}

	public override bool IsString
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

	public override Enumerator GetEnumerator()
	{
		throw null;
	}

	public JSONString(string aData)
	{
		throw null;
	}

	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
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

	public override void SerializeBinary(BinaryWriter aWriter)
	{
		throw null;
	}
}
