using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace IronSourceJSON;

public static class Json
{
	private sealed class Parser : IDisposable
	{
		private enum TOKEN
		{
			NONE,
			CURLY_OPEN,
			CURLY_CLOSE,
			SQUARED_OPEN,
			SQUARED_CLOSE,
			COLON,
			COMMA,
			STRING,
			NUMBER,
			TRUE,
			FALSE,
			NULL
		}

		private const string WHITE_SPACE = " \t\n\r";

		private const string WORD_BREAK = " \t\n\r{}[],:\"";

		private StringReader json;

		private char PeekChar
		{
			get
			{
				throw null;
			}
		}

		private char NextChar
		{
			get
			{
				throw null;
			}
		}

		private string NextWord
		{
			get
			{
				throw null;
			}
		}

		private TOKEN NextToken
		{
			get
			{
				throw null;
			}
		}

		private Parser(string jsonString)
		{
			throw null;
		}

		public static object Parse(string jsonString)
		{
			throw null;
		}

		public void Dispose()
		{
			throw null;
		}

		private Dictionary<string, object> ParseObject()
		{
			throw null;
		}

		private List<object> ParseArray()
		{
			throw null;
		}

		private object ParseValue()
		{
			throw null;
		}

		private object ParseByToken(TOKEN token)
		{
			throw null;
		}

		private string ParseString()
		{
			throw null;
		}

		private object ParseNumber()
		{
			throw null;
		}

		private void EatWhitespace()
		{
			throw null;
		}
	}

	private sealed class Serializer
	{
		private StringBuilder builder;

		private Serializer()
		{
			throw null;
		}

		public static string Serialize(object obj)
		{
			throw null;
		}

		private void SerializeValue(object value)
		{
			throw null;
		}

		private void SerializeObject(IDictionary obj)
		{
			throw null;
		}

		private void SerializeArray(IList anArray)
		{
			throw null;
		}

		private void SerializeString(string str)
		{
			throw null;
		}

		private void SerializeOther(object value)
		{
			throw null;
		}
	}

	public static object Deserialize(string json)
	{
		throw null;
	}

	public static string Serialize(object obj)
	{
		throw null;
	}
}
