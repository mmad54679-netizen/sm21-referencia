// namespace: Obi
// kind: class
// source: dump.cs lines 413051-413139

public class ObiStitcher : MonoBehaviour // TypeDefIndex: 7649
{
	// Fields
	[SerializeField] // RVA: 0xE27D44 Offset: 0xE27D44 VA: 0xE27D44
	[HideInInspector] // RVA: 0xE27D44 Offset: 0xE27D44 VA: 0xE27D44
	private List<ObiStitcher.Stitch> stitches; // 0x18
	[SerializeField] // RVA: 0xE27D7C Offset: 0xE27D7C VA: 0xE27D7C
	[HideInInspector] // RVA: 0xE27D7C Offset: 0xE27D7C VA: 0xE27D7C
	private ObiActor actor1; // 0x20
	[SerializeField] // RVA: 0xE27DB4 Offset: 0xE27DB4 VA: 0xE27DB4
	[HideInInspector] // RVA: 0xE27DB4 Offset: 0xE27DB4 VA: 0xE27DB4
	private ObiActor actor2; // 0x28
	[HideInInspector] // RVA: 0xE27DEC Offset: 0xE27DEC VA: 0xE27DEC
	public ObiNativeIntList particleIndices; // 0x30
	[HideInInspector] // RVA: 0xE27DFC Offset: 0xE27DFC VA: 0xE27DFC
	public ObiNativeFloatList stiffnesses; // 0x38
	[HideInInspector] // RVA: 0xE27E0C Offset: 0xE27E0C VA: 0xE27E0C
	public ObiNativeFloatList lambdas; // 0x40
	private IStitchConstraintsBatchImpl m_BatchImpl; // 0x48
	private bool inSolver; // 0x50

	// Properties
	public ObiActor Actor1 { get; set; }
	public ObiActor Actor2 { get; set; }
	public int StitchCount { get; }
	public IEnumerable<ObiStitcher.Stitch> Stitches { get; }

	// Methods

	// RVA: 0x1C8A368 Offset: 0x1C8A368 VA: 0x1C8A368
	public void set_Actor1(ObiActor value) { }

	// RVA: 0x1C8A6D0 Offset: 0x1C8A6D0 VA: 0x1C8A6D0
	public ObiActor get_Actor1() { }

	// RVA: 0x1C8A6D8 Offset: 0x1C8A6D8 VA: 0x1C8A6D8
	public void set_Actor2(ObiActor value) { }

	// RVA: 0x1C8A784 Offset: 0x1C8A784 VA: 0x1C8A784
	public ObiActor get_Actor2() { }

	// RVA: 0x1C8A78C Offset: 0x1C8A78C VA: 0x1C8A78C
	public int get_StitchCount() { }

	// RVA: 0x1C8A7DC Offset: 0x1C8A7DC VA: 0x1C8A7DC
	public IEnumerable<ObiStitcher.Stitch> get_Stitches() { }

	// RVA: 0x1C8A574 Offset: 0x1C8A574 VA: 0x1C8A574
	private void RegisterActor(ObiActor actor) { }

	// RVA: 0x1C8A414 Offset: 0x1C8A414 VA: 0x1C8A414
	private void UnregisterActor(ObiActor actor) { }

	// RVA: 0x1C8A9B4 Offset: 0x1C8A9B4 VA: 0x1C8A9B4
	public void OnEnable() { }

	// RVA: 0x1C8A9E0 Offset: 0x1C8A9E0 VA: 0x1C8A9E0
	public void OnDisable() { }

	// RVA: 0x1C8AA0C Offset: 0x1C8AA0C VA: 0x1C8AA0C
	public int AddStitch(int particle1, int particle2) { }

	// RVA: 0x1C8AAF0 Offset: 0x1C8AAF0 VA: 0x1C8AAF0
	public void RemoveStitch(int index) { }

	// RVA: 0x1C8AB78 Offset: 0x1C8AB78 VA: 0x1C8AB78
	public void Clear() { }

	// RVA: 0x1C8A99C Offset: 0x1C8A99C VA: 0x1C8A99C
	private void Actor_OnBlueprintUnloaded(ObiActor actor, ObiActorBlueprint blueprint) { }

	// RVA: 0x1C8A834 Offset: 0x1C8A834 VA: 0x1C8A834
	private void Actor_OnBlueprintLoaded(ObiActor actor, ObiActorBlueprint blueprint) { }

	// RVA: 0x1C8B0FC Offset: 0x1C8B0FC VA: 0x1C8B0FC
	private void AddToSolver(ObiSolver solver) { }

	// RVA: 0x1C8AF2C Offset: 0x1C8AF2C VA: 0x1C8AF2C
	private void RemoveFromSolver(ObiSolver solver) { }

	// RVA: 0x1C8ABD8 Offset: 0x1C8ABD8 VA: 0x1C8ABD8
	public void PushDataToSolver() { }

	// RVA: 0x1C8B2D8 Offset: 0x1C8B2D8 VA: 0x1C8B2D8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
