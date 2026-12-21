// namespace: UnityEngine.SceneManagement
// kind: class
// source: dump.cs lines 277495-277626

public class SceneManager // TypeDefIndex: 4084
{
	// Fields
	internal static bool s_AllowLoadScene; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDB3B40 Offset: 0xDB3B40 VA: 0xDB3B40
	[DebuggerBrowsableAttribute] // RVA: 0xDB3B40 Offset: 0xDB3B40 VA: 0xDB3B40
	private static UnityAction<Scene, LoadSceneMode> sceneLoaded; // 0x8
	[DebuggerBrowsableAttribute] // RVA: 0xDB3B7C Offset: 0xDB3B7C VA: 0xDB3B7C
	[CompilerGeneratedAttribute] // RVA: 0xDB3B7C Offset: 0xDB3B7C VA: 0xDB3B7C
	private static UnityAction<Scene> sceneUnloaded; // 0x10
	[DebuggerBrowsableAttribute] // RVA: 0xDB3BB8 Offset: 0xDB3BB8 VA: 0xDB3BB8
	[CompilerGeneratedAttribute] // RVA: 0xDB3BB8 Offset: 0xDB3BB8 VA: 0xDB3BB8
	private static UnityAction<Scene, Scene> activeSceneChanged; // 0x18

	// Properties
	public static int sceneCount { get; }
	public static int sceneCountInBuildSettings { get; }

	// Methods

	[StaticAccessorAttribute] // RVA: 0xDBA790 Offset: 0xDBA790 VA: 0xDBA790
	[NativeMethodAttribute] // RVA: 0xDBA790 Offset: 0xDBA790 VA: 0xDBA790
	[NativeHeaderAttribute] // RVA: 0xDBA790 Offset: 0xDBA790 VA: 0xDBA790
	// RVA: 0x2301680 Offset: 0x2301680 VA: 0x2301680
	public static int get_sceneCount() { }

	[StaticAccessorAttribute] // RVA: 0xDBA818 Offset: 0xDBA818 VA: 0xDBA818
	[NativeMethodAttribute] // RVA: 0xDBA818 Offset: 0xDBA818 VA: 0xDBA818
	// RVA: 0x23016B4 Offset: 0x23016B4 VA: 0x23016B4
	public static int get_sceneCountInBuildSettings() { }

	[StaticAccessorAttribute] // RVA: 0xDBA87C Offset: 0xDBA87C VA: 0xDBA87C
	// RVA: 0x23016E8 Offset: 0x23016E8 VA: 0x23016E8
	public static Scene GetActiveScene() { }

	[NativeThrowsAttribute] // RVA: 0xDBA8B8 Offset: 0xDBA8B8 VA: 0xDBA8B8
	[StaticAccessorAttribute] // RVA: 0xDBA8B8 Offset: 0xDBA8B8 VA: 0xDBA8B8
	// RVA: 0x23017B4 Offset: 0x23017B4 VA: 0x23017B4
	public static bool SetActiveScene(Scene scene) { }

	[StaticAccessorAttribute] // RVA: 0xDBA908 Offset: 0xDBA908 VA: 0xDBA908
	// RVA: 0x2301880 Offset: 0x2301880 VA: 0x2301880
	public static Scene GetSceneByName(string name) { }

	[NativeThrowsAttribute] // RVA: 0xDBA944 Offset: 0xDBA944 VA: 0xDBA944
	[StaticAccessorAttribute] // RVA: 0xDBA944 Offset: 0xDBA944 VA: 0xDBA944
	// RVA: 0x230196C Offset: 0x230196C VA: 0x230196C
	public static Scene GetSceneAt(int index) { }

	// RVA: 0x2301A58 Offset: 0x2301A58 VA: 0x2301A58
	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	// RVA: 0x2301B90 Offset: 0x2301B90 VA: 0x2301B90
	private static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBA994 Offset: 0xDBA994 VA: 0xDBA994
	// RVA: 0x2301CE0 Offset: 0x2301CE0 VA: 0x2301CE0
	public static void add_sceneUnloaded(UnityAction<Scene> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBA9A4 Offset: 0xDBA9A4 VA: 0xDBA9A4
	// RVA: 0x2301DD0 Offset: 0x2301DD0 VA: 0x2301DD0
	public static void remove_sceneUnloaded(UnityAction<Scene> value) { }

	// RVA: 0x2301EC0 Offset: 0x2301EC0 VA: 0x2301EC0
	public static void LoadScene(string sceneName, LoadSceneMode mode) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDBA9B4 Offset: 0xDBA9B4 VA: 0xDBA9B4
	// RVA: 0x2301FE8 Offset: 0x2301FE8 VA: 0x2301FE8
	public static void LoadScene(string sceneName) { }

	// RVA: 0x2301F38 Offset: 0x2301F38 VA: 0x2301F38
	public static Scene LoadScene(string sceneName, LoadSceneParameters parameters) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDBA9C4 Offset: 0xDBA9C4 VA: 0xDBA9C4
	// RVA: 0x2302050 Offset: 0x2302050 VA: 0x2302050
	public static void LoadScene(int sceneBuildIndex) { }

	// RVA: 0x23020B8 Offset: 0x23020B8 VA: 0x23020B8
	public static Scene LoadScene(int sceneBuildIndex, LoadSceneParameters parameters) { }

	// RVA: 0x2302168 Offset: 0x2302168 VA: 0x2302168
	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneMode mode) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDBA9D4 Offset: 0xDBA9D4 VA: 0xDBA9D4
	// RVA: 0x230225C Offset: 0x230225C VA: 0x230225C
	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex) { }

	// RVA: 0x23021E0 Offset: 0x23021E0 VA: 0x23021E0
	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneParameters parameters) { }

	// RVA: 0x23022C4 Offset: 0x23022C4 VA: 0x23022C4
	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode mode) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDBA9E4 Offset: 0xDBA9E4 VA: 0xDBA9E4
	// RVA: 0x23023B8 Offset: 0x23023B8 VA: 0x23023B8
	public static AsyncOperation LoadSceneAsync(string sceneName) { }

	// RVA: 0x230233C Offset: 0x230233C VA: 0x230233C
	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters) { }

	// RVA: 0x2302420 Offset: 0x2302420 VA: 0x2302420
	public static AsyncOperation UnloadSceneAsync(string sceneName) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA9F4 Offset: 0xDBA9F4 VA: 0xDBA9F4
	// RVA: 0x23024A4 Offset: 0x23024A4 VA: 0x23024A4
	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBAA04 Offset: 0xDBAA04 VA: 0xDBAA04
	// RVA: 0x2302570 Offset: 0x2302570 VA: 0x2302570
	private static void Internal_SceneUnloaded(Scene scene) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBAA14 Offset: 0xDBAA14 VA: 0xDBAA14
	// RVA: 0x2302628 Offset: 0x2302628 VA: 0x2302628
	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene) { }

	// RVA: 0x23026F4 Offset: 0x23026F4 VA: 0x23026F4
	private static void .cctor() { }

	// RVA: 0x2301774 Offset: 0x2301774 VA: 0x2301774
	private static void GetActiveScene_Injected(out Scene ret) { }

	// RVA: 0x2301840 Offset: 0x2301840 VA: 0x2301840
	private static bool SetActiveScene_Injected(ref Scene scene) { }

	// RVA: 0x230191C Offset: 0x230191C VA: 0x230191C
	private static void GetSceneByName_Injected(string name, out Scene ret) { }

	// RVA: 0x2301A08 Offset: 0x2301A08 VA: 0x2301A08
	private static void GetSceneAt_Injected(int index, out Scene ret) { }
}

// Namespace: UnityEngine.SceneManagement
