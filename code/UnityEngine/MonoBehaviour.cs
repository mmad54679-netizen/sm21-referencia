// namespace: UnityEngine
// kind: class
// source: dump.cs lines 273349-273453

public class MonoBehaviour : Behaviour // TypeDefIndex: 3989
{
	// Properties
	public bool useGUILayout { get; set; }

	// Methods

	// RVA: 0x24D8780 Offset: 0x24D8780 VA: 0x24D8780
	public bool IsInvoking() { }

	// RVA: 0x24D8800 Offset: 0x24D8800 VA: 0x24D8800
	public void CancelInvoke() { }

	// RVA: 0x24D8880 Offset: 0x24D8880 VA: 0x24D8880
	public void Invoke(string methodName, float time) { }

	// RVA: 0x24D894C Offset: 0x24D894C VA: 0x24D894C
	public void InvokeRepeating(string methodName, float time, float repeatRate) { }

	// RVA: 0x24D8A2C Offset: 0x24D8A2C VA: 0x24D8A2C
	public void CancelInvoke(string methodName) { }

	// RVA: 0x24D8ACC Offset: 0x24D8ACC VA: 0x24D8ACC
	public bool IsInvoking(string methodName) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB9100 Offset: 0xDB9100 VA: 0xDB9100
	// RVA: 0x24D8B6C Offset: 0x24D8B6C VA: 0x24D8B6C
	public Coroutine StartCoroutine(string methodName) { }

	// RVA: 0x24D8B74 Offset: 0x24D8B74 VA: 0x24D8B74
	public Coroutine StartCoroutine(string methodName, object value) { }

	// RVA: 0x24D8D2C Offset: 0x24D8D2C VA: 0x24D8D2C
	public Coroutine StartCoroutine(IEnumerator routine) { }

	[ObsoleteAttribute] // RVA: 0xDB9110 Offset: 0xDB9110 VA: 0xDB9110
	// RVA: 0x24D8E88 Offset: 0x24D8E88 VA: 0x24D8E88
	public Coroutine StartCoroutine_Auto(IEnumerator routine) { }

	// RVA: 0x24D8E8C Offset: 0x24D8E8C VA: 0x24D8E8C
	public void StopCoroutine(IEnumerator routine) { }

	// RVA: 0x24D8FE8 Offset: 0x24D8FE8 VA: 0x24D8FE8
	public void StopCoroutine(Coroutine routine) { }

	// RVA: 0x24D9144 Offset: 0x24D9144 VA: 0x24D9144
	public void StopCoroutine(string methodName) { }

	// RVA: 0x24D9194 Offset: 0x24D9194 VA: 0x24D9194
	public void StopAllCoroutines() { }

	// RVA: 0x24D91D4 Offset: 0x24D91D4 VA: 0x24D91D4
	public bool get_useGUILayout() { }

	// RVA: 0x24D9214 Offset: 0x24D9214 VA: 0x24D9214
	public void set_useGUILayout(bool value) { }

	// RVA: 0x24D9264 Offset: 0x24D9264 VA: 0x24D9264
	public static void print(object message) { }

	[FreeFunctionAttribute] // RVA: 0xDB914C Offset: 0xDB914C VA: 0xDB914C
	// RVA: 0x24D8840 Offset: 0x24D8840 VA: 0x24D8840
	private static void Internal_CancelInvokeAll(MonoBehaviour self) { }

	[FreeFunctionAttribute] // RVA: 0xDB9184 Offset: 0xDB9184 VA: 0xDB9184
	// RVA: 0x24D87C0 Offset: 0x24D87C0 VA: 0x24D87C0
	private static bool Internal_IsInvokingAll(MonoBehaviour self) { }

	[FreeFunctionAttribute] // RVA: 0xDB91BC Offset: 0xDB91BC VA: 0xDB91BC
	// RVA: 0x24D88E4 Offset: 0x24D88E4 VA: 0x24D88E4
	private static void InvokeDelayed(MonoBehaviour self, string methodName, float time, float repeatRate) { }

	[FreeFunctionAttribute] // RVA: 0xDB91CC Offset: 0xDB91CC VA: 0xDB91CC
	// RVA: 0x24D8A7C Offset: 0x24D8A7C VA: 0x24D8A7C
	private static void CancelInvoke(MonoBehaviour self, string methodName) { }

	[FreeFunctionAttribute] // RVA: 0xDB91DC Offset: 0xDB91DC VA: 0xDB91DC
	// RVA: 0x24D8B1C Offset: 0x24D8B1C VA: 0x24D8B1C
	private static bool IsInvoking(MonoBehaviour self, string methodName) { }

	[FreeFunctionAttribute] // RVA: 0xDB91EC Offset: 0xDB91EC VA: 0xDB91EC
	// RVA: 0x24D8C94 Offset: 0x24D8C94 VA: 0x24D8C94
	private static bool IsObjectMonoBehaviour(Object obj) { }

	// RVA: 0x24D8CD4 Offset: 0x24D8CD4 VA: 0x24D8CD4
	private Coroutine StartCoroutineManaged(string methodName, object value) { }

	// RVA: 0x24D8E38 Offset: 0x24D8E38 VA: 0x24D8E38
	private Coroutine StartCoroutineManaged2(IEnumerator enumerator) { }

	// RVA: 0x24D90F4 Offset: 0x24D90F4 VA: 0x24D90F4
	private void StopCoroutineManaged(Coroutine routine) { }

	// RVA: 0x24D8F98 Offset: 0x24D8F98 VA: 0x24D8F98
	private void StopCoroutineFromEnumeratorManaged(IEnumerator routine) { }

	// RVA: 0x24D92CC Offset: 0x24D92CC VA: 0x24D92CC
	internal string GetScriptClassName() { }

	// RVA: 0x24D930C Offset: 0x24D930C VA: 0x24D930C
	public void .ctor() { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAF898 Offset: 0xDAF898 VA: 0xDAF898
