// namespace: Google.Developers
// kind: class
// source: dump.cs lines 556401-556527

public class JavaObjWrapper // TypeDefIndex: 11032
{
	// Fields
	private IntPtr raw; // 0x10
	private IntPtr cachedRawClass; // 0x18

	// Properties
	public IntPtr RawObject { get; }
	public virtual IntPtr RawClass { get; }

	// Methods

	// RVA: 0x12D22A0 Offset: 0x12D22A0 VA: 0x12D22A0
	protected void .ctor() { }

	// RVA: 0x12D22EC Offset: 0x12D22EC VA: 0x12D22EC
	public void .ctor(string clazzName) { }

	// RVA: 0x12D2360 Offset: 0x12D2360 VA: 0x12D2360
	public void .ctor(IntPtr rawObject) { }

	// RVA: 0x12D23C0 Offset: 0x12D23C0 VA: 0x12D23C0
	public IntPtr get_RawObject() { }

	// RVA: 0x12D23C8 Offset: 0x12D23C8 VA: 0x12D23C8 Slot: 4
	public virtual IntPtr get_RawClass() { }

	// RVA: 0x12D2444 Offset: 0x12D2444 VA: 0x12D2444
	public void CreateInstance(string clazzName, object[] args) { }

	// RVA: 0x12D2588 Offset: 0x12D2588 VA: 0x12D2588
	protected static jvalue[] ConstructArgArray(object[] theArgs) { }

	// RVA: -1 Offset: -1
	public static T StaticInvokeObjectCall<T>(string type, string name, string sig, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1757F8C Offset: 0x1757F8C VA: 0x1757F8C
	|-JavaObjWrapper.StaticInvokeObjectCall<int>
	|
	|-RVA: 0x175840C Offset: 0x175840C VA: 0x175840C
	|-JavaObjWrapper.StaticInvokeObjectCall<object>
	*/

	// RVA: 0x12D2970 Offset: 0x12D2970 VA: 0x12D2970
	public static void StaticInvokeCallVoid(string type, string name, string sig, object[] args) { }

	// RVA: -1 Offset: -1
	public static T GetStaticObjectField<T>(string clsName, string name, string sig) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1945C24 Offset: 0x1945C24 VA: 0x1945C24
	|-JavaObjWrapper.GetStaticObjectField<StatsObject>
	|-JavaObjWrapper.GetStaticObjectField<object>
	*/

	// RVA: 0x12D2A30 Offset: 0x12D2A30 VA: 0x12D2A30
	public static int GetStaticIntField(string clsName, string name) { }

	// RVA: 0x12D2AB0 Offset: 0x12D2AB0 VA: 0x12D2AB0
	public static string GetStaticStringField(string clsName, string name) { }

	// RVA: 0x12D2B30 Offset: 0x12D2B30 VA: 0x12D2B30
	public static float GetStaticFloatField(string clsName, string name) { }

	// RVA: 0x12D2BB0 Offset: 0x12D2BB0 VA: 0x12D2BB0
	public void InvokeCallVoid(string name, string sig, object[] args) { }

	// RVA: -1 Offset: -1
	public T InvokeCall<T>(string name, string sig, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1947DF4 Offset: 0x1947DF4 VA: 0x1947DF4
	|-JavaObjWrapper.InvokeCall<PendingResult<Status>>
	|-JavaObjWrapper.InvokeCall<Status>
	|-JavaObjWrapper.InvokeCall<ConnectionResult>
	|-JavaObjWrapper.InvokeCall<object>
	|-JavaObjWrapper.InvokeCall<string>
	|
	|-RVA: 0x1945EE0 Offset: 0x1945EE0 VA: 0x1945EE0
	|-JavaObjWrapper.InvokeCall<bool>
	|
	|-RVA: 0x1946940 Offset: 0x1946940 VA: 0x1946940
	|-JavaObjWrapper.InvokeCall<int>
	|
	|-RVA: 0x1947398 Offset: 0x1947398 VA: 0x1947398
	|-JavaObjWrapper.InvokeCall<IntPtr>
	|
	|-RVA: 0x19487B4 Offset: 0x19487B4 VA: 0x19487B4
	|-JavaObjWrapper.InvokeCall<float>
	*/

	// RVA: -1 Offset: -1
	public static T StaticInvokeCall<T>(string type, string name, string sig, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1757650 Offset: 0x1757650 VA: 0x1757650
	|-JavaObjWrapper.StaticInvokeCall<PendingResult<Status>>
	|-JavaObjWrapper.StaticInvokeCall<object>
	|-JavaObjWrapper.StaticInvokeCall<string>
	|
	|-RVA: 0x194A6E0 Offset: 0x194A6E0 VA: 0x194A6E0
	|-JavaObjWrapper.StaticInvokeCall<int>
	*/

	// RVA: -1 Offset: -1
	public T InvokeObjectCall<T>(string name, string sig, object[] theArgs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1949210 Offset: 0x1949210 VA: 0x1949210
	|-JavaObjWrapper.InvokeObjectCall<bool>
	|
	|-RVA: 0x1949640 Offset: 0x1949640 VA: 0x1949640
	|-JavaObjWrapper.InvokeObjectCall<int>
	|
	|-RVA: 0x1949A6C Offset: 0x1949A6C VA: 0x1949A6C
	|-JavaObjWrapper.InvokeObjectCall<IntPtr>
	|
	|-RVA: 0x1949E9C Offset: 0x1949E9C VA: 0x1949E9C
	|-JavaObjWrapper.InvokeObjectCall<object>
	|
	|-RVA: 0x194A2A8 Offset: 0x194A2A8 VA: 0x194A2A8
	|-JavaObjWrapper.InvokeObjectCall<float>
	*/
}

// Namespace: GooglePlayGames
