// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 350415-350537

public class ControlPlayableAsset : PlayableAsset, IPropertyPreview, ITimelineClipAsset // TypeDefIndex: 5972
{
	// Fields
	private const int k_MaxRandInt = 10000;
	private static readonly List<PlayableDirector> k_EmptyDirectorsList; // 0x0
	private static readonly List<ParticleSystem> k_EmptyParticlesList; // 0x8
	[SerializeField] // RVA: 0xE035BC Offset: 0xE035BC VA: 0xE035BC
	public ExposedReference<GameObject> sourceGameObject; // 0x18
	[SerializeField] // RVA: 0xE035CC Offset: 0xE035CC VA: 0xE035CC
	public GameObject prefabGameObject; // 0x28
	[SerializeField] // RVA: 0xE035DC Offset: 0xE035DC VA: 0xE035DC
	public bool updateParticle; // 0x30
	[SerializeField] // RVA: 0xE035EC Offset: 0xE035EC VA: 0xE035EC
	public uint particleRandomSeed; // 0x34
	[SerializeField] // RVA: 0xE035FC Offset: 0xE035FC VA: 0xE035FC
	public bool updateDirector; // 0x38
	[SerializeField] // RVA: 0xE0360C Offset: 0xE0360C VA: 0xE0360C
	public bool updateITimeControl; // 0x39
	[SerializeField] // RVA: 0xE0361C Offset: 0xE0361C VA: 0xE0361C
	public bool searchHierarchy; // 0x3A
	[SerializeField] // RVA: 0xE0362C Offset: 0xE0362C VA: 0xE0362C
	public bool active; // 0x3B
	[SerializeField] // RVA: 0xE0363C Offset: 0xE0363C VA: 0xE0363C
	public ActivationControlPlayable.PostPlaybackState postPlayback; // 0x3C
	private PlayableAsset m_ControlDirectorAsset; // 0x40
	private double m_Duration; // 0x48
	private bool m_SupportLoop; // 0x50
	private static HashSet<PlayableDirector> s_ProcessedDirectors; // 0x10
	private static HashSet<GameObject> s_CreatedPrefabs; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0364C Offset: 0xE0364C VA: 0xE0364C
	private bool <controllingDirectors>k__BackingField; // 0x51
	[CompilerGeneratedAttribute] // RVA: 0xE0365C Offset: 0xE0365C VA: 0xE0365C
	private bool <controllingParticles>k__BackingField; // 0x52

	// Properties
	internal bool controllingDirectors { get; set; }
	internal bool controllingParticles { get; set; }
	public override double duration { get; }
	public ClipCaps clipCaps { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE03C98 Offset: 0xE03C98 VA: 0xE03C98
	// RVA: 0x1E48194 Offset: 0x1E48194 VA: 0x1E48194
	internal bool get_controllingDirectors() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03CA8 Offset: 0xE03CA8 VA: 0xE03CA8
	// RVA: 0x1E4819C Offset: 0x1E4819C VA: 0x1E4819C
	private void set_controllingDirectors(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE03CB8 Offset: 0xE03CB8 VA: 0xE03CB8
	// RVA: 0x1E481A8 Offset: 0x1E481A8 VA: 0x1E481A8
	internal bool get_controllingParticles() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03CC8 Offset: 0xE03CC8 VA: 0xE03CC8
	// RVA: 0x1E481B0 Offset: 0x1E481B0 VA: 0x1E481B0
	private void set_controllingParticles(bool value) { }

	// RVA: 0x1E481BC Offset: 0x1E481BC VA: 0x1E481BC
	public void OnEnable() { }

	// RVA: 0x1E481F8 Offset: 0x1E481F8 VA: 0x1E481F8 Slot: 7
	public override double get_duration() { }

	// RVA: 0x1E48200 Offset: 0x1E48200 VA: 0x1E48200 Slot: 10
	public ClipCaps get_clipCaps() { }

	// RVA: 0x1E4820C Offset: 0x1E4820C VA: 0x1E4820C Slot: 6
	public override Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	// RVA: 0x1E49FEC Offset: 0x1E49FEC VA: 0x1E49FEC
	private static Playable ConnectPlayablesToMixer(PlayableGraph graph, List<Playable> playables) { }

	// RVA: 0x1E4943C Offset: 0x1E4943C VA: 0x1E4943C
	private void CreateActivationPlayable(GameObject root, PlayableGraph graph, List<Playable> outplayables) { }

	// RVA: 0x1E49900 Offset: 0x1E49900 VA: 0x1E49900
	private void SearchHiearchyAndConnectParticleSystem(IEnumerable<ParticleSystem> particleSystems, PlayableGraph graph, List<Playable> outplayables) { }

	// RVA: 0x1E49540 Offset: 0x1E49540 VA: 0x1E49540
	private void SearchHierarchyAndConnectDirector(IEnumerable<PlayableDirector> directors, PlayableGraph graph, List<Playable> outplayables, bool disableSelfReferences) { }

	// RVA: 0x1E49CC0 Offset: 0x1E49CC0 VA: 0x1E49CC0
	private static void SearchHierarchyAndConnectControlableScripts(IEnumerable<MonoBehaviour> controlableScripts, PlayableGraph graph, List<Playable> outplayables) { }

	// RVA: 0x1E4A138 Offset: 0x1E4A138 VA: 0x1E4A138
	private static void ConnectMixerAndPlayable(PlayableGraph graph, Playable mixer, Playable playable, int portIndex) { }

	// RVA: -1 Offset: -1
	internal IList<T> GetComponent<T>(GameObject gameObject) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1343560 Offset: 0x1343560 VA: 0x1343560
	|-ControlPlayableAsset.GetComponent<object>
	|-ControlPlayableAsset.GetComponent<ParticleSystem>
	|-ControlPlayableAsset.GetComponent<PlayableDirector>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xE03CD8 Offset: 0xE03CD8 VA: 0xE03CD8
	// RVA: 0x1E49C40 Offset: 0x1E49C40 VA: 0x1E49C40
	private static IEnumerable<MonoBehaviour> GetControlableScripts(GameObject root) { }

	// RVA: 0x1E48BD8 Offset: 0x1E48BD8 VA: 0x1E48BD8
	internal void UpdateDurationAndLoopFlag(IList<PlayableDirector> directors, IList<ParticleSystem> particleSystems) { }

	// RVA: 0x1E48AF0 Offset: 0x1E48AF0 VA: 0x1E48AF0
	private IList<ParticleSystem> GetParticleSystemRoots(GameObject go) { }

	// RVA: 0x1E4A618 Offset: 0x1E4A618 VA: 0x1E4A618
	private static void GetParticleSystemRoots(Transform t, ICollection<ParticleSystem> roots) { }

	// RVA: 0x1E4A7BC Offset: 0x1E4A7BC VA: 0x1E4A7BC Slot: 9
	public void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x1E4B560 Offset: 0x1E4B560 VA: 0x1E4B560
	public void .ctor() { }

	// RVA: 0x1E4B5F4 Offset: 0x1E4B5F4 VA: 0x1E4B5F4
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE029BC Offset: 0xE029BC VA: 0xE029BC
