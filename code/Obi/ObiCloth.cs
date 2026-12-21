// namespace: Obi
// kind: class
// source: dump.cs lines 402475-402570

public class ObiCloth : ObiClothBase // TypeDefIndex: 7408
{
	// Fields
	[SerializeField] // RVA: 0xE266CC Offset: 0xE266CC VA: 0xE266CC
	protected ObiClothBlueprint m_ClothBlueprint; // 0xB0
	[SerializeField] // RVA: 0xE266DC Offset: 0xE266DC VA: 0xE266DC
	protected bool _volumeConstraintsEnabled; // 0xB8
	[SerializeField] // RVA: 0xE266EC Offset: 0xE266EC VA: 0xE266EC
	protected float _compressionCompliance; // 0xBC
	[SerializeField] // RVA: 0xE266FC Offset: 0xE266FC VA: 0xE266FC
	protected float _pressure; // 0xC0
	[SerializeField] // RVA: 0xE2670C Offset: 0xE2670C VA: 0xE2670C
	protected bool _tetherConstraintsEnabled; // 0xC4
	[SerializeField] // RVA: 0xE2671C Offset: 0xE2671C VA: 0xE2671C
	protected float _tetherCompliance; // 0xC8
	[SerializeField] // RVA: 0xE2672C Offset: 0xE2672C VA: 0xE2672C
	[RangeAttribute] // RVA: 0xE2672C Offset: 0xE2672C VA: 0xE2672C
	protected float _tetherScale; // 0xCC
	[SerializeField] // RVA: 0xE26770 Offset: 0xE26770 VA: 0xE26770
	protected ObiClothRenderer m_renderer; // 0xD0

	// Properties
	public override ObiActorBlueprint blueprint { get; }
	public override ObiClothBlueprintBase clothBlueprintBase { get; }
	public bool volumeConstraintsEnabled { get; set; }
	public float compressionCompliance { get; set; }
	public float pressure { get; set; }
	public bool tetherConstraintsEnabled { get; set; }
	public float tetherCompliance { get; set; }
	public float tetherScale { get; set; }
	public ObiClothBlueprint clothBlueprint { get; set; }

	// Methods

	// RVA: 0x1989600 Offset: 0x1989600 VA: 0x1989600 Slot: 15
	public override ObiActorBlueprint get_blueprint() { }

	// RVA: 0x1989608 Offset: 0x1989608 VA: 0x1989608 Slot: 31
	public override ObiClothBlueprintBase get_clothBlueprintBase() { }

	// RVA: 0x1989610 Offset: 0x1989610 VA: 0x1989610
	public bool get_volumeConstraintsEnabled() { }

	// RVA: 0x1989618 Offset: 0x1989618 VA: 0x1989618
	public void set_volumeConstraintsEnabled(bool value) { }

	// RVA: 0x198964C Offset: 0x198964C VA: 0x198964C
	public float get_compressionCompliance() { }

	// RVA: 0x1989654 Offset: 0x1989654 VA: 0x1989654
	public void set_compressionCompliance(float value) { }

	// RVA: 0x1989668 Offset: 0x1989668 VA: 0x1989668
	public float get_pressure() { }

	// RVA: 0x1989670 Offset: 0x1989670 VA: 0x1989670
	public void set_pressure(float value) { }

	// RVA: 0x1989690 Offset: 0x1989690 VA: 0x1989690
	public bool get_tetherConstraintsEnabled() { }

	// RVA: 0x1989698 Offset: 0x1989698 VA: 0x1989698
	public void set_tetherConstraintsEnabled(bool value) { }

	// RVA: 0x19896C4 Offset: 0x19896C4 VA: 0x19896C4
	public float get_tetherCompliance() { }

	// RVA: 0x19896CC Offset: 0x19896CC VA: 0x19896CC
	public void set_tetherCompliance(float value) { }

	// RVA: 0x19896E0 Offset: 0x19896E0 VA: 0x19896E0
	public float get_tetherScale() { }

	// RVA: 0x19896E8 Offset: 0x19896E8 VA: 0x19896E8
	public void set_tetherScale(float value) { }

	// RVA: 0x1989708 Offset: 0x1989708 VA: 0x1989708
	public ObiClothBlueprint get_clothBlueprint() { }

	// RVA: 0x1989710 Offset: 0x1989710 VA: 0x1989710
	public void set_clothBlueprint(ObiClothBlueprint value) { }

	// RVA: 0x19897C8 Offset: 0x19897C8 VA: 0x19897C8 Slot: 24
	public override void LoadBlueprint(ObiSolver solver) { }

	// RVA: 0x198996C Offset: 0x198996C VA: 0x198996C Slot: 18
	protected override void OnValidate() { }

	// RVA: 0x19898D8 Offset: 0x19898D8 VA: 0x19898D8
	private void SetupRuntimeConstraints() { }

	// RVA: 0x1989994 Offset: 0x1989994 VA: 0x1989994
	public void .ctor() { }
}

// Namespace: Obi
