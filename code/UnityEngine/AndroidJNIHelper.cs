// namespace: UnityEngine
// kind: class
// source: dump.cs lines 292963-293114

public static class AndroidJNIHelper // TypeDefIndex: 4625
{
	// Properties
	public static bool debug { get; set; }

	// Methods

	// RVA: 0x2B17AD4 Offset: 0x2B17AD4 VA: 0x2B17AD4
	public static bool get_debug() { }

	// RVA: 0x2B17B08 Offset: 0x2B17B08 VA: 0x2B17B08
	public static void set_debug(bool value) { }

	// RVA: 0x2B17B48 Offset: 0x2B17B48 VA: 0x2B17B48
	public static IntPtr GetConstructorID(IntPtr javaClass) { }

	// RVA: 0x2B17B98 Offset: 0x2B17B98 VA: 0x2B17B98
	public static IntPtr GetConstructorID(IntPtr javaClass, string signature) { }

	// RVA: 0x2B17D4C Offset: 0x2B17D4C VA: 0x2B17D4C
	public static IntPtr GetMethodID(IntPtr javaClass, string methodName) { }

	// RVA: 0x2B17DB8 Offset: 0x2B17DB8 VA: 0x2B17DB8
	public static IntPtr GetMethodID(IntPtr javaClass, string methodName, string signature) { }

	// RVA: 0x2B17DB0 Offset: 0x2B17DB0 VA: 0x2B17DB0
	public static IntPtr GetMethodID(IntPtr javaClass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x2B17F84 Offset: 0x2B17F84 VA: 0x2B17F84
	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName) { }

	// RVA: 0x2B17FF0 Offset: 0x2B17FF0 VA: 0x2B17FF0
	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName, string signature) { }

	// RVA: 0x2B17FE8 Offset: 0x2B17FE8 VA: 0x2B17FE8
	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName, string signature, bool isStatic) { }

	// RVA: 0x2B182A8 Offset: 0x2B182A8 VA: 0x2B182A8
	public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	// RVA: 0x2B1830C Offset: 0x2B1830C VA: 0x2B1830C
	public static IntPtr CreateJavaProxy(AndroidJavaProxy proxy) { }

	// RVA: 0x2B18498 Offset: 0x2B18498 VA: 0x2B18498
	public static IntPtr ConvertToJNIArray(Array array) { }

	// RVA: 0x2B18CD4 Offset: 0x2B18CD4 VA: 0x2B18CD4
	public static jvalue[] CreateJNIArgArray(object[] args) { }

	// RVA: 0x2B191AC Offset: 0x2B191AC VA: 0x2B191AC
	public static void DeleteJNIArgArray(object[] args, jvalue[] jniArgs) { }

	// RVA: 0x2B192D0 Offset: 0x2B192D0 VA: 0x2B192D0
	public static IntPtr GetConstructorID(IntPtr jclass, object[] args) { }

	// RVA: 0x2B19328 Offset: 0x2B19328 VA: 0x2B19328
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, object[] args, bool isStatic) { }

	// RVA: 0x2B193B0 Offset: 0x2B193B0 VA: 0x2B193B0
	public static string GetSignature(object obj) { }

	// RVA: 0x2B19F50 Offset: 0x2B19F50 VA: 0x2B19F50
	public static string GetSignature(object[] args) { }

	// RVA: -1 Offset: -1
	public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2530CC4 Offset: 0x2530CC4 VA: 0x2530CC4
	|-AndroidJNIHelper.ConvertFromJNIArray<bool>
	|
	|-RVA: 0x2530CD4 Offset: 0x2530CD4 VA: 0x2530CD4
	|-AndroidJNIHelper.ConvertFromJNIArray<char>
	|
	|-RVA: 0x2530CE4 Offset: 0x2530CE4 VA: 0x2530CE4
	|-AndroidJNIHelper.ConvertFromJNIArray<double>
	|
	|-RVA: 0x2530CF4 Offset: 0x2530CF4 VA: 0x2530CF4
	|-AndroidJNIHelper.ConvertFromJNIArray<short>
	|
	|-RVA: 0x2530D04 Offset: 0x2530D04 VA: 0x2530D04
	|-AndroidJNIHelper.ConvertFromJNIArray<int>
	|
	|-RVA: 0x2530D14 Offset: 0x2530D14 VA: 0x2530D14
	|-AndroidJNIHelper.ConvertFromJNIArray<long>
	|
	|-RVA: 0x2530D24 Offset: 0x2530D24 VA: 0x2530D24
	|-AndroidJNIHelper.ConvertFromJNIArray<object>
	|
	|-RVA: 0x2530D34 Offset: 0x2530D34 VA: 0x2530D34
	|-AndroidJNIHelper.ConvertFromJNIArray<sbyte>
	|
	|-RVA: 0x2530D44 Offset: 0x2530D44 VA: 0x2530D44
	|-AndroidJNIHelper.ConvertFromJNIArray<float>
	*/

	// RVA: -1 Offset: -1
	public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB84A8 Offset: 0x1FB84A8 VA: 0x1FB84A8
	|-AndroidJNIHelper.GetMethodID<bool>
	|
	|-RVA: 0x1FB84BC Offset: 0x1FB84BC VA: 0x1FB84BC
	|-AndroidJNIHelper.GetMethodID<char>
	|
	|-RVA: 0x1FB84D0 Offset: 0x1FB84D0 VA: 0x1FB84D0
	|-AndroidJNIHelper.GetMethodID<double>
	|
	|-RVA: 0x1FB84E4 Offset: 0x1FB84E4 VA: 0x1FB84E4
	|-AndroidJNIHelper.GetMethodID<short>
	|
	|-RVA: 0x1FB84F8 Offset: 0x1FB84F8 VA: 0x1FB84F8
	|-AndroidJNIHelper.GetMethodID<int>
	|
	|-RVA: 0x1FB850C Offset: 0x1FB850C VA: 0x1FB850C
	|-AndroidJNIHelper.GetMethodID<long>
	|
	|-RVA: 0x1FB8520 Offset: 0x1FB8520 VA: 0x1FB8520
	|-AndroidJNIHelper.GetMethodID<object>
	|
	|-RVA: 0x1FB8534 Offset: 0x1FB8534 VA: 0x1FB8534
	|-AndroidJNIHelper.GetMethodID<sbyte>
	|
	|-RVA: 0x1FB8548 Offset: 0x1FB8548 VA: 0x1FB8548
	|-AndroidJNIHelper.GetMethodID<float>
	*/

	// RVA: -1 Offset: -1
	public static IntPtr GetFieldID<FieldType>(IntPtr jclass, string fieldName, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB8480 Offset: 0x1FB8480 VA: 0x1FB8480
	|-AndroidJNIHelper.GetFieldID<int>
	|
	|-RVA: 0x1FB8494 Offset: 0x1FB8494 VA: 0x1FB8494
	|-AndroidJNIHelper.GetFieldID<object>
	*/

	// RVA: -1 Offset: -1
	public static string GetSignature<ReturnType>(object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19207DC Offset: 0x19207DC VA: 0x19207DC
	|-AndroidJNIHelper.GetSignature<object>
	*/
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDDB13C Offset: 0xDDB13C VA: 0xDDB13C
[NativeConditionalAttribute] // RVA: 0xDDB13C Offset: 0xDDB13C VA: 0xDDB13C
[StaticAccessorAttribute] // RVA: 0xDDB13C Offset: 0xDDB13C VA: 0xDDB13C
