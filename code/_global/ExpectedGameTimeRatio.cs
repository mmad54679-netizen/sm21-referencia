// namespace: (global)
// kind: class
// source: dump.cs lines 486864-486890

public abstract class ExpectedGameTimeRatio // TypeDefIndex: 9468
{
	// Fields
	private PlayerData _playerData; // 0x10

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract float GetMinExpectedGameTimeRatio(ePlayerSquadStatus status);

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract float GetMaxExpectedGameTimeRatio(ePlayerSquadStatus status);

	// RVA: 0x16CC054 Offset: 0x16CC054 VA: 0x16CC054
	public void .ctor(PlayerData playerData) { }

	// RVA: 0x16CC080 Offset: 0x16CC080 VA: 0x16CC080
	public float CalculateMinExpectedGameTimeRatio(ePlayerSquadStatus status, bool useHiddenAttrs = True) { }

	// RVA: 0x16CC17C Offset: 0x16CC17C VA: 0x16CC17C
	public float CalculateMaxExpectedGameTimeRatio(ePlayerSquadStatus status, bool useHiddenAttrs = True) { }

	// RVA: 0x16CC12C Offset: 0x16CC12C VA: 0x16CC12C
	private float GetGameTimeRatioLeeway() { }
}

// Namespace: 
