// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 282656-282827

public struct ScriptPlayable<T> : IPlayable, IEquatable<ScriptPlayable<T>> // TypeDefIndex: 4335
{
	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly ScriptPlayable<T> m_NullPlayable; // 0x0

	// Properties
	public static ScriptPlayable<T> Null { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static ScriptPlayable<T> get_Null() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2528B18 Offset: 0x2528B18 VA: 0x2528B18
	|-ScriptPlayable<ActivationControlPlayable>.get_Null
	|-ScriptPlayable<DirectorControlPlayable>.get_Null
	|-ScriptPlayable<ParticleControlPlayable>.get_Null
	|-ScriptPlayable<PrefabControlPlayable>.get_Null
	|-ScriptPlayable<TimeControlPlayable>.get_Null
	|-ScriptPlayable<TimeNotificationBehaviour>.get_Null
	|-ScriptPlayable<object>.get_Null
	*/

	// RVA: -1 Offset: -1
	public static ScriptPlayable<T> Create(PlayableGraph graph, int inputCount = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2528C04 Offset: 0x2528C04 VA: 0x2528C04
	|-ScriptPlayable<CinemachineMixer>.Create
	|-ScriptPlayable<CinemachineShotPlayable>.Create
	|-ScriptPlayable<ActivationControlPlayable>.Create
	|-ScriptPlayable<ActivationMixerPlayable>.Create
	|-ScriptPlayable<DirectorControlPlayable>.Create
	|-ScriptPlayable<ParticleControlPlayable>.Create
	|-ScriptPlayable<PrefabControlPlayable>.Create
	|-ScriptPlayable<TimeControlPlayable>.Create
	|-ScriptPlayable<TimeNotificationBehaviour>.Create
	|-ScriptPlayable<TimelinePlayable>.Create
	|-ScriptPlayable<object>.Create
	*/

	// RVA: -1 Offset: -1
	public static ScriptPlayable<T> Create(PlayableGraph graph, T template, int inputCount = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2528D70 Offset: 0x2528D70 VA: 0x2528D70
	|-ScriptPlayable<BasicPlayableBehaviour>.Create
	|-ScriptPlayable<object>.Create
	*/

	// RVA: -1 Offset: -1
	private static PlayableHandle CreateHandle(PlayableGraph graph, T template, int inputCount) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2528EE8 Offset: 0x2528EE8 VA: 0x2528EE8
	|-ScriptPlayable<object>.CreateHandle
	*/

	// RVA: -1 Offset: -1
	private static object CreateScriptInstance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2529210 Offset: 0x2529210 VA: 0x2529210
	|-ScriptPlayable<object>.CreateScriptInstance
	*/

	// RVA: -1 Offset: -1
	private static object CloneScriptInstance(IPlayableBehaviour source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2529400 Offset: 0x2529400 VA: 0x2529400
	|-ScriptPlayable<object>.CloneScriptInstance
	*/

	// RVA: -1 Offset: -1
	private static object CloneScriptInstanceFromEngineObject(Object source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252969C Offset: 0x252969C VA: 0x252969C
	|-ScriptPlayable<object>.CloneScriptInstanceFromEngineObject
	*/

	// RVA: -1 Offset: -1
	private static object CloneScriptInstanceFromIClonable(ICloneable source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2529748 Offset: 0x2529748 VA: 0x2529748
	|-ScriptPlayable<object>.CloneScriptInstanceFromIClonable
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(PlayableHandle handle) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5CAD0 Offset: 0xF5CAD0 VA: 0xF5CAD0
	|-ScriptPlayable<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public PlayableHandle GetHandle() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5CAD8 Offset: 0xF5CAD8 VA: 0xF5CAD8
	|-ScriptPlayable<object>.GetHandle
	*/

	// RVA: -1 Offset: -1
	public T GetBehaviour() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5CAE4 Offset: 0xF5CAE4 VA: 0xF5CAE4
	|-ScriptPlayable<CinemachineShotPlayable>.GetBehaviour
	|-ScriptPlayable<ActivationControlPlayable>.GetBehaviour
	|-ScriptPlayable<ActivationMixerPlayable>.GetBehaviour
	|-ScriptPlayable<DirectorControlPlayable>.GetBehaviour
	|-ScriptPlayable<ParticleControlPlayable>.GetBehaviour
	|-ScriptPlayable<PrefabControlPlayable>.GetBehaviour
	|-ScriptPlayable<TimeControlPlayable>.GetBehaviour
	|-ScriptPlayable<TimeNotificationBehaviour>.GetBehaviour
	|-ScriptPlayable<TimelinePlayable>.GetBehaviour
	|-ScriptPlayable<object>.GetBehaviour
	*/

	// RVA: -1 Offset: -1
	public static Playable op_Implicit(ScriptPlayable<T> playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25299D4 Offset: 0x25299D4 VA: 0x25299D4
	|-ScriptPlayable<CinemachineMixer>.op_Implicit
	|-ScriptPlayable<CinemachineShotPlayable>.op_Implicit
	|-ScriptPlayable<object>.op_Implicit
	|-ScriptPlayable<ActivationControlPlayable>.op_Implicit
	|-ScriptPlayable<ActivationMixerPlayable>.op_Implicit
	|-ScriptPlayable<BasicPlayableBehaviour>.op_Implicit
	|-ScriptPlayable<DirectorControlPlayable>.op_Implicit
	|-ScriptPlayable<ParticleControlPlayable>.op_Implicit
	|-ScriptPlayable<PrefabControlPlayable>.op_Implicit
	|-ScriptPlayable<TimeControlPlayable>.op_Implicit
	|-ScriptPlayable<TimeNotificationBehaviour>.op_Implicit
	|-ScriptPlayable<TimelinePlayable>.op_Implicit
	*/

	// RVA: -1 Offset: -1
	public static ScriptPlayable<T> op_Explicit(Playable playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2529A2C Offset: 0x2529A2C VA: 0x2529A2C
	|-ScriptPlayable<CinemachineShotPlayable>.op_Explicit
	|-ScriptPlayable<object>.op_Explicit
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public bool Equals(ScriptPlayable<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5CAEC Offset: 0xF5CAEC VA: 0xF5CAEC
	|-ScriptPlayable<object>.Equals
	|-ScriptPlayable<TimeNotificationBehaviour>.Equals
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2529B58 Offset: 0x2529B58 VA: 0x2529B58
	|-ScriptPlayable<object>..cctor
	*/
}

// Namespace: UnityEngine.Playables
