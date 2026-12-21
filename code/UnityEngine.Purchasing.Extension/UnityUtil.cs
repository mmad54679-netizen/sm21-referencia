// namespace: UnityEngine.Purchasing.Extension
// kind: class
// source: dump.cs lines 401623-401776

internal class UnityUtil : MonoBehaviour, IUtil // TypeDefIndex: 7364
{
	// Fields
	private static List<Action> s_Callbacks; // 0x0
	private static bool s_CallbacksPending; // 0x8
	private static List<RuntimePlatform> s_PcControlledPlatforms; // 0x10
	private List<Action<bool>> pauseListeners; // 0x18

	// Properties
	public DateTime currentTime { get; }
	public string persistentDataPath { get; }
	public string deviceUniqueIdentifier { get; }
	public string unityVersion { get; }
	public string cloudProjectId { get; }
	public string userId { get; }
	public string gameVersion { get; }
	public ulong sessionId { get; }
	public RuntimePlatform platform { get; }
	public bool isEditor { get; }
	public string deviceModel { get; }
	public string deviceName { get; }
	public DeviceType deviceType { get; }
	public string operatingSystem { get; }
	public int screenWidth { get; }
	public int screenHeight { get; }
	public float screenDpi { get; }
	public string screenOrientation { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 21
	public T[] GetAnyComponentsOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5C738 Offset: 0x1F5C738 VA: 0x1F5C738
	|-UnityUtil.GetAnyComponentsOfType<object>
	*/

	// RVA: 0x1B9C4B8 Offset: 0x1B9C4B8 VA: 0x1B9C4B8 Slot: 22
	public DateTime get_currentTime() { }

	// RVA: 0x1B9C518 Offset: 0x1B9C518 VA: 0x1B9C518 Slot: 5
	public string get_persistentDataPath() { }

	// RVA: 0x1B9C520 Offset: 0x1B9C520 VA: 0x1B9C520 Slot: 23
	public string get_deviceUniqueIdentifier() { }

	// RVA: 0x1B9C528 Offset: 0x1B9C528 VA: 0x1B9C528 Slot: 7
	public string get_unityVersion() { }

	// RVA: 0x1B9C530 Offset: 0x1B9C530 VA: 0x1B9C530 Slot: 6
	public string get_cloudProjectId() { }

	// RVA: 0x1B9C538 Offset: 0x1B9C538 VA: 0x1B9C538 Slot: 8
	public string get_userId() { }

	// RVA: 0x1B9C598 Offset: 0x1B9C598 VA: 0x1B9C598 Slot: 9
	public string get_gameVersion() { }

	// RVA: 0x1B9C5A0 Offset: 0x1B9C5A0 VA: 0x1B9C5A0 Slot: 10
	public ulong get_sessionId() { }

	// RVA: 0x1B9C600 Offset: 0x1B9C600 VA: 0x1B9C600 Slot: 4
	public RuntimePlatform get_platform() { }

	// RVA: 0x1B9C608 Offset: 0x1B9C608 VA: 0x1B9C608 Slot: 24
	public bool get_isEditor() { }

	// RVA: 0x1B9C610 Offset: 0x1B9C610 VA: 0x1B9C610 Slot: 25
	public string get_deviceModel() { }

	// RVA: 0x1B9C618 Offset: 0x1B9C618 VA: 0x1B9C618 Slot: 26
	public string get_deviceName() { }

	// RVA: 0x1B9C620 Offset: 0x1B9C620 VA: 0x1B9C620 Slot: 27
	public DeviceType get_deviceType() { }

	// RVA: 0x1B9C628 Offset: 0x1B9C628 VA: 0x1B9C628 Slot: 11
	public string get_operatingSystem() { }

	// RVA: 0x1B9C630 Offset: 0x1B9C630 VA: 0x1B9C630 Slot: 12
	public int get_screenWidth() { }

	// RVA: 0x1B9C638 Offset: 0x1B9C638 VA: 0x1B9C638 Slot: 13
	public int get_screenHeight() { }

	// RVA: 0x1B9C640 Offset: 0x1B9C640 VA: 0x1B9C640 Slot: 14
	public float get_screenDpi() { }

	// RVA: 0x1B9C648 Offset: 0x1B9C648 VA: 0x1B9C648 Slot: 15
	public string get_screenOrientation() { }

	// RVA: 0x1B9C6D8 Offset: 0x1B9C6D8 VA: 0x1B9C6D8 Slot: 16
	private object Uniject.IUtil.InitiateCoroutine(IEnumerator start) { }

	// RVA: 0x1B9C6E0 Offset: 0x1B9C6E0 VA: 0x1B9C6E0 Slot: 17
	private void Uniject.IUtil.InitiateCoroutine(IEnumerator start, int delay) { }

	// RVA: 0x1B9C768 Offset: 0x1B9C768 VA: 0x1B9C768 Slot: 18
	public void RunOnMainThread(Action runnable) { }

	// RVA: 0x1B9C890 Offset: 0x1B9C890 VA: 0x1B9C890 Slot: 28
	public object GetWaitForSeconds(int seconds) { }

	// RVA: 0x1B9C8F4 Offset: 0x1B9C8F4 VA: 0x1B9C8F4
	private void Start() { }

	// RVA: -1 Offset: -1
	public static T FindInstanceOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724BEC Offset: 0x1724BEC VA: 0x1724BEC
	|-UnityUtil.FindInstanceOfType<object>
	*/

	// RVA: -1 Offset: -1
	public static T LoadResourceInstanceOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1724CD4 Offset: 0x1724CD4 VA: 0x1724CD4
	|-UnityUtil.LoadResourceInstanceOfType<object>
	*/

	// RVA: 0x1B9C970 Offset: 0x1B9C970 VA: 0x1B9C970
	public static bool PcPlatform() { }

	// RVA: 0x1B9C9FC Offset: 0x1B9C9FC VA: 0x1B9C9FC
	public static void DebugLog(string message, object[] args) { }

	[IteratorStateMachineAttribute] // RVA: 0xE25334 Offset: 0xE25334 VA: 0xE25334
	// RVA: 0x1B9C6E4 Offset: 0x1B9C6E4 VA: 0x1B9C6E4
	private IEnumerator DelayedCoroutine(IEnumerator coroutine, int delay) { }

	// RVA: 0x1B9CB9C Offset: 0x1B9CB9C VA: 0x1B9CB9C
	private void Update() { }

	// RVA: 0x1B9CE2C Offset: 0x1B9CE2C VA: 0x1B9CE2C Slot: 19
	public void AddPauseListener(Action<bool> runnable) { }

	// RVA: 0x1B9CE94 Offset: 0x1B9CE94 VA: 0x1B9CE94
	public void OnApplicationPause(bool paused) { }

	// RVA: 0x1B9CFA8 Offset: 0x1B9CFA8 VA: 0x1B9CFA8 Slot: 20
	public bool IsClassOrSubclass(Type potentialBase, Type potentialDescendant) { }

	// RVA: 0x1B9D058 Offset: 0x1B9D058 VA: 0x1B9D058
	public void .ctor() { }

	// RVA: 0x1B9D0C8 Offset: 0x1B9D0C8 VA: 0x1B9D0C8
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24924 Offset: 0xE24924 VA: 0xE24924
