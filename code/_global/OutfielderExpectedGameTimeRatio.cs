// namespace: (global)
// kind: class
// source: dump.cs lines 486923-486944

public class OutfielderExpectedGameTimeRatio : ExpectedGameTimeRatio // TypeDefIndex: 9471
{
	// Fields
	private const float KeyPlayerExpectedRatio = 0.8;
	private const float FirstTeamPlayerExpectedRatio = 0.65;
	private const float RotationPlayerExpectedRatio = 0.33;
	private const float BackupPlayerExpectedRatio = 0.15;
	private const float DefaultExpectedRatio = 0;

	// Methods

	// RVA: 0x12A0B04 Offset: 0x12A0B04 VA: 0x12A0B04
	public void .ctor(PlayerData playerData) { }

	// RVA: 0x12A0B0C Offset: 0x12A0B0C VA: 0x12A0B0C Slot: 4
	protected override float GetMinExpectedGameTimeRatio(ePlayerSquadStatus status) { }

	// RVA: 0x12A0B30 Offset: 0x12A0B30 VA: 0x12A0B30 Slot: 5
	protected override float GetMaxExpectedGameTimeRatio(ePlayerSquadStatus status) { }
}

// Namespace: 
