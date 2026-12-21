// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351721-351756

public class PrefabControlPlayable : PlayableBehaviour // TypeDefIndex: 6007
{
	// Fields
	private GameObject m_Instance; // 0x10

	// Properties
	public GameObject prefabInstance { get; }

	// Methods

	// RVA: 0x1E489B8 Offset: 0x1E489B8 VA: 0x1E489B8
	public static ScriptPlayable<PrefabControlPlayable> Create(PlayableGraph graph, GameObject prefabGameObject, Transform parentTransform) { }

	// RVA: 0x1E4FDF0 Offset: 0x1E4FDF0 VA: 0x1E4FDF0
	public GameObject get_prefabInstance() { }

	// RVA: 0x1E4FB7C Offset: 0x1E4FB7C VA: 0x1E4FB7C
	public GameObject Initialize(GameObject prefabGameObject, Transform parentTransform) { }

	// RVA: 0x1E500B4 Offset: 0x1E500B4 VA: 0x1E500B4 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x1E501A0 Offset: 0x1E501A0 VA: 0x1E501A0 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1E50238 Offset: 0x1E50238 VA: 0x1E50238 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1E4FDF8 Offset: 0x1E4FDF8 VA: 0x1E4FDF8
	private static void SetHideFlagsRecursive(GameObject gameObject) { }

	// RVA: 0x1E502F0 Offset: 0x1E502F0 VA: 0x1E502F0
	public void .ctor() { }
}

// Namespace: UnityEngine.Timeline
