// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 557606-557646

internal static class CallbackUtils // TypeDefIndex: 11059
{
	// Methods

	// RVA: -1 Offset: -1
	internal static Action<T> ToOnGameThread<T>(Action<T> toConvert) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2543518 Offset: 0x2543518 VA: 0x2543518
	|-CallbackUtils.ToOnGameThread<object>
	*/

	// RVA: -1 Offset: -1
	internal static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25449B0 Offset: 0x25449B0 VA: 0x25449B0
	|-CallbackUtils.ToOnGameThread<ResponseStatus, VideoCapabilities>
	|-CallbackUtils.ToOnGameThread<ResponseStatus, VideoCaptureState>
	|-CallbackUtils.ToOnGameThread<ResponseStatus, List<IEvent>>
	|-CallbackUtils.ToOnGameThread<Int32Enum, object>
	|
	|-RVA: 0x25447A8 Offset: 0x25447A8 VA: 0x25447A8
	|-CallbackUtils.ToOnGameThread<ResponseStatus, bool>
	|-CallbackUtils.ToOnGameThread<Int32Enum, bool>
	|
	|-RVA: 0x2544BB8 Offset: 0x2544BB8 VA: 0x2544BB8
	|-CallbackUtils.ToOnGameThread<object, object>
	*/

	// RVA: -1 Offset: -1
	internal static Action<T1, T2, T3> ToOnGameThread<T1, T2, T3>(Action<T1, T2, T3> toConvert) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25451B0 Offset: 0x25451B0 VA: 0x25451B0
	|-CallbackUtils.ToOnGameThread<object, object, object>
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3CBB8 Offset: 0xE3CBB8 VA: 0xE3CBB8
