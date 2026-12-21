// namespace: (global)
// kind: class
// source: dump.cs lines 286680-286724

public static class AudioSettings.Mobile // TypeDefIndex: 4467
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDC8B48 Offset: 0xDC8B48 VA: 0xDC8B48
	[DebuggerBrowsableAttribute] // RVA: 0xDC8B48 Offset: 0xDC8B48 VA: 0xDC8B48
	private static bool <muteState>k__BackingField; // 0x0
	private static bool _stopAudioOutputOnMute; // 0x1
	[DebuggerBrowsableAttribute] // RVA: 0xDC8B84 Offset: 0xDC8B84 VA: 0xDC8B84
	[CompilerGeneratedAttribute] // RVA: 0xDC8B84 Offset: 0xDC8B84 VA: 0xDC8B84
	private static Action<bool> OnMuteStateChanged; // 0x8

	// Properties
	public static bool muteState { get; set; }
	public static bool stopAudioOutputOnMute { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDC8CC0 Offset: 0xDC8CC0 VA: 0xDC8CC0
	// RVA: 0x2BB1A5C Offset: 0x2BB1A5C VA: 0x2BB1A5C
	public static bool get_muteState() { }

	[CompilerGeneratedAttribute] // RVA: 0xDC8CD0 Offset: 0xDC8CD0 VA: 0xDC8CD0
	// RVA: 0x2BB1AC4 Offset: 0x2BB1AC4 VA: 0x2BB1AC4
	private static void set_muteState(bool value) { }

	// RVA: 0x2BB1B34 Offset: 0x2BB1B34 VA: 0x2BB1B34
	public static bool get_stopAudioOutputOnMute() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC8CE0 Offset: 0xDC8CE0 VA: 0xDC8CE0
	// RVA: 0x2BB1B9C Offset: 0x2BB1B9C VA: 0x2BB1B9C
	internal static void InvokeOnMuteStateChanged(bool mute) { }

	// RVA: 0x2BB1E44 Offset: 0x2BB1E44 VA: 0x2BB1E44
	public static void StartAudioOutput() { }

	// RVA: 0x2BB1E10 Offset: 0x2BB1E10 VA: 0x2BB1E10
	public static void StopAudioOutput() { }

	// RVA: 0x2BB1E78 Offset: 0x2BB1E78 VA: 0x2BB1E78
	private static void .cctor() { }
}

// Namespace: UnityEngine
[StaticAccessorAttribute] // RVA: 0xDC8670 Offset: 0xDC8670 VA: 0xDC8670
[NativeHeaderAttribute] // RVA: 0xDC8670 Offset: 0xDC8670 VA: 0xDC8670
