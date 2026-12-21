// namespace: DigitalRuby.Threading
// kind: class
// source: dump.cs lines 555346-555418

public class EZThread : MonoBehaviour // TypeDefIndex: 11006
{
	// Fields
	private static GameObject singletonObject; // 0x0
	private static EZThread singleton; // 0x8
	private readonly List<KeyValuePair<Action, float>> mainThreadActions; // 0x18
	private readonly Queue<KeyValuePair<object, Action<object>>> mainThreadCompletions; // 0x20
	private readonly List<EZThread.EZThreadRunner> threads; // 0x28

	// Properties
	public EZThread Instance { get; }

	// Methods

	// RVA: 0x16B5FB8 Offset: 0x16B5FB8 VA: 0x16B5FB8
	private static void EnsureCreated() { }

	// RVA: 0x16B6144 Offset: 0x16B6144 VA: 0x16B6144
	private static void InternalExecute(Func<object> a, Action<object> completion) { }

	// RVA: 0x16B61F4 Offset: 0x16B61F4 VA: 0x16B61F4
	private void RunMainThreadActions() { }

	// RVA: 0x16B6544 Offset: 0x16B6544 VA: 0x16B6544
	private void NotifyThreads() { }

	// RVA: 0x16B66B0 Offset: 0x16B66B0 VA: 0x16B66B0
	private void Start() { }

	// RVA: 0x16B674C Offset: 0x16B674C VA: 0x16B674C
	private void SceneManagerSceneUnloaded(Scene arg0) { }

	// RVA: 0x16B6A74 Offset: 0x16B6A74 VA: 0x16B6A74
	private void Update() { }

	// RVA: 0x16B6A98 Offset: 0x16B6A98 VA: 0x16B6A98
	private void OnDestroy() { }

	// RVA: 0x16B6A9C Offset: 0x16B6A9C VA: 0x16B6A9C
	private void OnApplicationQuit() { }

	// RVA: 0x16B6750 Offset: 0x16B6750 VA: 0x16B6750
	public void Reset() { }

	// RVA: 0x16B6AA8 Offset: 0x16B6AA8 VA: 0x16B6AA8
	public static void ExecuteInBackground(Action action) { }

	// RVA: 0x16B6B58 Offset: 0x16B6B58 VA: 0x16B6B58
	public static void ExecuteInBackground(Func<object> action, Action<object> completion) { }

	// RVA: 0x16B6B84 Offset: 0x16B6B84 VA: 0x16B6B84
	public static void ExecuteOnMainThread(Action action) { }

	// RVA: 0x16B6CB4 Offset: 0x16B6CB4 VA: 0x16B6CB4
	public static void ExecuteOnMainThread(Action action, float delaySeconds) { }

	// RVA: 0x16B6DF0 Offset: 0x16B6DF0 VA: 0x16B6DF0
	public static EZThread.EZThreadRunner BeginThread(Action action) { }

	// RVA: 0x16B6DF8 Offset: 0x16B6DF8 VA: 0x16B6DF8
	public static EZThread.EZThreadRunner BeginThread(Action action, bool synchronizeWithUpdate) { }

	// RVA: 0x16B7008 Offset: 0x16B7008 VA: 0x16B7008
	public static void EndThread(EZThread.EZThreadRunner thread) { }

	// RVA: 0x16B7110 Offset: 0x16B7110 VA: 0x16B7110
	public EZThread get_Instance() { }

	// RVA: 0x16B7160 Offset: 0x16B7160 VA: 0x16B7160
	public void .ctor() { }
}

// Namespace: 
