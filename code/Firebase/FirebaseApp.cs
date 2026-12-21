// namespace: Firebase
// kind: class
// source: dump.cs lines 339298-339472

public sealed class FirebaseApp : IDisposable // TypeDefIndex: 5673
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	private bool swigCMemOwn; // 0x20
	internal static readonly object disposeLock; // 0x0
	private string name; // 0x28
	private EventHandler AppDisposed; // 0x30
	private static Dictionary<string, FirebaseApp> nameToProxy; // 0x8
	private static Dictionary<IntPtr, FirebaseApp> cPtrToProxy; // 0x10
	private static bool AppUtilCallbacksInitialized; // 0x18
	private static object AppUtilCallbacksLock; // 0x20
	private static bool PreventOnAllAppsDestroyed; // 0x28
	private static bool crashlyticsInitializationAttempted; // 0x29
	private const int CheckDependenciesNoThread = -1;
	private const int CheckDependenciesPendingThread = -2;
	private static int CheckDependenciesThread; // 0x2C
	private static object CheckDependenciesThreadLock; // 0x30
	private FirebaseAppPlatform appPlatform; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDFC7B8 Offset: 0xDFC7B8 VA: 0xDFC7B8
	private static FirebaseApp.CreateDelegate <>f__am$cache0; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDFC7C8 Offset: 0xDFC7C8 VA: 0xDFC7C8
	private static Func<bool> <>f__am$cache1; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xDFC7D8 Offset: 0xDFC7D8 VA: 0xDFC7D8
	private static Func<DependencyStatus> <>f__am$cache2; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xDFC7E8 Offset: 0xDFC7E8 VA: 0xDFC7E8
	private static Func<Task<DependencyStatus>, Task<DependencyStatus>> <>f__am$cache3; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xDFC7F8 Offset: 0xDFC7F8 VA: 0xDFC7F8
	private static Func<Task, Task<DependencyStatus>> <>f__am$cache4; // 0x58

	// Properties
	public static FirebaseApp DefaultInstance { get; }
	public string Name { get; }
	public static LogLevel LogLevel { get; }
	internal string NameInternal { get; }
	public static string DefaultName { get; }

	// Methods

	// RVA: 0x2822348 Offset: 0x2822348 VA: 0x2822348
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x28223AC Offset: 0x28223AC VA: 0x28223AC
	private static void .cctor() { }

	// RVA: 0x28225C8 Offset: 0x28225C8 VA: 0x28225C8
	internal static HandleRef getCPtr(FirebaseApp obj) { }

	// RVA: 0x2822638 Offset: 0x2822638 VA: 0x2822638 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x28226A0 Offset: 0x28226A0 VA: 0x28226A0 Slot: 4
	public void Dispose() { }

	// RVA: 0x28229A0 Offset: 0x28229A0 VA: 0x28229A0
	internal static void TranslateDllNotFoundException(Action closureToExecute) { }

	// RVA: 0x2822BA8 Offset: 0x2822BA8 VA: 0x2822BA8
	public static FirebaseApp get_DefaultInstance() { }

	// RVA: 0x2822CB8 Offset: 0x2822CB8 VA: 0x2822CB8
	public static FirebaseApp GetInstance(string name) { }

	// RVA: 0x2822E3C Offset: 0x2822E3C VA: 0x2822E3C
	public static FirebaseApp Create() { }

	// RVA: 0x282395C Offset: 0x282395C VA: 0x282395C
	public static FirebaseApp Create(AppOptions options, string name) { }

	// RVA: 0x2823A38 Offset: 0x2823A38 VA: 0x2823A38
	public string get_Name() { }

	// RVA: 0x2823A40 Offset: 0x2823A40 VA: 0x2823A40
	public static LogLevel get_LogLevel() { }

	// RVA: 0x2823A9C Offset: 0x2823A9C VA: 0x2823A9C
	internal void add_AppDisposed(EventHandler value) { }

	// RVA: 0x2823B40 Offset: 0x2823B40 VA: 0x2823B40
	internal void remove_AppDisposed(EventHandler value) { }

	// RVA: 0x2823BE4 Offset: 0x2823BE4 VA: 0x2823BE4
	private void AddReference() { }

	// RVA: 0x2822734 Offset: 0x2822734 VA: 0x2822734
	private void RemoveReference() { }

	// RVA: 0x2823F74 Offset: 0x2823F74 VA: 0x2823F74
	private static void InitializeAppUtilCallbacks() { }

	// RVA: 0x2823DEC Offset: 0x2823DEC VA: 0x2823DEC
	private static void OnAllAppsDestroyed() { }

	// RVA: 0x2824A9C Offset: 0x2824A9C VA: 0x2824A9C
	internal static Uri UrlStringToUri(string urlString) { }

	// RVA: 0x281B430 Offset: 0x281B430 VA: 0x281B430
	internal static string UriToUrlString(Uri uri) { }

	// RVA: 0x2824B88 Offset: 0x2824B88 VA: 0x2824B88
	private static bool InitializeCrashlyticsIfPresent() { }

	// RVA: 0x28230B4 Offset: 0x28230B4 VA: 0x28230B4
	private static FirebaseApp CreateAndTrack(FirebaseApp.CreateDelegate createDelegate, FirebaseApp existingProxy) { }

	// RVA: 0x2825314 Offset: 0x2825314 VA: 0x2825314
	private static void SetCheckDependenciesThread(int threadId) { }

	// RVA: 0x2822F28 Offset: 0x2822F28 VA: 0x2822F28
	private static void ThrowIfCheckDependenciesRunning() { }

	// RVA: 0x2825230 Offset: 0x2825230 VA: 0x2825230
	private static bool IsCheckDependenciesRunning() { }

	// RVA: 0x28254E4 Offset: 0x28254E4 VA: 0x28254E4
	public static Task<DependencyStatus> CheckDependenciesAsync() { }

	// RVA: 0x28256A8 Offset: 0x28256A8 VA: 0x28256A8
	public static Task<DependencyStatus> CheckAndFixDependenciesAsync() { }

	// RVA: 0x28257CC Offset: 0x28257CC VA: 0x28257CC
	private static DependencyStatus CheckDependencies() { }

	// RVA: 0x2825890 Offset: 0x2825890 VA: 0x2825890
	private static DependencyStatus CheckDependenciesInternal() { }

	// RVA: 0x2825A38 Offset: 0x2825A38 VA: 0x2825A38
	public static Task FixDependenciesAsync() { }

	// RVA: 0x2825AFC Offset: 0x2825AFC VA: 0x2825AFC
	private static void ResetDefaultAppCPtr() { }

	// RVA: 0x282519C Offset: 0x282519C VA: 0x282519C
	internal string get_NameInternal() { }

	// RVA: 0x2825C7C Offset: 0x2825C7C VA: 0x2825C7C
	internal static FirebaseApp CreateInternal() { }

	// RVA: 0x2825D34 Offset: 0x2825D34 VA: 0x2825D34
	internal static FirebaseApp CreateInternal(AppOptionsInternal options, string name) { }

	// RVA: 0x2823D34 Offset: 0x2823D34 VA: 0x2823D34
	internal static void ReleaseReferenceInternal(FirebaseApp app) { }

	// RVA: 0x2825108 Offset: 0x2825108 VA: 0x2825108
	internal static void RegisterLibraryInternal(string library, string version) { }

	// RVA: 0x2824E28 Offset: 0x2824E28 VA: 0x2824E28
	internal static void AppSetDefaultConfigPath(string path) { }

	// RVA: 0x2822C34 Offset: 0x2822C34 VA: 0x2822C34
	public static string get_DefaultName() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFD100 Offset: 0xDFD100 VA: 0xDFD100
	// RVA: 0x2825E18 Offset: 0x2825E18 VA: 0x2825E18
	private static FirebaseApp <Create>m__0() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFD110 Offset: 0xDFD110 VA: 0xDFD110
	// RVA: 0x2825E74 Offset: 0x2825E74 VA: 0x2825E74
	private static bool <CreateAndTrack>m__1() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFD120 Offset: 0xDFD120 VA: 0xDFD120
	// RVA: 0x2825ED0 Offset: 0x2825ED0 VA: 0x2825ED0
	private static DependencyStatus <CheckDependenciesAsync>m__2() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFD130 Offset: 0xDFD130 VA: 0xDFD130
	// RVA: 0x2825F68 Offset: 0x2825F68 VA: 0x2825F68
	private static Task<DependencyStatus> <CheckAndFixDependenciesAsync>m__3(Task<DependencyStatus> checkTask) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFD140 Offset: 0xDFD140 VA: 0xDFD140
	// RVA: 0x28260B8 Offset: 0x28260B8 VA: 0x28260B8
	private static Task<DependencyStatus> <CheckAndFixDependenciesAsync>m__4(Task t) { }
}

// Namespace: 
