// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 282113-282409

public struct PlayableHandle : IEquatable<PlayableHandle> // TypeDefIndex: 4331
{
	// Fields
	internal IntPtr m_Handle; // 0x0
	internal uint m_Version; // 0x8
	private static readonly PlayableHandle m_Null; // 0x0

	// Properties
	public static PlayableHandle Null { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal T GetObject<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32260 Offset: 0xF32260 VA: 0xF32260
	|-PlayableHandle.GetObject<AudioClipProperties>
	|-PlayableHandle.GetObject<object>
	*/

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBAA0 Offset: 0xDBBAA0 VA: 0xDBBAA0
	// RVA: -1 Offset: -1
	internal bool IsPlayableOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF32150 Offset: 0xF32150 VA: 0xF32150
	|-PlayableHandle.IsPlayableOfType<object>
	|
	|-RVA: 0xF32158 Offset: 0xF32158 VA: 0xF32158
	|-PlayableHandle.IsPlayableOfType<AnimationClipPlayable>
	|
	|-RVA: 0xF32160 Offset: 0xF32160 VA: 0xF32160
	|-PlayableHandle.IsPlayableOfType<AnimationLayerMixerPlayable>
	|
	|-RVA: 0xF32168 Offset: 0xF32168 VA: 0xF32168
	|-PlayableHandle.IsPlayableOfType<AnimationMixerPlayable>
	|
	|-RVA: 0xF32170 Offset: 0xF32170 VA: 0xF32170
	|-PlayableHandle.IsPlayableOfType<AnimationMotionXToDeltaPlayable>
	|
	|-RVA: 0xF32178 Offset: 0xF32178 VA: 0xF32178
	|-PlayableHandle.IsPlayableOfType<AnimationOffsetPlayable>
	|
	|-RVA: 0xF32180 Offset: 0xF32180 VA: 0xF32180
	|-PlayableHandle.IsPlayableOfType<AnimationPosePlayable>
	|
	|-RVA: 0xF32188 Offset: 0xF32188 VA: 0xF32188
	|-PlayableHandle.IsPlayableOfType<AnimationRemoveScalePlayable>
	|
	|-RVA: 0xF32190 Offset: 0xF32190 VA: 0xF32190
	|-PlayableHandle.IsPlayableOfType<AnimationScriptPlayable>
	|
	|-RVA: 0xF32198 Offset: 0xF32198 VA: 0xF32198
	|-PlayableHandle.IsPlayableOfType<AnimatorControllerPlayable>
	|
	|-RVA: 0xF321A0 Offset: 0xF321A0 VA: 0xF321A0
	|-PlayableHandle.IsPlayableOfType<AudioClipPlayable>
	|
	|-RVA: 0xF321A8 Offset: 0xF321A8 VA: 0xF321A8
	|-PlayableHandle.IsPlayableOfType<AudioMixerPlayable>
	*/

	// RVA: 0x24DCAFC Offset: 0x24DCAFC VA: 0x24DCAFC
	public static PlayableHandle get_Null() { }

	// RVA: 0xF5B728 Offset: 0xF5B728 VA: 0xF5B728
	internal Playable GetInput(int inputPort) { }

	// RVA: 0xF5B730 Offset: 0xF5B730 VA: 0xF5B730
	internal bool SetInputWeight(int inputIndex, float weight) { }

	// RVA: 0xF5B77C Offset: 0xF5B77C VA: 0xF5B77C
	internal float GetInputWeight(int inputIndex) { }

	// RVA: 0x24DC9F0 Offset: 0x24DC9F0 VA: 0x24DC9F0
	public static bool op_Equality(PlayableHandle x, PlayableHandle y) { }

	// RVA: 0xF5B7B0 Offset: 0xF5B7B0 VA: 0xF5B7B0 Slot: 0
	public override bool Equals(object p) { }

	// RVA: 0xF5B7B8 Offset: 0xF5B7B8 VA: 0xF5B7B8 Slot: 4
	public bool Equals(PlayableHandle other) { }

	// RVA: 0xF5B7C0 Offset: 0xF5B7C0 VA: 0xF5B7C0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x24DDA2C Offset: 0x24DDA2C VA: 0x24DDA2C
	internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs) { }

	// RVA: 0xF5B7FC Offset: 0xF5B7FC VA: 0xF5B7FC
	internal bool CheckInputBounds(int inputIndex) { }

	// RVA: 0xF5B81C Offset: 0xF5B81C VA: 0xF5B81C
	internal bool CheckInputBounds(int inputIndex, bool acceptAny) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBAB0 Offset: 0xDBBAB0 VA: 0xDBBAB0
	// RVA: 0xF5B83C Offset: 0xF5B83C VA: 0xF5B83C
	internal bool IsValid() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBAC0 Offset: 0xDBBAC0 VA: 0xDBBAC0
	[FreeFunctionAttribute] // RVA: 0xDBBAC0 Offset: 0xDBBAC0 VA: 0xDBBAC0
	// RVA: 0xF5B844 Offset: 0xF5B844 VA: 0xF5B844
	internal Type GetPlayableType() { }

	[FreeFunctionAttribute] // RVA: 0xDBBB18 Offset: 0xDBBB18 VA: 0xDBBB18
	[VisibleToOtherModulesAttribute] // RVA: 0xDBBB18 Offset: 0xDBBB18 VA: 0xDBBB18
	// RVA: 0xF5B84C Offset: 0xF5B84C VA: 0xF5B84C
	internal void SetScriptInstance(object scriptInstance) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBB6C Offset: 0xDBBB6C VA: 0xDBBB6C
	[FreeFunctionAttribute] // RVA: 0xDBBB6C Offset: 0xDBBB6C VA: 0xDBBB6C
	// RVA: 0xF5B854 Offset: 0xF5B854 VA: 0xF5B854
	internal PlayState GetPlayState() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBBC4 Offset: 0xDBBBC4 VA: 0xDBBBC4
	[FreeFunctionAttribute] // RVA: 0xDBBBC4 Offset: 0xDBBBC4 VA: 0xDBBBC4
	// RVA: 0xF5B85C Offset: 0xF5B85C VA: 0xF5B85C
	internal void Play() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBC1C Offset: 0xDBBC1C VA: 0xDBBC1C
	[FreeFunctionAttribute] // RVA: 0xDBBC1C Offset: 0xDBBC1C VA: 0xDBBC1C
	// RVA: 0xF5B864 Offset: 0xF5B864 VA: 0xF5B864
	internal void Pause() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBC74 Offset: 0xDBBC74 VA: 0xDBBC74
	[FreeFunctionAttribute] // RVA: 0xDBBC74 Offset: 0xDBBC74 VA: 0xDBBC74
	// RVA: 0xF5B86C Offset: 0xF5B86C VA: 0xF5B86C
	internal void SetSpeed(double value) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBCCC Offset: 0xDBBCCC VA: 0xDBBCCC
	[FreeFunctionAttribute] // RVA: 0xDBBCCC Offset: 0xDBBCCC VA: 0xDBBCCC
	// RVA: 0xF5B874 Offset: 0xF5B874 VA: 0xF5B874
	internal double GetTime() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBD24 Offset: 0xDBBD24 VA: 0xDBBD24
	[FreeFunctionAttribute] // RVA: 0xDBBD24 Offset: 0xDBBD24 VA: 0xDBBD24
	// RVA: 0xF5B87C Offset: 0xF5B87C VA: 0xF5B87C
	internal void SetTime(double value) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBD7C Offset: 0xDBBD7C VA: 0xDBBD7C
	[FreeFunctionAttribute] // RVA: 0xDBBD7C Offset: 0xDBBD7C VA: 0xDBBD7C
	// RVA: 0xF5B884 Offset: 0xF5B884 VA: 0xF5B884
	internal bool IsDone() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBDD4 Offset: 0xDBBDD4 VA: 0xDBBDD4
	[FreeFunctionAttribute] // RVA: 0xDBBDD4 Offset: 0xDBBDD4 VA: 0xDBBDD4
	// RVA: 0xF5B88C Offset: 0xF5B88C VA: 0xF5B88C
	internal double GetDuration() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBE2C Offset: 0xDBBE2C VA: 0xDBBE2C
	[FreeFunctionAttribute] // RVA: 0xDBBE2C Offset: 0xDBBE2C VA: 0xDBBE2C
	// RVA: 0xF5B894 Offset: 0xF5B894 VA: 0xF5B894
	internal void SetDuration(double value) { }

	[FreeFunctionAttribute] // RVA: 0xDBBE84 Offset: 0xDBBE84 VA: 0xDBBE84
	[VisibleToOtherModulesAttribute] // RVA: 0xDBBE84 Offset: 0xDBBE84 VA: 0xDBBE84
	// RVA: 0xF5B89C Offset: 0xF5B89C VA: 0xF5B89C
	internal void SetPropagateSetTime(bool value) { }

	[FreeFunctionAttribute] // RVA: 0xDBBED8 Offset: 0xDBBED8 VA: 0xDBBED8
	[VisibleToOtherModulesAttribute] // RVA: 0xDBBED8 Offset: 0xDBBED8 VA: 0xDBBED8
	// RVA: 0xF5B8A8 Offset: 0xF5B8A8 VA: 0xF5B8A8
	internal PlayableGraph GetGraph() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBF2C Offset: 0xDBBF2C VA: 0xDBBF2C
	[FreeFunctionAttribute] // RVA: 0xDBBF2C Offset: 0xDBBF2C VA: 0xDBBF2C
	// RVA: 0xF5B8B0 Offset: 0xF5B8B0 VA: 0xF5B8B0
	internal int GetInputCount() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBBF84 Offset: 0xDBBF84 VA: 0xDBBF84
	[FreeFunctionAttribute] // RVA: 0xDBBF84 Offset: 0xDBBF84 VA: 0xDBBF84
	// RVA: 0xF5B8B8 Offset: 0xF5B8B8 VA: 0xF5B8B8
	internal void SetInputCount(int value) { }

	[FreeFunctionAttribute] // RVA: 0xDBBFDC Offset: 0xDBBFDC VA: 0xDBBFDC
	[VisibleToOtherModulesAttribute] // RVA: 0xDBBFDC Offset: 0xDBBFDC VA: 0xDBBFDC
	// RVA: 0xF5B8C0 Offset: 0xF5B8C0 VA: 0xF5B8C0
	internal void SetInputWeight(PlayableHandle input, float weight) { }

	[FreeFunctionAttribute] // RVA: 0xDBC030 Offset: 0xDBC030 VA: 0xDBC030
	[VisibleToOtherModulesAttribute] // RVA: 0xDBC030 Offset: 0xDBC030 VA: 0xDBC030
	// RVA: 0xF5B8C8 Offset: 0xF5B8C8 VA: 0xF5B8C8
	internal double GetPreviousTime() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBC084 Offset: 0xDBC084 VA: 0xDBC084
	[FreeFunctionAttribute] // RVA: 0xDBC084 Offset: 0xDBC084 VA: 0xDBC084
	// RVA: 0xF5B8D0 Offset: 0xF5B8D0 VA: 0xF5B8D0
	internal void SetTraversalMode(PlayableTraversalMode mode) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBC0DC Offset: 0xDBC0DC VA: 0xDBC0DC
	[FreeFunctionAttribute] // RVA: 0xDBC0DC Offset: 0xDBC0DC VA: 0xDBC0DC
	// RVA: 0xF5B8D8 Offset: 0xF5B8D8 VA: 0xF5B8D8
	internal DirectorWrapMode GetTimeWrapMode() { }

	[FreeFunctionAttribute] // RVA: 0xDBC134 Offset: 0xDBC134 VA: 0xDBC134
	[VisibleToOtherModulesAttribute] // RVA: 0xDBC134 Offset: 0xDBC134 VA: 0xDBC134
	// RVA: 0xF5B8E0 Offset: 0xF5B8E0 VA: 0xF5B8E0
	internal void SetTimeWrapMode(DirectorWrapMode mode) { }

	[FreeFunctionAttribute] // RVA: 0xDBC188 Offset: 0xDBC188 VA: 0xDBC188
	// RVA: 0xF5B8E8 Offset: 0xF5B8E8 VA: 0xF5B8E8
	private object GetScriptInstance() { }

	[FreeFunctionAttribute] // RVA: 0xDBC1CC Offset: 0xDBC1CC VA: 0xDBC1CC
	// RVA: 0xF5B8F0 Offset: 0xF5B8F0 VA: 0xF5B8F0
	private PlayableHandle GetInputHandle(int index) { }

	[FreeFunctionAttribute] // RVA: 0xDBC210 Offset: 0xDBC210 VA: 0xDBC210
	// RVA: 0xF5B8F8 Offset: 0xF5B8F8 VA: 0xF5B8F8
	private void SetInputWeightFromIndex(int index, float weight) { }

	[FreeFunctionAttribute] // RVA: 0xDBC254 Offset: 0xDBC254 VA: 0xDBC254
	// RVA: 0xF5B900 Offset: 0xF5B900 VA: 0xF5B900
	private float GetInputWeightFromIndex(int index) { }

	// RVA: 0x24DF0A0 Offset: 0x24DF0A0 VA: 0x24DF0A0
	private static void .cctor() { }

	// RVA: 0x24DDEE0 Offset: 0x24DDEE0 VA: 0x24DDEE0
	private static bool IsValid_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DDF20 Offset: 0x24DDF20 VA: 0x24DDF20
	private static Type GetPlayableType_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DDFF4 Offset: 0x24DDFF4 VA: 0x24DDFF4
	private static void SetScriptInstance_Injected(ref PlayableHandle _unity_self, object scriptInstance) { }

	// RVA: 0x24DE0C8 Offset: 0x24DE0C8 VA: 0x24DE0C8
	private static PlayState GetPlayState_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DE18C Offset: 0x24DE18C VA: 0x24DE18C
	private static void Play_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DE250 Offset: 0x24DE250 VA: 0x24DE250
	private static void Pause_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DE324 Offset: 0x24DE324 VA: 0x24DE324
	private static void SetSpeed_Injected(ref PlayableHandle _unity_self, double value) { }

	// RVA: 0x24DE3F8 Offset: 0x24DE3F8 VA: 0x24DE3F8
	private static double GetTime_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DE4CC Offset: 0x24DE4CC VA: 0x24DE4CC
	private static void SetTime_Injected(ref PlayableHandle _unity_self, double value) { }

	// RVA: 0x24DE5A0 Offset: 0x24DE5A0 VA: 0x24DE5A0
	private static bool IsDone_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DE664 Offset: 0x24DE664 VA: 0x24DE664
	private static double GetDuration_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DE738 Offset: 0x24DE738 VA: 0x24DE738
	private static void SetDuration_Injected(ref PlayableHandle _unity_self, double value) { }

	// RVA: 0x24DE81C Offset: 0x24DE81C VA: 0x24DE81C
	private static void SetPropagateSetTime_Injected(ref PlayableHandle _unity_self, bool value) { }

	// RVA: 0x24DE908 Offset: 0x24DE908 VA: 0x24DE908
	private static void GetGraph_Injected(ref PlayableHandle _unity_self, out PlayableGraph ret) { }

	// RVA: 0x24DE958 Offset: 0x24DE958 VA: 0x24DE958
	private static int GetInputCount_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DEA2C Offset: 0x24DEA2C VA: 0x24DEA2C
	private static void SetInputCount_Injected(ref PlayableHandle _unity_self, int value) { }

	// RVA: 0x24DEB24 Offset: 0x24DEB24 VA: 0x24DEB24
	private static void SetInputWeight_Injected(ref PlayableHandle _unity_self, ref PlayableHandle input, float weight) { }

	// RVA: 0x24DEC08 Offset: 0x24DEC08 VA: 0x24DEC08
	private static double GetPreviousTime_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DECDC Offset: 0x24DECDC VA: 0x24DECDC
	private static void SetTraversalMode_Injected(ref PlayableHandle _unity_self, PlayableTraversalMode mode) { }

	// RVA: 0x24DEDB0 Offset: 0x24DEDB0 VA: 0x24DEDB0
	private static DirectorWrapMode GetTimeWrapMode_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DEE84 Offset: 0x24DEE84 VA: 0x24DEE84
	private static void SetTimeWrapMode_Injected(ref PlayableHandle _unity_self, DirectorWrapMode mode) { }

	// RVA: 0x24DEF58 Offset: 0x24DEF58 VA: 0x24DEF58
	private static object GetScriptInstance_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x24DEF98 Offset: 0x24DEF98 VA: 0x24DEF98
	private static void GetInputHandle_Injected(ref PlayableHandle _unity_self, int index, out PlayableHandle ret) { }

	// RVA: 0x24DEFF0 Offset: 0x24DEFF0 VA: 0x24DEFF0
	private static void SetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index, float weight) { }

	// RVA: 0x24DF050 Offset: 0x24DF050 VA: 0x24DF050
	private static float GetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index) { }
}

// Namespace: UnityEngine.Playables
[RequiredByNativeCodeAttribute] // RVA: 0xDB1A30 Offset: 0xDB1A30 VA: 0xDB1A30
