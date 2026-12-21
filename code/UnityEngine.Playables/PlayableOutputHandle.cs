// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 282533-282655

public struct PlayableOutputHandle : IEquatable<PlayableOutputHandle> // TypeDefIndex: 4334
{
	// Fields
	internal IntPtr m_Handle; // 0x0
	internal uint m_Version; // 0x8
	private static readonly PlayableOutputHandle m_Null; // 0x0

	// Properties
	public static PlayableOutputHandle Null { get; }

	// Methods

	// RVA: 0x24DF294 Offset: 0x24DF294 VA: 0x24DF294
	public static PlayableOutputHandle get_Null() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBC328 Offset: 0xDBC328 VA: 0xDBC328
	// RVA: -1 Offset: -1
	internal bool IsPlayableOutputOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF321B8 Offset: 0xF321B8 VA: 0xF321B8
	|-PlayableOutputHandle.IsPlayableOutputOfType<object>
	|
	|-RVA: 0xF321C0 Offset: 0xF321C0 VA: 0xF321C0
	|-PlayableOutputHandle.IsPlayableOutputOfType<AnimationPlayableOutput>
	|
	|-RVA: 0xF321C8 Offset: 0xF321C8 VA: 0xF321C8
	|-PlayableOutputHandle.IsPlayableOutputOfType<AudioPlayableOutput>
	|
	|-RVA: 0xF321D0 Offset: 0xF321D0 VA: 0xF321D0
	|-PlayableOutputHandle.IsPlayableOutputOfType<ScriptPlayableOutput>
	*/

	// RVA: 0xF5B924 Offset: 0xF5B924 VA: 0xF5B924 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x24DF188 Offset: 0x24DF188 VA: 0x24DF188
	public static bool op_Equality(PlayableOutputHandle lhs, PlayableOutputHandle rhs) { }

	// RVA: 0xF5B960 Offset: 0xF5B960 VA: 0xF5B960 Slot: 0
	public override bool Equals(object p) { }

	// RVA: 0xF5B968 Offset: 0xF5B968 VA: 0xF5B968 Slot: 4
	public bool Equals(PlayableOutputHandle other) { }

	// RVA: 0x24DF334 Offset: 0x24DF334 VA: 0x24DF334
	internal static bool CompareVersion(PlayableOutputHandle lhs, PlayableOutputHandle rhs) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBC338 Offset: 0xDBC338 VA: 0xDBC338
	// RVA: 0xF5B970 Offset: 0xF5B970 VA: 0xF5B970
	internal bool IsValid() { }

	[FreeFunctionAttribute] // RVA: 0xDBC348 Offset: 0xDBC348 VA: 0xDBC348
	// RVA: 0xF5B978 Offset: 0xF5B978 VA: 0xF5B978
	internal Type GetPlayableOutputType() { }

	[FreeFunctionAttribute] // RVA: 0xDBC38C Offset: 0xDBC38C VA: 0xDBC38C
	// RVA: 0xF5B980 Offset: 0xF5B980 VA: 0xF5B980
	internal void SetReferenceObject(Object target) { }

	[FreeFunctionAttribute] // RVA: 0xDBC3D0 Offset: 0xDBC3D0 VA: 0xDBC3D0
	// RVA: 0xF5B988 Offset: 0xF5B988 VA: 0xF5B988
	internal void SetUserData(Object target) { }

	[FreeFunctionAttribute] // RVA: 0xDBC414 Offset: 0xDBC414 VA: 0xDBC414
	// RVA: 0xF5B990 Offset: 0xF5B990 VA: 0xF5B990
	internal PlayableHandle GetSourcePlayable() { }

	[FreeFunctionAttribute] // RVA: 0xDBC458 Offset: 0xDBC458 VA: 0xDBC458
	// RVA: 0xF5B998 Offset: 0xF5B998 VA: 0xF5B998
	internal void SetSourcePlayable(PlayableHandle target, int port) { }

	[FreeFunctionAttribute] // RVA: 0xDBC49C Offset: 0xDBC49C VA: 0xDBC49C
	// RVA: 0xF5B9A0 Offset: 0xF5B9A0 VA: 0xF5B9A0
	internal int GetSourceOutputPort() { }

	[FreeFunctionAttribute] // RVA: 0xDBC4E0 Offset: 0xDBC4E0 VA: 0xDBC4E0
	// RVA: 0xF5B9A8 Offset: 0xF5B9A8 VA: 0xF5B9A8
	internal void SetWeight(float weight) { }

	[FreeFunctionAttribute] // RVA: 0xDBC524 Offset: 0xDBC524 VA: 0xDBC524
	// RVA: 0xF5B9B0 Offset: 0xF5B9B0 VA: 0xF5B9B0
	internal void PushNotification(PlayableHandle origin, INotification notification, object context) { }

	[FreeFunctionAttribute] // RVA: 0xDBC568 Offset: 0xDBC568 VA: 0xDBC568
	// RVA: 0xF5B9B8 Offset: 0xF5B9B8 VA: 0xF5B9B8
	internal void AddNotificationReceiver(INotificationReceiver receiver) { }

	// RVA: 0x24DFD68 Offset: 0x24DFD68 VA: 0x24DFD68
	private static void .cctor() { }

	// RVA: 0x24DF50C Offset: 0x24DF50C VA: 0x24DF50C
	private static bool IsValid_Injected(ref PlayableOutputHandle _unity_self) { }

	// RVA: 0x24DF5D0 Offset: 0x24DF5D0 VA: 0x24DF5D0
	private static Type GetPlayableOutputType_Injected(ref PlayableOutputHandle _unity_self) { }

	// RVA: 0x24DF6A4 Offset: 0x24DF6A4 VA: 0x24DF6A4
	private static void SetReferenceObject_Injected(ref PlayableOutputHandle _unity_self, Object target) { }

	// RVA: 0x24DF788 Offset: 0x24DF788 VA: 0x24DF788
	private static void SetUserData_Injected(ref PlayableOutputHandle _unity_self, Object target) { }

	// RVA: 0x24DF874 Offset: 0x24DF874 VA: 0x24DF874
	private static void GetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, out PlayableHandle ret) { }

	// RVA: 0x24DF96C Offset: 0x24DF96C VA: 0x24DF96C
	private static void SetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle target, int port) { }

	// RVA: 0x24DFA48 Offset: 0x24DFA48 VA: 0x24DFA48
	private static int GetSourceOutputPort_Injected(ref PlayableOutputHandle _unity_self) { }

	// RVA: 0x24DFB1C Offset: 0x24DFB1C VA: 0x24DFB1C
	private static void SetWeight_Injected(ref PlayableOutputHandle _unity_self, float weight) { }

	// RVA: 0x24DFC1C Offset: 0x24DFC1C VA: 0x24DFC1C
	private static void PushNotification_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle origin, INotification notification, object context) { }

	// RVA: 0x24DFD18 Offset: 0x24DFD18 VA: 0x24DFD18
	private static void AddNotificationReceiver_Injected(ref PlayableOutputHandle _unity_self, INotificationReceiver receiver) { }
}

// Namespace: UnityEngine.Playables
