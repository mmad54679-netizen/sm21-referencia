// namespace: UnityEngine.Playables
// kind: class
// source: dump.cs lines 281726-281992

public static class PlayableExtensions // TypeDefIndex: 4328
{
	// Methods

	[ExtensionAttribute] // RVA: 0xDBB720 Offset: 0xDBB720 VA: 0xDBB720
	// RVA: -1 Offset: -1
	public static bool IsValid<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AB2A0 Offset: 0x16AB2A0 VA: 0x16AB2A0
	|-PlayableExtensions.IsValid<Playable>
	|
	|-RVA: 0x16AB2DC Offset: 0x16AB2DC VA: 0x16AB2DC
	|-PlayableExtensions.IsValid<ScriptPlayable<object>>
	|-PlayableExtensions.IsValid<ScriptPlayable<ActivationControlPlayable>>
	|-PlayableExtensions.IsValid<ScriptPlayable<TimeNotificationBehaviour>>
	|-PlayableExtensions.IsValid<ScriptPlayable<TimelinePlayable>>
	*/

	[ExtensionAttribute] // RVA: 0xDBB730 Offset: 0xDBB730 VA: 0xDBB730
	// RVA: -1 Offset: -1
	public static PlayableGraph GetGraph<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D7D8 Offset: 0x1F5D7D8 VA: 0x1F5D7D8
	|-PlayableExtensions.GetGraph<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB740 Offset: 0xDBB740 VA: 0xDBB740
	// RVA: -1 Offset: -1
	public static PlayState GetPlayState<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D6FC Offset: 0x1F5D6FC VA: 0x1F5D6FC
	|-PlayableExtensions.GetPlayState<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB750 Offset: 0xDBB750 VA: 0xDBB750
	// RVA: -1 Offset: -1
	public static void Play<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193BC70 Offset: 0x193BC70 VA: 0x193BC70
	|-PlayableExtensions.Play<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB760 Offset: 0xDBB760 VA: 0xDBB760
	// RVA: -1 Offset: -1
	public static void Pause<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193BC38 Offset: 0x193BC38 VA: 0x193BC38
	|-PlayableExtensions.Pause<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB770 Offset: 0xDBB770 VA: 0xDBB770
	// RVA: -1 Offset: -1
	public static void SetSpeed<U>(U playable, double value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193C4D8 Offset: 0x193C4D8 VA: 0x193C4D8
	|-PlayableExtensions.SetSpeed<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB780 Offset: 0xDBB780 VA: 0xDBB780
	// RVA: -1 Offset: -1
	public static void SetDuration<U>(U playable, double value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193BCA8 Offset: 0x193BCA8 VA: 0x193BCA8
	|-PlayableExtensions.SetDuration<AudioClipPlayable>
	|
	|-RVA: 0x193BCF0 Offset: 0x193BCF0 VA: 0x193BCF0
	|-PlayableExtensions.SetDuration<Playable>
	|
	|-RVA: 0x193BD38 Offset: 0x193BD38 VA: 0x193BD38
	|-PlayableExtensions.SetDuration<ScriptPlayable<object>>
	|-PlayableExtensions.SetDuration<ScriptPlayable<TimeNotificationBehaviour>>
	*/

	[ExtensionAttribute] // RVA: 0xDBB790 Offset: 0xDBB790 VA: 0xDBB790
	// RVA: -1 Offset: -1
	public static double GetDuration<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C945E4 Offset: 0x1C945E4 VA: 0x1C945E4
	|-PlayableExtensions.GetDuration<Playable>
	|
	|-RVA: 0x1C9461C Offset: 0x1C9461C VA: 0x1C9461C
	|-PlayableExtensions.GetDuration<ScriptPlayable<CinemachineShotPlayable>>
	|-PlayableExtensions.GetDuration<ScriptPlayable<object>>
	*/

	[ExtensionAttribute] // RVA: 0xDBB7A0 Offset: 0xDBB7A0 VA: 0xDBB7A0
	// RVA: -1 Offset: -1
	public static void SetTime<U>(U playable, double value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193C520 Offset: 0x193C520 VA: 0x193C520
	|-PlayableExtensions.SetTime<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB7B0 Offset: 0xDBB7B0 VA: 0xDBB7B0
	// RVA: -1 Offset: -1
	public static double GetTime<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94748 Offset: 0x1C94748 VA: 0x1C94748
	|-PlayableExtensions.GetTime<Playable>
	|
	|-RVA: 0x1C94780 Offset: 0x1C94780 VA: 0x1C94780
	|-PlayableExtensions.GetTime<ScriptPlayable<CinemachineShotPlayable>>
	|-PlayableExtensions.GetTime<ScriptPlayable<object>>
	*/

	[ExtensionAttribute] // RVA: 0xDBB7C0 Offset: 0xDBB7C0 VA: 0xDBB7C0
	// RVA: -1 Offset: -1
	public static double GetPreviousTime<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94710 Offset: 0x1C94710 VA: 0x1C94710
	|-PlayableExtensions.GetPreviousTime<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB7D0 Offset: 0xDBB7D0 VA: 0xDBB7D0
	// RVA: -1 Offset: -1
	public static bool IsDone<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AB264 Offset: 0x16AB264 VA: 0x16AB264
	|-PlayableExtensions.IsDone<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB7E0 Offset: 0xDBB7E0 VA: 0xDBB7E0
	// RVA: -1 Offset: -1
	public static void SetPropagateSetTime<U>(U playable, bool value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193C38C Offset: 0x193C38C VA: 0x193C38C
	|-PlayableExtensions.SetPropagateSetTime<Playable>
	|
	|-RVA: 0x193C3D4 Offset: 0x193C3D4 VA: 0x193C3D4
	|-PlayableExtensions.SetPropagateSetTime<ScriptPlayable<object>>
	|-PlayableExtensions.SetPropagateSetTime<ScriptPlayable<TimeNotificationBehaviour>>
	|-PlayableExtensions.SetPropagateSetTime<ScriptPlayable<TimelinePlayable>>
	*/

	[ExtensionAttribute] // RVA: 0xDBB7F0 Offset: 0xDBB7F0 VA: 0xDBB7F0
	// RVA: -1 Offset: -1
	public static void SetInputCount<U>(U playable, int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193BE3C Offset: 0x193BE3C VA: 0x193BE3C
	|-PlayableExtensions.SetInputCount<Playable>
	|
	|-RVA: 0x193BE84 Offset: 0x193BE84 VA: 0x193BE84
	|-PlayableExtensions.SetInputCount<ScriptPlayable<CinemachineMixer>>
	|-PlayableExtensions.SetInputCount<ScriptPlayable<object>>
	|-PlayableExtensions.SetInputCount<ScriptPlayable<TimeNotificationBehaviour>>
	*/

	[ExtensionAttribute] // RVA: 0xDBB800 Offset: 0xDBB800 VA: 0xDBB800
	// RVA: -1 Offset: -1
	public static int GetInputCount<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB6220 Offset: 0x1FB6220 VA: 0x1FB6220
	|-PlayableExtensions.GetInputCount<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB810 Offset: 0xDBB810 VA: 0xDBB810
	// RVA: -1 Offset: -1
	public static Playable GetInput<U>(U playable, int inputPort) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D734 Offset: 0x1F5D734 VA: 0x1F5D734
	|-PlayableExtensions.GetInput<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB820 Offset: 0xDBB820 VA: 0xDBB820
	// RVA: -1 Offset: -1
	public static void SetInputWeight<U>(U playable, int inputIndex, float weight) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193BF88 Offset: 0x193BF88 VA: 0x193BF88
	|-PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>
	|
	|-RVA: 0x193BFE0 Offset: 0x193BFE0 VA: 0x193BFE0
	|-PlayableExtensions.SetInputWeight<AnimationMixerPlayable>
	|
	|-RVA: 0x193C038 Offset: 0x193C038 VA: 0x193C038
	|-PlayableExtensions.SetInputWeight<AnimationMotionXToDeltaPlayable>
	|
	|-RVA: 0x193C090 Offset: 0x193C090 VA: 0x193C090
	|-PlayableExtensions.SetInputWeight<AnimationOffsetPlayable>
	|
	|-RVA: 0x193C0E8 Offset: 0x193C0E8 VA: 0x193C0E8
	|-PlayableExtensions.SetInputWeight<AnimationRemoveScalePlayable>
	|
	|-RVA: 0x193C210 Offset: 0x193C210 VA: 0x193C210
	|-PlayableExtensions.SetInputWeight<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB830 Offset: 0xDBB830 VA: 0xDBB830
	// RVA: -1 Offset: -1
	public static void SetInputWeight<U, V>(U playable, V input, float weight) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193C140 Offset: 0x193C140 VA: 0x193C140
	|-PlayableExtensions.SetInputWeight<AudioMixerPlayable, Playable>
	|
	|-RVA: 0x193C1A8 Offset: 0x193C1A8 VA: 0x193C1A8
	|-PlayableExtensions.SetInputWeight<Playable, Playable>
	|
	|-RVA: 0x193C268 Offset: 0x193C268 VA: 0x193C268
	|-PlayableExtensions.SetInputWeight<ScriptPlayable<object>, Playable>
	|-PlayableExtensions.SetInputWeight<ScriptPlayable<TimeNotificationBehaviour>, Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB840 Offset: 0xDBB840 VA: 0xDBB840
	// RVA: -1 Offset: -1
	public static float GetInputWeight<U>(U playable, int inputIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1920040 Offset: 0x1920040 VA: 0x1920040
	|-PlayableExtensions.GetInputWeight<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB850 Offset: 0xDBB850 VA: 0xDBB850
	// RVA: -1 Offset: -1
	public static void SetTraversalMode<U>(U playable, PlayableTraversalMode mode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193C6B4 Offset: 0x193C6B4 VA: 0x193C6B4
	|-PlayableExtensions.SetTraversalMode<ScriptPlayable<object>>
	|-PlayableExtensions.SetTraversalMode<ScriptPlayable<TimelinePlayable>>
	*/

	[ExtensionAttribute] // RVA: 0xDBB860 Offset: 0xDBB860 VA: 0xDBB860
	// RVA: -1 Offset: -1
	internal static DirectorWrapMode GetTimeWrapMode<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D6C4 Offset: 0x1F5D6C4 VA: 0x1F5D6C4
	|-PlayableExtensions.GetTimeWrapMode<Playable>
	*/

	[ExtensionAttribute] // RVA: 0xDBB870 Offset: 0xDBB870 VA: 0xDBB870
	// RVA: -1 Offset: -1
	internal static void SetTimeWrapMode<U>(U playable, DirectorWrapMode value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193C568 Offset: 0x193C568 VA: 0x193C568
	|-PlayableExtensions.SetTimeWrapMode<Playable>
	|
	|-RVA: 0x193C5B0 Offset: 0x193C5B0 VA: 0x193C5B0
	|-PlayableExtensions.SetTimeWrapMode<ScriptPlayable<object>>
	|-PlayableExtensions.SetTimeWrapMode<ScriptPlayable<TimeNotificationBehaviour>>
	*/
}

// Namespace: UnityEngine.Playables
[NativeHeaderAttribute] // RVA: 0xDB18E4 Offset: 0xDB18E4 VA: 0xDB18E4
[NativeHeaderAttribute] // RVA: 0xDB18E4 Offset: 0xDB18E4 VA: 0xDB18E4
[UsedByNativeCodeAttribute] // RVA: 0xDB18E4 Offset: 0xDB18E4 VA: 0xDB18E4
[NativeHeaderAttribute] // RVA: 0xDB18E4 Offset: 0xDB18E4 VA: 0xDB18E4
[NativeHeaderAttribute] // RVA: 0xDB18E4 Offset: 0xDB18E4 VA: 0xDB18E4
