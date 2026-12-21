using System;
using UnityEngine;

namespace Google.Developers;

public class JavaObjWrapper
{
	private IntPtr raw;

	private IntPtr cachedRawClass;

	public IntPtr RawObject
	{
		get
		{
			throw null;
		}
	}

	public virtual IntPtr RawClass
	{
		get
		{
			throw null;
		}
	}

	protected JavaObjWrapper()
	{
		throw null;
	}

	public JavaObjWrapper(string clazzName)
	{
		throw null;
	}

	public JavaObjWrapper(IntPtr rawObject)
	{
		throw null;
	}

	public void CreateInstance(string clazzName, object[] args)
	{
		throw null;
	}

	protected static jvalue[] ConstructArgArray(object[] theArgs)
	{
		throw null;
	}

	public static T StaticInvokeObjectCall<T>(string type, string name, string sig, object[] args)
	{
		throw null;
	}

	public static void StaticInvokeCallVoid(string type, string name, string sig, object[] args)
	{
		throw null;
	}

	public static T GetStaticObjectField<T>(string clsName, string name, string sig)
	{
		throw null;
	}

	public static int GetStaticIntField(string clsName, string name)
	{
		throw null;
	}

	public static string GetStaticStringField(string clsName, string name)
	{
		throw null;
	}

	public static float GetStaticFloatField(string clsName, string name)
	{
		throw null;
	}

	public void InvokeCallVoid(string name, string sig, object[] args)
	{
		throw null;
	}

	public T InvokeCall<T>(string name, string sig, object[] args)
	{
		throw null;
	}

	public static T StaticInvokeCall<T>(string type, string name, string sig, object[] args)
	{
		throw null;
	}

	public T InvokeObjectCall<T>(string name, string sig, object[] theArgs)
	{
		throw null;
	}
}
