// namespace: Obi
// kind: class
// source: dump.cs lines 402571-402705

public abstract class ObiClothBase : ObiActor // TypeDefIndex: 7409
{
	// Fields
	[SerializeField] // RVA: 0xE26780 Offset: 0xE26780 VA: 0xE26780
	protected bool m_SelfCollisions; // 0x80
	[SerializeField] // RVA: 0xE26790 Offset: 0xE26790 VA: 0xE26790
	protected bool _distanceConstraintsEnabled; // 0x81
	[SerializeField] // RVA: 0xE267A0 Offset: 0xE267A0 VA: 0xE267A0
	protected float _stretchingScale; // 0x84
	[SerializeField] // RVA: 0xE267B0 Offset: 0xE267B0 VA: 0xE267B0
	protected float _stretchCompliance; // 0x88
	[SerializeField] // RVA: 0xE267C0 Offset: 0xE267C0 VA: 0xE267C0
	[RangeAttribute] // RVA: 0xE267C0 Offset: 0xE267C0 VA: 0xE267C0
	protected float _maxCompression; // 0x8C
	[SerializeField] // RVA: 0xE26800 Offset: 0xE26800 VA: 0xE26800
	protected bool _bendConstraintsEnabled; // 0x90
	[SerializeField] // RVA: 0xE26810 Offset: 0xE26810 VA: 0xE26810
	protected float _bendCompliance; // 0x94
	[SerializeField] // RVA: 0xE26820 Offset: 0xE26820 VA: 0xE26820
	[RangeAttribute] // RVA: 0xE26820 Offset: 0xE26820 VA: 0xE26820
	protected float _maxBending; // 0x98
	[SerializeField] // RVA: 0xE26864 Offset: 0xE26864 VA: 0xE26864
	protected bool _aerodynamicsEnabled; // 0x9C
	[SerializeField] // RVA: 0xE26874 Offset: 0xE26874 VA: 0xE26874
	protected float _drag; // 0xA0
	[SerializeField] // RVA: 0xE26884 Offset: 0xE26884 VA: 0xE26884
	protected float _lift; // 0xA4
	[HideInInspector] // RVA: 0xE26894 Offset: 0xE26894 VA: 0xE26894
	protected int trianglesOffset; // 0xA8

	// Properties
	public abstract ObiClothBlueprintBase clothBlueprintBase { get; }
	public bool selfCollisions { get; set; }
	public bool distanceConstraintsEnabled { get; set; }
	public float stretchingScale { get; set; }
	public float stretchCompliance { get; set; }
	public float maxCompression { get; set; }
	public bool bendConstraintsEnabled { get; set; }
	public float bendCompliance { get; set; }
	public float maxBending { get; set; }
	public bool aerodynamicsEnabled { get; set; }
	public float drag { get; set; }
	public float lift { get; set; }
	public override bool usesCustomExternalForces { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 31
	public abstract ObiClothBlueprintBase get_clothBlueprintBase();

	// RVA: 0x1989A04 Offset: 0x1989A04 VA: 0x1989A04
	public bool get_selfCollisions() { }

	// RVA: 0x1989A0C Offset: 0x1989A0C VA: 0x1989A0C
	public void set_selfCollisions(bool value) { }

	// RVA: 0x1989A3C Offset: 0x1989A3C VA: 0x1989A3C
	public bool get_distanceConstraintsEnabled() { }

	// RVA: 0x1989A44 Offset: 0x1989A44 VA: 0x1989A44
	public void set_distanceConstraintsEnabled(bool value) { }

	// RVA: 0x1989A74 Offset: 0x1989A74 VA: 0x1989A74
	public float get_stretchingScale() { }

	// RVA: 0x1989A7C Offset: 0x1989A7C VA: 0x1989A7C
	public void set_stretchingScale(float value) { }

	// RVA: 0x1989A9C Offset: 0x1989A9C VA: 0x1989A9C
	public float get_stretchCompliance() { }

	// RVA: 0x1989AA4 Offset: 0x1989AA4 VA: 0x1989AA4
	public void set_stretchCompliance(float value) { }

	// RVA: 0x1989ABC Offset: 0x1989ABC VA: 0x1989ABC
	public float get_maxCompression() { }

	// RVA: 0x1989AC4 Offset: 0x1989AC4 VA: 0x1989AC4
	public void set_maxCompression(float value) { }

	// RVA: 0x1989AE4 Offset: 0x1989AE4 VA: 0x1989AE4
	public bool get_bendConstraintsEnabled() { }

	// RVA: 0x1989AEC Offset: 0x1989AEC VA: 0x1989AEC
	public void set_bendConstraintsEnabled(bool value) { }

	// RVA: 0x1989B18 Offset: 0x1989B18 VA: 0x1989B18
	public float get_bendCompliance() { }

	// RVA: 0x1989B20 Offset: 0x1989B20 VA: 0x1989B20
	public void set_bendCompliance(float value) { }

	// RVA: 0x1989B34 Offset: 0x1989B34 VA: 0x1989B34
	public float get_maxBending() { }

	// RVA: 0x1989B3C Offset: 0x1989B3C VA: 0x1989B3C
	public void set_maxBending(float value) { }

	// RVA: 0x1989B5C Offset: 0x1989B5C VA: 0x1989B5C
	public bool get_aerodynamicsEnabled() { }

	// RVA: 0x1989B64 Offset: 0x1989B64 VA: 0x1989B64
	public void set_aerodynamicsEnabled(bool value) { }

	// RVA: 0x1989B90 Offset: 0x1989B90 VA: 0x1989B90
	public float get_drag() { }

	// RVA: 0x1989B98 Offset: 0x1989B98 VA: 0x1989B98
	public void set_drag(float value) { }

	// RVA: 0x1989BAC Offset: 0x1989BAC VA: 0x1989BAC
	public float get_lift() { }

	// RVA: 0x1989BB4 Offset: 0x1989BB4 VA: 0x1989BB4
	public void set_lift(float value) { }

	// RVA: 0x1989BD4 Offset: 0x1989BD4 VA: 0x1989BD4 Slot: 14
	public override bool get_usesCustomExternalForces() { }

	// RVA: 0x19897EC Offset: 0x19897EC VA: 0x19897EC Slot: 24
	public override void LoadBlueprint(ObiSolver solver) { }

	// RVA: 0x1989BDC Offset: 0x1989BDC VA: 0x1989BDC Slot: 25
	public override void UnloadBlueprint(ObiSolver solver) { }

	// RVA: 0x1989EC0 Offset: 0x1989EC0 VA: 0x1989EC0 Slot: 32
	public virtual void UpdateDeformableTriangles() { }

	// RVA: 0x19899D4 Offset: 0x19899D4 VA: 0x19899D4
	protected void .ctor() { }
}

// Namespace: Obi
[AddComponentMenu] // RVA: 0xE25624 Offset: 0xE25624 VA: 0xE25624
[RequireComponent] // RVA: 0xE25624 Offset: 0xE25624 VA: 0xE25624
