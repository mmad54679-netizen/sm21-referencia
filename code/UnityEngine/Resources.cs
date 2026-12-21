// namespace: UnityEngine
// kind: class
// source: dump.cs lines 271888-271986

public sealed class Resources // TypeDefIndex: 3961
{
	// Methods

	// RVA: -1 Offset: -1
	internal static T[] ConvertObjects<T>(Object[] rawObjects) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5C9BC Offset: 0x1F5C9BC VA: 0x1F5C9BC
	|-Resources.ConvertObjects<object>
	*/

	// RVA: 0x2301108 Offset: 0x2301108 VA: 0x2301108
	public static Object Load(string path) { }

	// RVA: -1 Offset: -1
	public static T Load<T>(string path) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x172593C Offset: 0x172593C VA: 0x172593C
	|-Resources.Load<IronSourceMediationSettings>
	|-Resources.Load<TMP_ColorGradient>
	|-Resources.Load<TMP_FontAsset>
	|-Resources.Load<TMP_Settings>
	|-Resources.Load<TMP_SpriteAsset>
	|-Resources.Load<TMP_StyleSheet>
	|-Resources.Load<AudioClip>
	|-Resources.Load<GameObject>
	|-Resources.Load<Material>
	|-Resources.Load<Sprite>
	|-Resources.Load<TextAsset>
	|-Resources.Load<Texture2D>
	|-Resources.Load<Transform>
	|-Resources.Load<object>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB8570 Offset: 0xDB8570 VA: 0xDB8570
	[TypeInferenceRuleAttribute] // RVA: 0xDB8570 Offset: 0xDB8570 VA: 0xDB8570
	[NativeThrowsAttribute] // RVA: 0xDB8570 Offset: 0xDB8570 VA: 0xDB8570
	// RVA: 0x23011B4 Offset: 0x23011B4 VA: 0x23011B4
	public static Object Load(string path, Type systemTypeInstance) { }

	// RVA: -1 Offset: -1
	public static ResourceRequest LoadAsync<T>(string path) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D9B0 Offset: 0x1F5D9B0 VA: 0x1F5D9B0
	|-Resources.LoadAsync<object>
	|-Resources.LoadAsync<GameObject>
	*/

	// RVA: 0x2301204 Offset: 0x2301204 VA: 0x2301204
	public static ResourceRequest LoadAsync(string path, Type type) { }

	[FreeFunctionAttribute] // RVA: 0xDB85D0 Offset: 0xDB85D0 VA: 0xDB85D0
	// RVA: 0x2301264 Offset: 0x2301264 VA: 0x2301264
	internal static ResourceRequest LoadAsyncInternal(string path, Type type) { }

	[NativeThrowsAttribute] // RVA: 0xDB8608 Offset: 0xDB8608 VA: 0xDB8608
	[FreeFunctionAttribute] // RVA: 0xDB8608 Offset: 0xDB8608 VA: 0xDB8608
	// RVA: 0x23012B4 Offset: 0x23012B4 VA: 0x23012B4
	public static Object[] LoadAll(string path, Type systemTypeInstance) { }

	// RVA: -1 Offset: -1
	public static T[] LoadAll<T>(string path) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5CAC4 Offset: 0x1F5CAC4 VA: 0x1F5CAC4
	|-Resources.LoadAll<Sprite>
	|-Resources.LoadAll<object>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB8654 Offset: 0xDB8654 VA: 0xDB8654
	[TypeInferenceRuleAttribute] // RVA: 0xDB8654 Offset: 0xDB8654 VA: 0xDB8654
	// RVA: 0x2301304 Offset: 0x2301304 VA: 0x2301304
	public static Object GetBuiltinResource(Type type, string path) { }

	// RVA: -1 Offset: -1
	public static T GetBuiltinResource<T>(string path) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1725870 Offset: 0x1725870 VA: 0x1725870
	|-Resources.GetBuiltinResource<Font>
	|-Resources.GetBuiltinResource<object>
	*/

	[FreeFunctionAttribute] // RVA: 0xDB86A4 Offset: 0xDB86A4 VA: 0xDB86A4
	// RVA: 0x2301354 Offset: 0x2301354 VA: 0x2301354
	public static void UnloadAsset(Object assetToUnload) { }

	[FreeFunctionAttribute] // RVA: 0xDB86DC Offset: 0xDB86DC VA: 0xDB86DC
	// RVA: 0x2301394 Offset: 0x2301394 VA: 0x2301394
	public static AsyncOperation UnloadUnusedAssets() { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAF264 Offset: 0xDAF264 VA: 0xDAF264
[NativeHeaderAttribute] // RVA: 0xDAF264 Offset: 0xDAF264 VA: 0xDAF264
[RequiredByNativeCodeAttribute] // RVA: 0xDAF264 Offset: 0xDAF264 VA: 0xDAF264
