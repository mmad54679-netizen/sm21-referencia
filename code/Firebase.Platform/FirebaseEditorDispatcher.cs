// namespace: Firebase.Platform
// kind: class
// source: dump.cs lines 318234-318287

internal sealed class FirebaseEditorDispatcher // TypeDefIndex: 5252
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF7BE8 Offset: 0xDF7BE8 VA: 0xDF7BE8
	private static Action <>f__mg$cache0; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF7BF8 Offset: 0xDF7BF8 VA: 0xDF7BF8
	private static Action <>f__mg$cache1; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xDF7C08 Offset: 0xDF7C08 VA: 0xDF7C08
	private static Action <>f__mg$cache2; // 0x10

	// Properties
	private static Type EditorApplicationType { get; }
	public static bool EditorIsPlaying { get; }
	public static bool EditorIsPlayingOrWillChangePlaymode { get; }

	// Methods

	// RVA: 0x2B7D0D8 Offset: 0x2B7D0D8 VA: 0x2B7D0D8
	private static Type get_EditorApplicationType() { }

	// RVA: 0x2B7D170 Offset: 0x2B7D170 VA: 0x2B7D170
	public static bool get_EditorIsPlaying() { }

	// RVA: 0x2B7D228 Offset: 0x2B7D228 VA: 0x2B7D228
	public static bool get_EditorIsPlayingOrWillChangePlaymode() { }

	// RVA: 0x2B7D2E0 Offset: 0x2B7D2E0 VA: 0x2B7D2E0
	public static void StartEditorUpdate() { }

	// RVA: 0x2B7D5A4 Offset: 0x2B7D5A4 VA: 0x2B7D5A4
	public static void StopEditorUpdate() { }

	// RVA: 0x2B7D680 Offset: 0x2B7D680 VA: 0x2B7D680
	public static void Update() { }

	// RVA: 0x2B7D918 Offset: 0x2B7D918 VA: 0x2B7D918
	public static void ListenToPlayState(bool start = True) { }

	// RVA: 0x2B7DBB4 Offset: 0x2B7DBB4 VA: 0x2B7DBB4
	private static void PlayModeStateChanged() { }

	// RVA: -1 Offset: -1
	private static void PlayModeStateChangedWithArg<T>(T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188C1D8 Offset: 0x188C1D8 VA: 0x188C1D8
	|-FirebaseEditorDispatcher.PlayModeStateChangedWithArg<object>
	*/

	// RVA: 0x2B7D3C8 Offset: 0x2B7D3C8 VA: 0x2B7D3C8
	private static void AddRemoveCallbackToField(FieldInfo eventField, Action callback, object target, bool add = True, string errorMessage) { }
}

// Namespace: Firebase.Platform
