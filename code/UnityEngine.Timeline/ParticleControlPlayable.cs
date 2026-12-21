// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351675-351720

public class ParticleControlPlayable : PlayableBehaviour // TypeDefIndex: 6006
{
	// Fields
	private const float kUnsetTime = -1;
	private float m_LastTime; // 0x10
	private uint m_RandomSeed; // 0x14
	private float m_SystemTime; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE03794 Offset: 0xE03794 VA: 0xE03794
	private ParticleSystem <particleSystem>k__BackingField; // 0x20

	// Properties
	public ParticleSystem particleSystem { get; set; }

	// Methods

	// RVA: 0x1E4A1F4 Offset: 0x1E4A1F4 VA: 0x1E4A1F4
	public static ScriptPlayable<ParticleControlPlayable> Create(PlayableGraph graph, ParticleSystem component, uint randomSeed) { }

	[CompilerGeneratedAttribute] // RVA: 0xE03DDC Offset: 0xE03DDC VA: 0xE03DDC
	// RVA: 0x1E4F5C0 Offset: 0x1E4F5C0 VA: 0x1E4F5C0
	public ParticleSystem get_particleSystem() { }

	[CompilerGeneratedAttribute] // RVA: 0xE03DEC Offset: 0xE03DEC VA: 0xE03DEC
	// RVA: 0x1E4F5C8 Offset: 0x1E4F5C8 VA: 0x1E4F5C8
	private void set_particleSystem(ParticleSystem value) { }

	// RVA: 0x1E4F534 Offset: 0x1E4F534 VA: 0x1E4F534
	public void Initialize(ParticleSystem ps, uint randomSeed) { }

	// RVA: 0x1E4F5D0 Offset: 0x1E4F5D0 VA: 0x1E4F5D0
	private void SetRandomSeed() { }

	// RVA: 0x1E4F6D8 Offset: 0x1E4F6D8 VA: 0x1E4F6D8 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData data) { }

	// RVA: 0x1E4FA44 Offset: 0x1E4FA44 VA: 0x1E4FA44 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1E4FA50 Offset: 0x1E4FA50 VA: 0x1E4FA50 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1E4FA5C Offset: 0x1E4FA5C VA: 0x1E4FA5C
	public void .ctor() { }
}

// Namespace: UnityEngine.Timeline
