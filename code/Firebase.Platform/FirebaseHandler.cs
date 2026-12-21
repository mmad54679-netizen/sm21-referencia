// namespace: Firebase.Platform
// kind: class
// source: dump.cs lines 318288-318413

internal sealed class FirebaseHandler // TypeDefIndex: 5253
{
	// Fields
	private static FirebaseMonoBehaviour firebaseMonoBehaviour; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF7C18 Offset: 0xDF7C18 VA: 0xDF7C18
	[DebuggerBrowsableAttribute] // RVA: 0xDF7C18 Offset: 0xDF7C18 VA: 0xDF7C18
	private static IFirebaseAppUtils <AppUtils>k__BackingField; // 0x8
	private static int tickCount; // 0x10
	[DebuggerBrowsableAttribute] // RVA: 0xDF7C54 Offset: 0xDF7C54 VA: 0xDF7C54
	[CompilerGeneratedAttribute] // RVA: 0xDF7C54 Offset: 0xDF7C54 VA: 0xDF7C54
	private static Dispatcher <ThreadDispatcher>k__BackingField; // 0x18
	[DebuggerBrowsableAttribute] // RVA: 0xDF7C90 Offset: 0xDF7C90 VA: 0xDF7C90
	[CompilerGeneratedAttribute] // RVA: 0xDF7C90 Offset: 0xDF7C90 VA: 0xDF7C90
	private bool <IsPlayMode>k__BackingField; // 0x10
	private static FirebaseHandler firebaseHandler; // 0x20
	private EventHandler<EventArgs> Updated; // 0x18
	internal Action UpdatedEventWrapper; // 0x20
	private EventHandler<FirebaseHandler.ApplicationFocusChangedEventArgs> ApplicationFocusChanged; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDF7CCC Offset: 0xDF7CCC VA: 0xDF7CCC
	private static Func<bool> <>f__am$cache0; // 0x28

	// Properties
	public static IFirebaseAppUtils AppUtils { get; set; }
	public static int TickCount { get; }
	private static Dispatcher ThreadDispatcher { get; set; }
	public bool IsPlayMode { get; set; }
	internal static FirebaseHandler DefaultInstance { get; }

	// Methods

	// RVA: 0x2B7E104 Offset: 0x2B7E104 VA: 0x2B7E104
	private static void .cctor() { }

	// RVA: 0x2B7E1F8 Offset: 0x2B7E1F8 VA: 0x2B7E1F8
	private void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7EC0 Offset: 0xDF7EC0 VA: 0xDF7EC0
	// RVA: 0x2B7E25C Offset: 0x2B7E25C VA: 0x2B7E25C
	public static IFirebaseAppUtils get_AppUtils() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7ED0 Offset: 0xDF7ED0 VA: 0xDF7ED0
	// RVA: 0x2B7E2C4 Offset: 0x2B7E2C4 VA: 0x2B7E2C4
	private static void set_AppUtils(IFirebaseAppUtils value) { }

	// RVA: 0x2B7E330 Offset: 0x2B7E330 VA: 0x2B7E330
	public static int get_TickCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7EE0 Offset: 0xDF7EE0 VA: 0xDF7EE0
	// RVA: 0x2B7E398 Offset: 0x2B7E398 VA: 0x2B7E398
	private static Dispatcher get_ThreadDispatcher() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7EF0 Offset: 0xDF7EF0 VA: 0xDF7EF0
	// RVA: 0x2B7E400 Offset: 0x2B7E400 VA: 0x2B7E400
	private static void set_ThreadDispatcher(Dispatcher value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7F00 Offset: 0xDF7F00 VA: 0xDF7F00
	// RVA: 0x2B7E46C Offset: 0x2B7E46C VA: 0x2B7E46C
	public bool get_IsPlayMode() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7F10 Offset: 0xDF7F10 VA: 0xDF7F10
	// RVA: 0x2B7E474 Offset: 0x2B7E474 VA: 0x2B7E474
	public void set_IsPlayMode(bool value) { }

	// RVA: 0x2B7DE50 Offset: 0x2B7DE50 VA: 0x2B7DE50
	internal void StartMonoBehaviour() { }

	// RVA: 0x2B7DFAC Offset: 0x2B7DFAC VA: 0x2B7DFAC
	internal void StopMonoBehaviour() { }

	// RVA: -1 Offset: -1
	public static TResult RunOnMainThread<TResult>(Func<TResult> f) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F416F4 Offset: 0x1F416F4 VA: 0x1F416F4
	|-FirebaseHandler.RunOnMainThread<bool>
	|
	|-RVA: 0x1F41840 Offset: 0x1F41840 VA: 0x1F41840
	|-FirebaseHandler.RunOnMainThread<object>
	|-FirebaseHandler.RunOnMainThread<string>
	*/

	// RVA: -1 Offset: -1
	public static Task<TResult> RunOnMainThreadAsync<TResult>(Func<TResult> f) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1922138 Offset: 0x1922138 VA: 0x1922138
	|-FirebaseHandler.RunOnMainThreadAsync<bool>
	|
	|-RVA: 0x1922280 Offset: 0x1922280 VA: 0x1922280
	|-FirebaseHandler.RunOnMainThreadAsync<object>
	*/

	// RVA: 0x2B7E52C Offset: 0x2B7E52C VA: 0x2B7E52C
	internal void add_ApplicationFocusChanged(EventHandler<FirebaseHandler.ApplicationFocusChangedEventArgs> value) { }

	// RVA: 0x2B7E5D0 Offset: 0x2B7E5D0 VA: 0x2B7E5D0
	internal void remove_ApplicationFocusChanged(EventHandler<FirebaseHandler.ApplicationFocusChangedEventArgs> value) { }

	// RVA: 0x2B7E674 Offset: 0x2B7E674 VA: 0x2B7E674
	internal static FirebaseHandler get_DefaultInstance() { }

	// RVA: 0x2B7E6DC Offset: 0x2B7E6DC VA: 0x2B7E6DC
	internal static void CreatePartialOnMainThread(IFirebaseAppUtils appUtils) { }

	// RVA: 0x2B7E7EC Offset: 0x2B7E7EC VA: 0x2B7E7EC
	internal static void Create(IFirebaseAppUtils appUtils) { }

	// RVA: 0x2B7D72C Offset: 0x2B7D72C VA: 0x2B7D72C
	internal void Update() { }

	// RVA: 0x2B7EA1C Offset: 0x2B7EA1C VA: 0x2B7EA1C
	internal void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x2B7EB28 Offset: 0x2B7EB28 VA: 0x2B7EB28
	internal static void OnMonoBehaviourDestroyed(FirebaseMonoBehaviour behaviour) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7F20 Offset: 0xDF7F20 VA: 0xDF7F20
	// RVA: 0x2B7EBF8 Offset: 0x2B7EBF8 VA: 0x2B7EBF8
	private static bool <StopMonoBehaviour>m__0() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7F30 Offset: 0xDF7F30 VA: 0xDF7F30
	// RVA: 0x2B7ED90 Offset: 0x2B7ED90 VA: 0x2B7ED90
	private void <Update>m__1() { }
}

// Namespace: 
