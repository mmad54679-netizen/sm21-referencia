using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace SimpleJSON;

public abstract class JSONNode
{
	public struct Enumerator
	{
		private enum Type
		{
			None,
			Array,
			Object
		}

		private Type type;

		private Dictionary<string, JSONNode>.Enumerator m_Object;

		private List<JSONNode>.Enumerator m_Array;

		public bool IsValid
		{
			get
			{
				throw null;
			}
		}

		public KeyValuePair<string, JSONNode> Current
		{
			get
			{
				throw null;
			}
		}

		public Enumerator(List<JSONNode>.Enumerator aArrayEnum)
		{
			throw null;
		}

		public Enumerator(Dictionary<string, JSONNode>.Enumerator aDictEnum)
		{
			throw null;
		}

		public bool MoveNext()
		{
			throw null;
		}
	}

	public struct ValueEnumerator
	{
		private Enumerator m_Enumerator;

		public JSONNode Current
		{
			get
			{
				throw null;
			}
		}

		public ValueEnumerator(List<JSONNode>.Enumerator aArrayEnum)
		{
			throw null;
		}

		public ValueEnumerator(Dictionary<string, JSONNode>.Enumerator aDictEnum)
		{
			throw null;
		}

		public ValueEnumerator(Enumerator aEnumerator)
		{
			throw null;
		}

		public bool MoveNext()
		{
			throw null;
		}

		public ValueEnumerator GetEnumerator()
		{
			throw null;
		}
	}

	public struct KeyEnumerator
	{
		private Enumerator m_Enumerator;

		public string Current
		{
			get
			{
				throw null;
			}
		}

		public KeyEnumerator(List<JSONNode>.Enumerator aArrayEnum)
		{
			throw null;
		}

		public KeyEnumerator(Dictionary<string, JSONNode>.Enumerator aDictEnum)
		{
			throw null;
		}

		public KeyEnumerator(Enumerator aEnumerator)
		{
			throw null;
		}

		public bool MoveNext()
		{
			throw null;
		}

		public KeyEnumerator GetEnumerator()
		{
			throw null;
		}
	}

	public class LinqEnumerator : IEnumerator<KeyValuePair<string, JSONNode>>, IEnumerator, IDisposable, IEnumerable<KeyValuePair<string, JSONNode>>, IEnumerable
	{
		private JSONNode m_Node;

		private Enumerator m_Enumerator;

		public KeyValuePair<string, JSONNode> Current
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

		internal LinqEnumerator(JSONNode aNode)
		{
			throw null;
		}

		public bool MoveNext()
		{
			throw null;
		}

		public void Dispose()
		{
			throw null;
		}

		public IEnumerator<KeyValuePair<string, JSONNode>> GetEnumerator()
		{
			throw null;
		}

		public void Reset()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private sealed class _003Cget_Children_003Ed__40 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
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

		public _003Cget_Children_003Ed__40(int _003C_003E1__state)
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

	private sealed class _003Cget_DeepChildren_003Ed__42 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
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

		public _003Cget_DeepChildren_003Ed__42(int _003C_003E1__state)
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

	public static bool forceASCII;

	public static bool longAsString;

	private static StringBuilder m_EscapeBuilder;

	public static JSONContainerType VectorContainerType;

	public static JSONContainerType QuaternionContainerType;

	public static JSONContainerType RectContainerType;

	public abstract JSONNodeType Tag { get; }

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

	public virtual bool IsNumber
	{
		get
		{
			throw null;
		}
	}

	public virtual bool IsString
	{
		get
		{
			throw null;
		}
	}

	public virtual bool IsBoolean
	{
		get
		{
			throw null;
		}
	}

	public virtual bool IsNull
	{
		get
		{
			throw null;
		}
	}

	public virtual bool IsArray
	{
		get
		{
			throw null;
		}
	}

	public virtual bool IsObject
	{
		get
		{
			throw null;
		}
	}

	public virtual bool Inline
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

	public virtual IEnumerable<JSONNode> Children
	{
		get
		{
			throw null;
		}
	}

	public IEnumerable<JSONNode> DeepChildren
	{
		get
		{
			throw null;
		}
	}

	public IEnumerable<KeyValuePair<string, JSONNode>> Linq
	{
		get
		{
			throw null;
		}
	}

	public KeyEnumerator Keys
	{
		get
		{
			throw null;
		}
	}

	public ValueEnumerator Values
	{
		get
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

	public virtual long AsLong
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

	public virtual JSONObject AsObject
	{
		get
		{
			throw null;
		}
	}

	internal static StringBuilder EscapeBuilder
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

	public virtual string ToString(int aIndent)
	{
		throw null;
	}

	internal abstract void WriteToStringBuilder(StringBuilder aSB, int aIndent, int aIndentInc, JSONTextMode aMode);

	public abstract Enumerator GetEnumerator();

	public static implicit operator JSONNode(string s)
	{
		throw null;
	}

	public static implicit operator string(JSONNode d)
	{
		throw null;
	}

	public static implicit operator JSONNode(double n)
	{
		throw null;
	}

	public static implicit operator double(JSONNode d)
	{
		throw null;
	}

	public static implicit operator JSONNode(float n)
	{
		throw null;
	}

	public static implicit operator float(JSONNode d)
	{
		throw null;
	}

	public static implicit operator JSONNode(int n)
	{
		throw null;
	}

	public static implicit operator int(JSONNode d)
	{
		throw null;
	}

	public static implicit operator JSONNode(long n)
	{
		throw null;
	}

	public static implicit operator long(JSONNode d)
	{
		throw null;
	}

	public static implicit operator JSONNode(bool b)
	{
		throw null;
	}

	public static implicit operator bool(JSONNode d)
	{
		throw null;
	}

	public static implicit operator JSONNode(KeyValuePair<string, JSONNode> aKeyValue)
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

	private static JSONNode ParseElement(string token, bool quoted)
	{
		throw null;
	}

	public static JSONNode Parse(string aJSON)
	{
		throw null;
	}

	public abstract void SerializeBinary(BinaryWriter aWriter);

	public void SaveToBinaryStream(Stream aData)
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

	public void SaveToBinaryFile(string aFileName)
	{
		throw null;
	}

	public string SaveToBinaryBase64()
	{
		throw null;
	}

	public static JSONNode DeserializeBinary(BinaryReader aReader)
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

	public static JSONNode LoadFromBinaryStream(Stream aData)
	{
		throw null;
	}

	public static JSONNode LoadFromBinaryFile(string aFileName)
	{
		throw null;
	}

	public static JSONNode LoadFromBinaryBase64(string aBase64)
	{
		throw null;
	}

	private static JSONNode GetContainer(JSONContainerType aType)
	{
		throw null;
	}

	public static implicit operator JSONNode(Vector2 aVec)
	{
		throw null;
	}

	public static implicit operator JSONNode(Vector3 aVec)
	{
		throw null;
	}

	public static implicit operator JSONNode(Vector4 aVec)
	{
		throw null;
	}

	public static implicit operator JSONNode(Quaternion aRot)
	{
		throw null;
	}

	public static implicit operator JSONNode(Rect aRect)
	{
		throw null;
	}

	public static implicit operator JSONNode(RectOffset aRect)
	{
		throw null;
	}

	public static implicit operator Vector2(JSONNode aNode)
	{
		throw null;
	}

	public static implicit operator Vector3(JSONNode aNode)
	{
		throw null;
	}

	public static implicit operator Vector4(JSONNode aNode)
	{
		throw null;
	}

	public static implicit operator Quaternion(JSONNode aNode)
	{
		throw null;
	}

	public static implicit operator Rect(JSONNode aNode)
	{
		throw null;
	}

	public static implicit operator RectOffset(JSONNode aNode)
	{
		throw null;
	}

	public static implicit operator List<object>(JSONNode v)
	{
		throw null;
	}

	public Vector2 ReadVector2(Vector2 aDefault)
	{
		throw null;
	}

	public Vector2 ReadVector2(string aXName, string aYName)
	{
		throw null;
	}

	public Vector2 ReadVector2()
	{
		throw null;
	}

	public JSONNode WriteVector2(Vector2 aVec, string aXName = "x", string aYName = "y")
	{
		throw null;
	}

	public Vector3 ReadVector3(Vector3 aDefault)
	{
		throw null;
	}

	public Vector3 ReadVector3(string aXName, string aYName, string aZName)
	{
		throw null;
	}

	public Vector3 ReadVector3()
	{
		throw null;
	}

	public JSONNode WriteVector3(Vector3 aVec, string aXName = "x", string aYName = "y", string aZName = "z")
	{
		throw null;
	}

	public Vector4 ReadVector4(Vector4 aDefault)
	{
		throw null;
	}

	public Vector4 ReadVector4()
	{
		throw null;
	}

	public JSONNode WriteVector4(Vector4 aVec)
	{
		throw null;
	}

	public Quaternion ReadQuaternion(Quaternion aDefault)
	{
		throw null;
	}

	public Quaternion ReadQuaternion()
	{
		throw null;
	}

	public JSONNode WriteQuaternion(Quaternion aRot)
	{
		throw null;
	}

	public Rect ReadRect(Rect aDefault)
	{
		throw null;
	}

	public Rect ReadRect()
	{
		throw null;
	}

	public JSONNode WriteRect(Rect aRect)
	{
		throw null;
	}

	public RectOffset ReadRectOffset(RectOffset aDefault)
	{
		throw null;
	}

	public RectOffset ReadRectOffset()
	{
		throw null;
	}

	public JSONNode WriteRectOffset(RectOffset aRect)
	{
		throw null;
	}

	public Matrix4x4 ReadMatrix()
	{
		throw null;
	}

	public JSONNode WriteMatrix(Matrix4x4 aMatrix)
	{
		throw null;
	}

	protected JSONNode()
	{
		throw null;
	}

	static JSONNode()
	{
		throw null;
	}
}
