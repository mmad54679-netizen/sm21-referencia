// namespace: UnityEngine.SceneManagement
// kind: class
// source: dump.cs lines 277476-277494

internal static class SceneManagerAPIInternal // TypeDefIndex: 4083
{
	// Methods

	[NativeThrowsAttribute] // RVA: 0xDBA770 Offset: 0xDBA770 VA: 0xDBA770
	// RVA: 0x2301B24 Offset: 0x2301B24 VA: 0x2301B24
	public static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	[NativeThrowsAttribute] // RVA: 0xDBA780 Offset: 0xDBA780 VA: 0xDBA780
	// RVA: 0x2301C70 Offset: 0x2301C70 VA: 0x2301C70
	public static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

	// RVA: 0x2302748 Offset: 0x2302748 VA: 0x2302748
	private static AsyncOperation LoadSceneAsyncNameIndexInternal_Injected(string sceneName, int sceneBuildIndex, ref LoadSceneParameters parameters, bool mustCompleteNextFrame) { }
}

// Namespace: UnityEngine.SceneManagement
[NativeHeaderAttribute] // RVA: 0xDB0584 Offset: 0xDB0584 VA: 0xDB0584
[RequiredByNativeCodeAttribute] // RVA: 0xDB0584 Offset: 0xDB0584 VA: 0xDB0584
