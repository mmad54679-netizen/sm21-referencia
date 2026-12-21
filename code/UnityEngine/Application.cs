// namespace: UnityEngine
// kind: class
// source: dump.cs lines 264835-265019

public class Application // TypeDefIndex: 3822
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDB23C8 Offset: 0xDB23C8 VA: 0xDB23C8
	[CompilerGeneratedAttribute] // RVA: 0xDB23C8 Offset: 0xDB23C8 VA: 0xDB23C8
	private static Application.LowMemoryCallback lowMemory; // 0x0
	private static Application.LogCallback s_LogCallbackHandler; // 0x8
	private static Application.LogCallback s_LogCallbackHandlerThreaded; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDB2404 Offset: 0xDB2404 VA: 0xDB2404
	[DebuggerBrowsableAttribute] // RVA: 0xDB2404 Offset: 0xDB2404 VA: 0xDB2404
	private static Action<bool> focusChanged; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDB2440 Offset: 0xDB2440 VA: 0xDB2440
	[DebuggerBrowsableAttribute] // RVA: 0xDB2440 Offset: 0xDB2440 VA: 0xDB2440
	private static Action<string> deepLinkActivated; // 0x20
	[DebuggerBrowsableAttribute] // RVA: 0xDB247C Offset: 0xDB247C VA: 0xDB247C
	[CompilerGeneratedAttribute] // RVA: 0xDB247C Offset: 0xDB247C VA: 0xDB247C
	private static Func<bool> wantsToQuit; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDB24B8 Offset: 0xDB24B8 VA: 0xDB24B8
	[DebuggerBrowsableAttribute] // RVA: 0xDB24B8 Offset: 0xDB24B8 VA: 0xDB24B8
	private static Action quitting; // 0x30
	private static Application.LogCallback s_RegisterLogCallbackDeprecated; // 0x38

	// Properties
	public static bool isPlaying { get; }
	public static bool runInBackground { set; }
	public static string dataPath { get; }
	public static string streamingAssetsPath { get; }
	[SecurityCriticalAttribute] // RVA: 0xDBDFC8 Offset: 0xDBDFC8 VA: 0xDBDFC8
	public static string persistentDataPath { get; }
	public static string unityVersion { get; }
	public static string version { get; }
	public static string identifier { get; }
	public static string cloudProjectId { get; }
	public static int targetFrameRate { set; }
	public static ThreadPriority backgroundLoadingPriority { set; }
	public static RuntimePlatform platform { get; }
	public static bool isMobilePlatform { get; }
	public static SystemLanguage systemLanguage { get; }
	public static NetworkReachability internetReachability { get; }
	public static bool isEditor { get; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB4EE0 Offset: 0xDB4EE0 VA: 0xDB4EE0
	// RVA: 0x230642C Offset: 0x230642C VA: 0x230642C
	public static void Quit(int exitCode) { }

	// RVA: 0x230646C Offset: 0x230646C VA: 0x230646C
	public static void Quit() { }

	[FreeFunctionAttribute] // RVA: 0xDB4F18 Offset: 0xDB4F18 VA: 0xDB4F18
	// RVA: 0x23064A8 Offset: 0x23064A8 VA: 0x23064A8
	public static bool get_isPlaying() { }

	[FreeFunctionAttribute] // RVA: 0xDB4F50 Offset: 0xDB4F50 VA: 0xDB4F50
	// RVA: 0x23064DC Offset: 0x23064DC VA: 0x23064DC
	public static void set_runInBackground(bool value) { }

	[FreeFunctionAttribute] // RVA: 0xDB4F88 Offset: 0xDB4F88 VA: 0xDB4F88
	// RVA: 0x230651C Offset: 0x230651C VA: 0x230651C
	public static string get_dataPath() { }

	[FreeFunctionAttribute] // RVA: 0xDB4FC0 Offset: 0xDB4FC0 VA: 0xDB4FC0
	// RVA: 0x2306550 Offset: 0x2306550 VA: 0x2306550
	public static string get_streamingAssetsPath() { }

	[FreeFunctionAttribute] // RVA: 0xDB5004 Offset: 0xDB5004 VA: 0xDB5004
	// RVA: 0x2306584 Offset: 0x2306584 VA: 0x2306584
	public static string get_persistentDataPath() { }

	[FreeFunctionAttribute] // RVA: 0xDB503C Offset: 0xDB503C VA: 0xDB503C
	// RVA: 0x23065B8 Offset: 0x23065B8 VA: 0x23065B8
	public static string get_unityVersion() { }

	[FreeFunctionAttribute] // RVA: 0xDB5080 Offset: 0xDB5080 VA: 0xDB5080
	// RVA: 0x23065EC Offset: 0x23065EC VA: 0x23065EC
	public static string get_version() { }

	[FreeFunctionAttribute] // RVA: 0xDB50B8 Offset: 0xDB50B8 VA: 0xDB50B8
	// RVA: 0x2306620 Offset: 0x2306620 VA: 0x2306620
	public static string get_identifier() { }

	[FreeFunctionAttribute] // RVA: 0xDB50F0 Offset: 0xDB50F0 VA: 0xDB50F0
	// RVA: 0x2306654 Offset: 0x2306654 VA: 0x2306654
	public static string get_cloudProjectId() { }

	[FreeFunctionAttribute] // RVA: 0xDB5128 Offset: 0xDB5128 VA: 0xDB5128
	// RVA: 0x2306688 Offset: 0x2306688 VA: 0x2306688
	public static bool RequestAdvertisingIdentifierAsync(Application.AdvertisingIdentifierCallback delegateMethod) { }

	[FreeFunctionAttribute] // RVA: 0xDB5160 Offset: 0xDB5160 VA: 0xDB5160
	// RVA: 0x23066C8 Offset: 0x23066C8 VA: 0x23066C8
	public static void OpenURL(string url) { }

	[FreeFunctionAttribute] // RVA: 0xDB5198 Offset: 0xDB5198 VA: 0xDB5198
	// RVA: 0x2306708 Offset: 0x2306708 VA: 0x2306708
	public static void set_targetFrameRate(int value) { }

	[FreeFunctionAttribute] // RVA: 0xDB51D0 Offset: 0xDB51D0 VA: 0xDB51D0
	// RVA: 0x2306748 Offset: 0x2306748 VA: 0x2306748
	private static void SetLogCallbackDefined(bool defined) { }

	[FreeFunctionAttribute] // RVA: 0xDB5208 Offset: 0xDB5208 VA: 0xDB5208
	// RVA: 0x2306788 Offset: 0x2306788 VA: 0x2306788
	public static StackTraceLogType GetStackTraceLogType(LogType logType) { }

	[FreeFunctionAttribute] // RVA: 0xDB5240 Offset: 0xDB5240 VA: 0xDB5240
	// RVA: 0x23067C8 Offset: 0x23067C8 VA: 0x23067C8
	public static void set_backgroundLoadingPriority(ThreadPriority value) { }

	[FreeFunctionAttribute] // RVA: 0xDB5278 Offset: 0xDB5278 VA: 0xDB5278
	// RVA: 0x2306808 Offset: 0x2306808 VA: 0x2306808
	public static RuntimePlatform get_platform() { }

	// RVA: 0x230683C Offset: 0x230683C VA: 0x230683C
	public static bool get_isMobilePlatform() { }

	[FreeFunctionAttribute] // RVA: 0xDB52BC Offset: 0xDB52BC VA: 0xDB52BC
	// RVA: 0x23068B4 Offset: 0x23068B4 VA: 0x23068B4
	public static SystemLanguage get_systemLanguage() { }

	[FreeFunctionAttribute] // RVA: 0xDB52F4 Offset: 0xDB52F4 VA: 0xDB52F4
	// RVA: 0x23068E8 Offset: 0x23068E8 VA: 0x23068E8
	public static NetworkReachability get_internetReachability() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB532C Offset: 0xDB532C VA: 0xDB532C
	// RVA: 0x230691C Offset: 0x230691C VA: 0x230691C
	internal static void CallLowMemory() { }

	// RVA: 0x2306B88 Offset: 0x2306B88 VA: 0x2306B88
	public static void add_logMessageReceived(Application.LogCallback value) { }

	// RVA: 0x2306C38 Offset: 0x2306C38 VA: 0x2306C38
	public static void remove_logMessageReceived(Application.LogCallback value) { }

	// RVA: 0x2306CC4 Offset: 0x2306CC4 VA: 0x2306CC4
	public static void add_logMessageReceivedThreaded(Application.LogCallback value) { }

	// RVA: 0x2306D74 Offset: 0x2306D74 VA: 0x2306D74
	public static void remove_logMessageReceivedThreaded(Application.LogCallback value) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB533C Offset: 0xDB533C VA: 0xDB533C
	// RVA: 0x2306E00 Offset: 0x2306E00 VA: 0x2306E00
	private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB534C Offset: 0xDB534C VA: 0xDB534C
	// RVA: 0x23072D0 Offset: 0x23072D0 VA: 0x23072D0
	private static bool Internal_ApplicationWantsToQuit() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB535C Offset: 0xDB535C VA: 0xDB535C
	// RVA: 0x2307588 Offset: 0x2307588 VA: 0x2307588
	private static void Internal_ApplicationQuit() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB536C Offset: 0xDB536C VA: 0xDB536C
	// RVA: 0x23075EC Offset: 0x23075EC VA: 0x23075EC
	internal static void InvokeOnBeforeRender() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB537C Offset: 0xDB537C VA: 0xDB537C
	// RVA: 0x23077D0 Offset: 0x23077D0 VA: 0x23077D0
	internal static void InvokeFocusChanged(bool focus) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB538C Offset: 0xDB538C VA: 0xDB538C
	// RVA: 0x2307844 Offset: 0x2307844 VA: 0x2307844
	internal static void InvokeDeepLinkActivated(string url) { }

	[ObsoleteAttribute] // RVA: 0xDB539C Offset: 0xDB539C VA: 0xDB539C
	// RVA: 0x23078B8 Offset: 0x23078B8 VA: 0x23078B8
	public static void RegisterLogCallback(Application.LogCallback handler) { }

	// RVA: 0x23078C0 Offset: 0x23078C0 VA: 0x23078C0
	private static void RegisterLogCallback(Application.LogCallback handler, bool threaded) { }

	[ObsoleteAttribute] // RVA: 0xDB53D4 Offset: 0xDB53D4 VA: 0xDB53D4
	// RVA: 0x2307994 Offset: 0x2307994 VA: 0x2307994
	public static void LoadLevel(string name) { }

	[ObsoleteAttribute] // RVA: 0xDB540C Offset: 0xDB540C VA: 0xDB540C
	// RVA: 0x2307A00 Offset: 0x2307A00 VA: 0x2307A00
	public static void LoadLevelAdditive(string name) { }

	// RVA: 0x2307A6C Offset: 0x2307A6C VA: 0x2307A6C
	public static bool get_isEditor() { }
}

// Namespace: 
