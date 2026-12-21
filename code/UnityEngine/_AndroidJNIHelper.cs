// namespace: UnityEngine
// kind: class
// source: dump.cs lines 294549-294716

internal sealed class _AndroidJNIHelper // TypeDefIndex: 4636
{
	// Methods

	// RVA: 0x2B18408 Offset: 0x2B18408 VA: 0x2B18408
	public static IntPtr CreateJavaProxy(IntPtr delegateHandle, AndroidJavaProxy proxy) { }

	// RVA: 0x2B182AC Offset: 0x2B182AC VA: 0x2B182AC
	public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDDBDEC Offset: 0xDDBDEC VA: 0xDDBDEC
	// RVA: 0x2B21728 Offset: 0x2B21728 VA: 0x2B21728
	public static IntPtr InvokeJavaProxyMethod(AndroidJavaProxy proxy, IntPtr jmethodName, IntPtr jargs) { }

	// RVA: 0x2B18CD8 Offset: 0x2B18CD8 VA: 0x2B18CD8
	public static jvalue[] CreateJNIArgArray(object[] args) { }

	// RVA: 0x2B21AF8 Offset: 0x2B21AF8 VA: 0x2B21AF8
	public static object UnboxArray(AndroidJavaObject obj) { }

	// RVA: 0x2B20094 Offset: 0x2B20094 VA: 0x2B20094
	public static object Unbox(AndroidJavaObject obj) { }

	// RVA: 0x2B1F440 Offset: 0x2B1F440 VA: 0x2B1F440
	public static AndroidJavaObject Box(object obj) { }

	// RVA: 0x2B191B0 Offset: 0x2B191B0 VA: 0x2B191B0
	public static void DeleteJNIArgArray(object[] args, jvalue[] jniArgs) { }

	// RVA: 0x2B1849C Offset: 0x2B1849C VA: 0x2B1849C
	public static IntPtr ConvertToJNIArray(Array array) { }

	// RVA: -1 Offset: -1
	public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2530D54 Offset: 0x2530D54 VA: 0x2530D54
	|-_AndroidJNIHelper.ConvertFromJNIArray<bool>
	|
	|-RVA: 0x25313C4 Offset: 0x25313C4 VA: 0x25313C4
	|-_AndroidJNIHelper.ConvertFromJNIArray<char>
	|
	|-RVA: 0x2531A34 Offset: 0x2531A34 VA: 0x2531A34
	|-_AndroidJNIHelper.ConvertFromJNIArray<double>
	|
	|-RVA: 0x2532074 Offset: 0x2532074 VA: 0x2532074
	|-_AndroidJNIHelper.ConvertFromJNIArray<short>
	|
	|-RVA: 0x25326E4 Offset: 0x25326E4 VA: 0x25326E4
	|-_AndroidJNIHelper.ConvertFromJNIArray<int>
	|
	|-RVA: 0x2532D28 Offset: 0x2532D28 VA: 0x2532D28
	|-_AndroidJNIHelper.ConvertFromJNIArray<long>
	|
	|-RVA: 0x2533368 Offset: 0x2533368 VA: 0x2533368
	|-_AndroidJNIHelper.ConvertFromJNIArray<object>
	|
	|-RVA: 0x25339D0 Offset: 0x25339D0 VA: 0x25339D0
	|-_AndroidJNIHelper.ConvertFromJNIArray<sbyte>
	|
	|-RVA: 0x2534040 Offset: 0x2534040 VA: 0x2534040
	|-_AndroidJNIHelper.ConvertFromJNIArray<float>
	*/

	// RVA: 0x2B192FC Offset: 0x2B192FC VA: 0x2B192FC
	public static IntPtr GetConstructorID(IntPtr jclass, object[] args) { }

	// RVA: 0x2B1936C Offset: 0x2B1936C VA: 0x2B1936C
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, object[] args, bool isStatic) { }

	// RVA: -1 Offset: -1
	public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB86B4 Offset: 0x1FB86B4 VA: 0x1FB86B4
	|-_AndroidJNIHelper.GetMethodID<bool>
	|
	|-RVA: 0x1FB8708 Offset: 0x1FB8708 VA: 0x1FB8708
	|-_AndroidJNIHelper.GetMethodID<char>
	|
	|-RVA: 0x1FB875C Offset: 0x1FB875C VA: 0x1FB875C
	|-_AndroidJNIHelper.GetMethodID<double>
	|
	|-RVA: 0x1FB87B0 Offset: 0x1FB87B0 VA: 0x1FB87B0
	|-_AndroidJNIHelper.GetMethodID<short>
	|
	|-RVA: 0x1FB8804 Offset: 0x1FB8804 VA: 0x1FB8804
	|-_AndroidJNIHelper.GetMethodID<int>
	|
	|-RVA: 0x1FB8858 Offset: 0x1FB8858 VA: 0x1FB8858
	|-_AndroidJNIHelper.GetMethodID<long>
	|
	|-RVA: 0x1FB88AC Offset: 0x1FB88AC VA: 0x1FB88AC
	|-_AndroidJNIHelper.GetMethodID<object>
	|
	|-RVA: 0x1FB8900 Offset: 0x1FB8900 VA: 0x1FB8900
	|-_AndroidJNIHelper.GetMethodID<sbyte>
	|
	|-RVA: 0x1FB8954 Offset: 0x1FB8954 VA: 0x1FB8954
	|-_AndroidJNIHelper.GetMethodID<float>
	*/

	// RVA: -1 Offset: -1
	public static IntPtr GetFieldID<ReturnType>(IntPtr jclass, string fieldName, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB855C Offset: 0x1FB855C VA: 0x1FB855C
	|-_AndroidJNIHelper.GetFieldID<int>
	|
	|-RVA: 0x1FB8608 Offset: 0x1FB8608 VA: 0x1FB8608
	|-_AndroidJNIHelper.GetFieldID<object>
	*/

	// RVA: 0x2B17B9C Offset: 0x2B17B9C VA: 0x2B17B9C
	public static IntPtr GetConstructorID(IntPtr jclass, string signature) { }

	// RVA: 0x2B17DC0 Offset: 0x2B17DC0 VA: 0x2B17DC0
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x2B21FF4 Offset: 0x2B21FF4 VA: 0x2B21FF4
	private static IntPtr GetMethodIDFallback(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x2B17FF8 Offset: 0x2B17FF8 VA: 0x2B17FF8
	public static IntPtr GetFieldID(IntPtr jclass, string fieldName, string signature, bool isStatic) { }

	// RVA: 0x2B193B4 Offset: 0x2B193B4 VA: 0x2B193B4
	public static string GetSignature(object obj) { }

	// RVA: 0x2B19F54 Offset: 0x2B19F54 VA: 0x2B19F54
	public static string GetSignature(object[] args) { }

	// RVA: -1 Offset: -1
	public static string GetSignature<ReturnType>(object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19207EC Offset: 0x19207EC VA: 0x19207EC
	|-_AndroidJNIHelper.GetSignature<bool>
	|
	|-RVA: 0x1920938 Offset: 0x1920938 VA: 0x1920938
	|-_AndroidJNIHelper.GetSignature<char>
	|
	|-RVA: 0x1920A84 Offset: 0x1920A84 VA: 0x1920A84
	|-_AndroidJNIHelper.GetSignature<double>
	|
	|-RVA: 0x1920BD0 Offset: 0x1920BD0 VA: 0x1920BD0
	|-_AndroidJNIHelper.GetSignature<short>
	|
	|-RVA: 0x1920D1C Offset: 0x1920D1C VA: 0x1920D1C
	|-_AndroidJNIHelper.GetSignature<int>
	|
	|-RVA: 0x1920E68 Offset: 0x1920E68 VA: 0x1920E68
	|-_AndroidJNIHelper.GetSignature<long>
	|
	|-RVA: 0x1920FB4 Offset: 0x1920FB4 VA: 0x1920FB4
	|-_AndroidJNIHelper.GetSignature<object>
	|
	|-RVA: 0x1921100 Offset: 0x1921100 VA: 0x1921100
	|-_AndroidJNIHelper.GetSignature<sbyte>
	|
	|-RVA: 0x192124C Offset: 0x192124C VA: 0x192124C
	|-_AndroidJNIHelper.GetSignature<float>
	*/

	// RVA: 0x2B220F0 Offset: 0x2B220F0 VA: 0x2B220F0
	public void .ctor() { }
}

// Namespace: 
