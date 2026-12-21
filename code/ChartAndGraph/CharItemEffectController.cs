// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576485-576541

public class CharItemEffectController : MonoBehaviour // TypeDefIndex: 11645
{
	// Fields
	private List<ChartItemEffect> mEffects; // 0x18
	private Transform mParent; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE49F64 Offset: 0xE49F64 VA: 0xE49F64
	private bool <WorkOnParent>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE49F74 Offset: 0xE49F74 VA: 0xE49F74
	private bool <InitialScale>k__BackingField; // 0x29
	private Vector3 mInitialScale; // 0x2C

	// Properties
	internal bool WorkOnParent { get; set; }
	internal bool InitialScale { get; set; }
	protected Transform Parent { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE652D0 Offset: 0xE652D0 VA: 0xE652D0
	// RVA: 0x1D5CA04 Offset: 0x1D5CA04 VA: 0x1D5CA04
	internal bool get_WorkOnParent() { }

	[CompilerGeneratedAttribute] // RVA: 0xE652E0 Offset: 0xE652E0 VA: 0xE652E0
	// RVA: 0x1D5CA0C Offset: 0x1D5CA0C VA: 0x1D5CA0C
	internal void set_WorkOnParent(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE652F0 Offset: 0xE652F0 VA: 0xE652F0
	// RVA: 0x1D5CA18 Offset: 0x1D5CA18 VA: 0x1D5CA18
	internal bool get_InitialScale() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65300 Offset: 0xE65300 VA: 0xE65300
	// RVA: 0x1D5CA20 Offset: 0x1D5CA20 VA: 0x1D5CA20
	internal void set_InitialScale(bool value) { }

	// RVA: 0x1D5CA2C Offset: 0x1D5CA2C VA: 0x1D5CA2C
	protected Transform get_Parent() { }

	// RVA: 0x1D5CACC Offset: 0x1D5CACC VA: 0x1D5CACC
	public void .ctor() { }

	// RVA: 0x1D5CB48 Offset: 0x1D5CB48 VA: 0x1D5CB48
	private void Start() { }

	// RVA: 0x1D5CB84 Offset: 0x1D5CB84 VA: 0x1D5CB84
	private void OnTransformParentChanged() { }

	// RVA: 0x1D5CBC0 Offset: 0x1D5CBC0 VA: 0x1D5CBC0
	private void Update() { }

	// RVA: 0x1D5CF74 Offset: 0x1D5CF74 VA: 0x1D5CF74
	public void Unregister(ChartItemEffect effect) { }

	// RVA: 0x1D5D00C Offset: 0x1D5D00C VA: 0x1D5D00C
	public void Register(ChartItemEffect effect) { }
}

// Namespace: ChartAndGraph
