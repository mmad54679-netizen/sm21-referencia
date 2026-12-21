// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 281993-282097

public struct PlayableGraph // TypeDefIndex: 4329
{
	// Fields
	internal IntPtr m_Handle; // 0x0
	internal uint m_Version; // 0x8

	// Methods

	// RVA: 0xF5B570 Offset: 0xF5B570 VA: 0xF5B570
	public Playable GetRootPlayable(int index) { }

	// RVA: -1 Offset: -1
	public bool Connect<U, V>(U source, int sourceOutputPort, V destination, int destinationInputPort) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32110 Offset: 0xF32110 VA: 0xF32110
	|-PlayableGraph.Connect<Playable, AnimationLayerMixerPlayable>
	|
	|-RVA: 0xF32118 Offset: 0xF32118 VA: 0xF32118
	|-PlayableGraph.Connect<Playable, AnimationMixerPlayable>
	|
	|-RVA: 0xF32120 Offset: 0xF32120 VA: 0xF32120
	|-PlayableGraph.Connect<Playable, AnimationMotionXToDeltaPlayable>
	|
	|-RVA: 0xF32128 Offset: 0xF32128 VA: 0xF32128
	|-PlayableGraph.Connect<Playable, AnimationOffsetPlayable>
	|
	|-RVA: 0xF32130 Offset: 0xF32130 VA: 0xF32130
	|-PlayableGraph.Connect<Playable, AnimationRemoveScalePlayable>
	|
	|-RVA: 0xF32138 Offset: 0xF32138 VA: 0xF32138
	|-PlayableGraph.Connect<Playable, AudioMixerPlayable>
	|
	|-RVA: 0xF32140 Offset: 0xF32140 VA: 0xF32140
	|-PlayableGraph.Connect<Playable, Playable>
	|
	|-RVA: 0xF32148 Offset: 0xF32148 VA: 0xF32148
	|-PlayableGraph.Connect<Playable, ScriptPlayable<object>>
	|-PlayableGraph.Connect<Playable, ScriptPlayable<TimeNotificationBehaviour>>
	*/

	// RVA: 0xF5B578 Offset: 0xF5B578 VA: 0xF5B578
	public bool IsValid() { }

	[FreeFunctionAttribute] // RVA: 0xDBB880 Offset: 0xDBB880 VA: 0xDBB880
	// RVA: 0xF5B5B8 Offset: 0xF5B5B8 VA: 0xF5B5B8
	public bool IsPlaying() { }

	[FreeFunctionAttribute] // RVA: 0xDBB8C4 Offset: 0xDBB8C4 VA: 0xDBB8C4
	// RVA: 0xF5B5F8 Offset: 0xF5B5F8 VA: 0xF5B5F8
	public IExposedPropertyTable GetResolver() { }

	[FreeFunctionAttribute] // RVA: 0xDBB908 Offset: 0xDBB908 VA: 0xDBB908
	// RVA: 0xF5B638 Offset: 0xF5B638 VA: 0xF5B638
	public int GetPlayableCount() { }

	[FreeFunctionAttribute] // RVA: 0xDBB94C Offset: 0xDBB94C VA: 0xDBB94C
	// RVA: 0xF5B678 Offset: 0xF5B678 VA: 0xF5B678
	public int GetRootPlayableCount() { }

	[FreeFunctionAttribute] // RVA: 0xDBB990 Offset: 0xDBB990 VA: 0xDBB990
	// RVA: 0xF5B6B8 Offset: 0xF5B6B8 VA: 0xF5B6B8
	internal PlayableHandle CreatePlayableHandle() { }

	[FreeFunctionAttribute] // RVA: 0xDBB9D4 Offset: 0xDBB9D4 VA: 0xDBB9D4
	// RVA: 0xF5B6C0 Offset: 0xF5B6C0 VA: 0xF5B6C0
	internal bool CreateScriptOutputInternal(string name, out PlayableOutputHandle handle) { }

	[FreeFunctionAttribute] // RVA: 0xDBBA18 Offset: 0xDBBA18 VA: 0xDBBA18
	// RVA: 0xF5B718 Offset: 0xF5B718 VA: 0xF5B718
	internal PlayableHandle GetRootPlayableInternal(int index) { }

	[FreeFunctionAttribute] // RVA: 0xDBBA5C Offset: 0xDBBA5C VA: 0xDBBA5C
	// RVA: 0xF5B720 Offset: 0xF5B720 VA: 0xF5B720
	private bool ConnectInternal(PlayableHandle source, int sourceOutputPort, PlayableHandle destination, int destinationInputPort) { }

	// RVA: 0x24DD330 Offset: 0x24DD330 VA: 0x24DD330
	private static bool IsValid_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x24DD3B0 Offset: 0x24DD3B0 VA: 0x24DD3B0
	private static bool IsPlaying_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x24DD430 Offset: 0x24DD430 VA: 0x24DD430
	private static IExposedPropertyTable GetResolver_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x24DD4B0 Offset: 0x24DD4B0 VA: 0x24DD4B0
	private static int GetPlayableCount_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x24DD530 Offset: 0x24DD530 VA: 0x24DD530
	private static int GetRootPlayableCount_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x24DD570 Offset: 0x24DD570 VA: 0x24DD570
	private static void CreatePlayableHandle_Injected(ref PlayableGraph _unity_self, out PlayableHandle ret) { }

	// RVA: 0x24DD618 Offset: 0x24DD618 VA: 0x24DD618
	private static bool CreateScriptOutputInternal_Injected(ref PlayableGraph _unity_self, string name, out PlayableOutputHandle handle) { }

	// RVA: 0x24DD670 Offset: 0x24DD670 VA: 0x24DD670
	private static void GetRootPlayableInternal_Injected(ref PlayableGraph _unity_self, int index, out PlayableHandle ret) { }

	// RVA: 0x24DD740 Offset: 0x24DD740 VA: 0x24DD740
	private static bool ConnectInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle source, int sourceOutputPort, ref PlayableHandle destination, int destinationInputPort) { }
}

// Namespace: UnityEngine.Playables
