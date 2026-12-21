// namespace: (global)
// kind: class
// source: dump.cs lines 506951-506977

public class ManagerTrait // TypeDefIndex: 9833
{
	// Fields
	public int TraitID; // 0x10
	public string TraitName; // 0x18
	public ManagerType Type; // 0x20
	public ManagerTraitArea Area; // 0x24
	public ManagerTraitAffect Affect; // 0x28
	public bool Obtained; // 0x2C
	public bool BaseTrait; // 0x2D
	public int LevelCount; // 0x30
	public List<ManagerTraitLevel> Levels; // 0x38

	// Methods

	// RVA: 0x137F844 Offset: 0x137F844 VA: 0x137F844
	public float GetAffectAmount(int level) { }

	// RVA: 0x137F924 Offset: 0x137F924 VA: 0x137F924
	public string GetAffectAmountString(int level) { }

	// RVA: 0x137FA28 Offset: 0x137FA28 VA: 0x137FA28
	public void .ctor() { }
}

// Namespace: 
[Serializable]
