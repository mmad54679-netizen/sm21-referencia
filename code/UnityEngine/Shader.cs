// namespace: UnityEngine
// kind: class
// source: dump.cs lines 266977-267028

public sealed class Shader : Object // TypeDefIndex: 3870
{
	// Properties
	public bool isSupported { get; }
	public static string globalRenderPipeline { set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB6150 Offset: 0xDB6150 VA: 0xDB6150
	// RVA: 0x2302E98 Offset: 0x2302E98 VA: 0x2302E98
	public static Shader Find(string name) { }

	[NativeMethodAttribute] // RVA: 0xDB6188 Offset: 0xDB6188 VA: 0xDB6188
	// RVA: 0x2302ED8 Offset: 0x2302ED8 VA: 0x2302ED8
	public bool get_isSupported() { }

	// RVA: 0x2302F18 Offset: 0x2302F18 VA: 0x2302F18
	public static void set_globalRenderPipeline(string value) { }

	[FreeFunctionAttribute] // RVA: 0xDB61C0 Offset: 0xDB61C0 VA: 0xDB61C0
	// RVA: 0x2302F58 Offset: 0x2302F58 VA: 0x2302F58
	public static void EnableKeyword(string keyword) { }

	[FreeFunctionAttribute] // RVA: 0xDB61F8 Offset: 0xDB61F8 VA: 0xDB61F8
	// RVA: 0x2302F98 Offset: 0x2302F98 VA: 0x2302F98
	public static void DisableKeyword(string keyword) { }

	[FreeFunctionAttribute] // RVA: 0xDB6230 Offset: 0xDB6230 VA: 0xDB6230
	// RVA: 0x22FEDBC Offset: 0x22FEDBC VA: 0x22FEDBC
	internal static int TagToID(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDB6268 Offset: 0xDB6268 VA: 0xDB6268
	// RVA: 0x22F80EC Offset: 0x22F80EC VA: 0x22F80EC
	public static int PropertyToID(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDB62AC Offset: 0xDB62AC VA: 0xDB62AC
	// RVA: 0x2302FD8 Offset: 0x2302FD8 VA: 0x2302FD8
	private static void SetGlobalVectorImpl(int name, Vector4 value) { }

	// RVA: 0x2303080 Offset: 0x2303080 VA: 0x2303080
	public static void SetGlobalVector(int nameID, Vector4 value) { }

	// RVA: 0x2303084 Offset: 0x2303084 VA: 0x2303084
	private void .ctor() { }

	// RVA: 0x2303030 Offset: 0x2303030 VA: 0x2303030
	private static void SetGlobalVectorImpl_Injected(int name, ref Vector4 value) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE0FC Offset: 0xDAE0FC VA: 0xDAE0FC
[NativeHeaderAttribute] // RVA: 0xDAE0FC Offset: 0xDAE0FC VA: 0xDAE0FC
