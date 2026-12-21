// namespace: UnityEngine
// kind: class
// source: dump.cs lines 294188-294480

public class AndroidJavaObject : IDisposable // TypeDefIndex: 4633
{
	// Fields
	private static bool enableDebugPrints; // 0x0
	internal GlobalJavaObjectRef m_jobject; // 0x10
	internal GlobalJavaObjectRef m_jclass; // 0x18

	// Methods

	// RVA: 0x2B1DCD8 Offset: 0x2B1DCD8 VA: 0x2B1DCD8
	public void .ctor(string className, string[] args) { }

	// RVA: 0x2B1DF4C Offset: 0x2B1DF4C VA: 0x2B1DF4C
	public void .ctor(string className, AndroidJavaObject[] args) { }

	// RVA: 0x2B1E010 Offset: 0x2B1E010 VA: 0x2B1E010
	public void .ctor(string className, AndroidJavaClass[] args) { }

	// RVA: 0x2B1E0D4 Offset: 0x2B1E0D4 VA: 0x2B1E0D4
	public void .ctor(string className, AndroidJavaProxy[] args) { }

	// RVA: 0x2B1E198 Offset: 0x2B1E198 VA: 0x2B1E198
	public void .ctor(string className, AndroidJavaRunnable[] args) { }

	// RVA: 0x2B1E25C Offset: 0x2B1E25C VA: 0x2B1E25C
	public void .ctor(string className, object[] args) { }

	// RVA: 0x2B1E29C Offset: 0x2B1E29C VA: 0x2B1E29C Slot: 4
	public void Dispose() { }

	// RVA: -1 Offset: -1
	public void Call<T>(string methodName, T[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1934614 Offset: 0x1934614 VA: 0x1934614
	|-AndroidJavaObject.Call<object>
	*/

	// RVA: 0x2B1E318 Offset: 0x2B1E318 VA: 0x2B1E318
	public void Call(string methodName, object[] args) { }

	// RVA: -1 Offset: -1
	public void CallStatic<T>(string methodName, T[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19346D4 Offset: 0x19346D4 VA: 0x19346D4
	|-AndroidJavaObject.CallStatic<object>
	*/

	// RVA: 0x2B1E430 Offset: 0x2B1E430 VA: 0x2B1E430
	public void CallStatic(string methodName, object[] args) { }

	// RVA: -1 Offset: -1
	public FieldType Get<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2534680 Offset: 0x2534680 VA: 0x2534680
	|-AndroidJavaObject.Get<AndroidJavaObject>
	|-AndroidJavaObject.Get<object>
	*/

	// RVA: -1 Offset: -1
	public void Set<FieldType>(string fieldName, FieldType val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1934794 Offset: 0x1934794 VA: 0x1934794
	|-AndroidJavaObject.Set<object>
	*/

	// RVA: -1 Offset: -1
	public FieldType GetStatic<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25346A0 Offset: 0x25346A0 VA: 0x25346A0
	|-AndroidJavaObject.GetStatic<int>
	|
	|-RVA: 0x25346C0 Offset: 0x25346C0 VA: 0x25346C0
	|-AndroidJavaObject.GetStatic<string>
	|-AndroidJavaObject.GetStatic<AndroidJavaObject>
	|-AndroidJavaObject.GetStatic<object>
	*/

	// RVA: -1 Offset: -1
	public void SetStatic<FieldType>(string fieldName, FieldType val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19347B4 Offset: 0x19347B4 VA: 0x19347B4
	|-AndroidJavaObject.SetStatic<object>
	*/

	// RVA: 0x2B1E548 Offset: 0x2B1E548 VA: 0x2B1E548
	public IntPtr GetRawObject() { }

	// RVA: 0x2B1E580 Offset: 0x2B1E580 VA: 0x2B1E580
	public IntPtr GetRawClass() { }

	// RVA: -1 Offset: -1
	public ReturnType Call<ReturnType, T>(string methodName, T[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25368F8 Offset: 0x25368F8 VA: 0x25368F8
	|-AndroidJavaObject.Call<object, object>
	*/

	// RVA: -1 Offset: -1
	public ReturnType Call<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2536838 Offset: 0x2536838 VA: 0x2536838
	|-AndroidJavaObject.Call<bool>
	|
	|-RVA: 0x2536858 Offset: 0x2536858 VA: 0x2536858
	|-AndroidJavaObject.Call<char>
	|
	|-RVA: 0x2536878 Offset: 0x2536878 VA: 0x2536878
	|-AndroidJavaObject.Call<double>
	|
	|-RVA: 0x2536898 Offset: 0x2536898 VA: 0x2536898
	|-AndroidJavaObject.Call<short>
	|
	|-RVA: 0x25368B8 Offset: 0x25368B8 VA: 0x25368B8
	|-AndroidJavaObject.Call<int>
	|
	|-RVA: 0x25368D8 Offset: 0x25368D8 VA: 0x25368D8
	|-AndroidJavaObject.Call<long>
	|
	|-RVA: 0x25369CC Offset: 0x25369CC VA: 0x25369CC
	|-AndroidJavaObject.Call<object>
	|-AndroidJavaObject.Call<string>
	|-AndroidJavaObject.Call<AndroidJavaObject>
	|
	|-RVA: 0x25369EC Offset: 0x25369EC VA: 0x25369EC
	|-AndroidJavaObject.Call<sbyte>
	|
	|-RVA: 0x2536A0C Offset: 0x2536A0C VA: 0x2536A0C
	|-AndroidJavaObject.Call<float>
	*/

	// RVA: -1 Offset: -1
	public ReturnType CallStatic<ReturnType, T>(string methodName, T[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2536A8C Offset: 0x2536A8C VA: 0x2536A8C
	|-AndroidJavaObject.CallStatic<object, object>
	*/

	// RVA: -1 Offset: -1
	public ReturnType CallStatic<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2536A2C Offset: 0x2536A2C VA: 0x2536A2C
	|-AndroidJavaObject.CallStatic<bool>
	|
	|-RVA: 0x2536A6C Offset: 0x2536A6C VA: 0x2536A6C
	|-AndroidJavaObject.CallStatic<long>
	|
	|-RVA: 0x2536B60 Offset: 0x2536B60 VA: 0x2536B60
	|-AndroidJavaObject.CallStatic<string>
	|-AndroidJavaObject.CallStatic<object>
	|-AndroidJavaObject.CallStatic<AndroidJavaObject>
	|
	|-RVA: 0x2536A4C Offset: 0x2536A4C VA: 0x2536A4C
	|-AndroidJavaObject.CallStatic<int>
	*/

	// RVA: 0x2B1DA60 Offset: 0x2B1DA60 VA: 0x2B1DA60
	protected void DebugPrint(string msg) { }

	// RVA: 0x2B1E5B8 Offset: 0x2B1E5B8 VA: 0x2B1E5B8
	protected void DebugPrint(string call, string methodName, string signature, object[] args) { }

	// RVA: 0x2B1DD9C Offset: 0x2B1DD9C VA: 0x2B1DD9C
	private void _AndroidJavaObject(string className, object[] args) { }

	// RVA: 0x2B1E8FC Offset: 0x2B1E8FC VA: 0x2B1E8FC
	internal void .ctor(IntPtr jobject) { }

	// RVA: 0x2B1D98C Offset: 0x2B1D98C VA: 0x2B1D98C
	internal void .ctor() { }

	// RVA: 0x2B1E9F8 Offset: 0x2B1E9F8 VA: 0x2B1E9F8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2B1EA6C Offset: 0x2B1EA6C VA: 0x2B1EA6C Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x2B1E31C Offset: 0x2B1E31C VA: 0x2B1E31C
	protected void _Call(string methodName, object[] args) { }

	// RVA: -1 Offset: -1
	protected ReturnType _Call<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2536B80 Offset: 0x2536B80 VA: 0x2536B80
	|-AndroidJavaObject._Call<bool>
	|
	|-RVA: 0x2537A74 Offset: 0x2537A74 VA: 0x2537A74
	|-AndroidJavaObject._Call<char>
	|
	|-RVA: 0x253895C Offset: 0x253895C VA: 0x253895C
	|-AndroidJavaObject._Call<double>
	|
	|-RVA: 0x2539860 Offset: 0x2539860 VA: 0x2539860
	|-AndroidJavaObject._Call<short>
	|
	|-RVA: 0x253A748 Offset: 0x253A748 VA: 0x253A748
	|-AndroidJavaObject._Call<int>
	|
	|-RVA: 0x253B630 Offset: 0x253B630 VA: 0x253B630
	|-AndroidJavaObject._Call<long>
	|
	|-RVA: 0x253C51C Offset: 0x253C51C VA: 0x253C51C
	|-AndroidJavaObject._Call<object>
	|
	|-RVA: 0x253D308 Offset: 0x253D308 VA: 0x253D308
	|-AndroidJavaObject._Call<sbyte>
	|
	|-RVA: 0x253E1F0 Offset: 0x253E1F0 VA: 0x253E1F0
	|-AndroidJavaObject._Call<float>
	*/

	// RVA: -1 Offset: -1
	protected FieldType _Get<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25346E0 Offset: 0x25346E0 VA: 0x25346E0
	|-AndroidJavaObject._Get<object>
	*/

	// RVA: -1 Offset: -1
	protected void _Set<FieldType>(string fieldName, FieldType val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19347D4 Offset: 0x19347D4 VA: 0x19347D4
	|-AndroidJavaObject._Set<object>
	*/

	// RVA: 0x2B1E434 Offset: 0x2B1E434 VA: 0x2B1E434
	protected void _CallStatic(string methodName, object[] args) { }

	// RVA: -1 Offset: -1
	protected ReturnType _CallStatic<ReturnType>(string methodName, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x253F0F4 Offset: 0x253F0F4 VA: 0x253F0F4
	|-AndroidJavaObject._CallStatic<bool>
	|
	|-RVA: 0x253FFE8 Offset: 0x253FFE8 VA: 0x253FFE8
	|-AndroidJavaObject._CallStatic<int>
	|
	|-RVA: 0x2540ED0 Offset: 0x2540ED0 VA: 0x2540ED0
	|-AndroidJavaObject._CallStatic<long>
	|
	|-RVA: 0x2541DBC Offset: 0x2541DBC VA: 0x2541DBC
	|-AndroidJavaObject._CallStatic<object>
	*/

	// RVA: -1 Offset: -1
	protected FieldType _GetStatic<FieldType>(string fieldName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2534FC4 Offset: 0x2534FC4 VA: 0x2534FC4
	|-AndroidJavaObject._GetStatic<int>
	|
	|-RVA: 0x25358F0 Offset: 0x25358F0 VA: 0x25358F0
	|-AndroidJavaObject._GetStatic<object>
	*/

	// RVA: -1 Offset: -1
	protected void _SetStatic<FieldType>(string fieldName, FieldType val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1935298 Offset: 0x1935298 VA: 0x1935298
	|-AndroidJavaObject._SetStatic<object>
	*/

	// RVA: 0x2B1EB1C Offset: 0x2B1EB1C VA: 0x2B1EB1C
	internal static AndroidJavaObject AndroidJavaObjectDeleteLocalRef(IntPtr jobject) { }

	// RVA: 0x2B1EBB4 Offset: 0x2B1EBB4 VA: 0x2B1EBB4
	internal static AndroidJavaClass AndroidJavaClassDeleteLocalRef(IntPtr jclass) { }

	// RVA: 0x2B1E564 Offset: 0x2B1E564 VA: 0x2B1E564
	protected IntPtr _GetRawObject() { }

	// RVA: 0x2B1E59C Offset: 0x2B1E59C VA: 0x2B1E59C
	protected IntPtr _GetRawClass() { }

	// RVA: 0x2B1EC4C Offset: 0x2B1EC4C VA: 0x2B1EC4C
	private static void .cctor() { }
}

// Namespace: UnityEngine
