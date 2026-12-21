using System.IO;
using System.Text;

namespace SimpleJSON;

public class JSONNumber : JSONNode
{
	private double m_Data;

	public override JSONNodeType Tag
	{
		get
		{
			throw null;
		}
	}

	public override bool IsNumber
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

	public override Enumerator GetEnumerator()
	{
		throw null;
	}

	public JSONNumber(double aData)
	{
		throw null;
	}

	public JSONNumber(string aData)
	{
		throw null;
	}

	internal override void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode)
	{
		throw null;
	}

	private static bool IsNumeric(object value)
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
