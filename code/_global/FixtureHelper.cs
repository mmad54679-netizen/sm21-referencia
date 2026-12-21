// namespace: (global)
// kind: class
// source: dump.cs lines 479199-479272

public abstract class FixtureHelper // TypeDefIndex: 9359
{
	// Fields
	protected readonly Fixture fixture; // 0x10

	// Properties
	public short homeClubId { get; }
	public short awayClubId { get; }
	public sbyte homePenalties { get; }
	public sbyte awayPenalties { get; }
	public byte homeScore { get; }
	public byte awayScore { get; }

	// Methods

	// RVA: 0x17EDE2C Offset: 0x17EDE2C VA: 0x17EDE2C
	public void .ctor(Fixture fixture) { }

	// RVA: 0x17EDE58 Offset: 0x17EDE58 VA: 0x17EDE58
	public bool IsTieBreakerRequired() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool IsRound2Legs();

	// RVA: 0x17EDEC4 Offset: 0x17EDEC4 VA: 0x17EDEC4
	public bool IsSecondLeg() { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract bool IsCupTie();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract int GetLegOneHomeScore();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract int GetLegOneAwayScore();

	// RVA: -1 Offset: -1 Slot: 8
	protected abstract bool ShouldGoToExtraTimeIfTieBreaker();

	// RVA: 0x17EDF08 Offset: 0x17EDF08 VA: 0x17EDF08
	public bool GoesToExtraTimeIfTied() { }

	// RVA: 0x17EDF48 Offset: 0x17EDF48 VA: 0x17EDF48
	public bool GoesToPenaltiesIfTied() { }

	// RVA: 0x17EDF4C Offset: 0x17EDF4C VA: 0x17EDF4C
	public bool WentToPenalties() { }

	// RVA: 0x17EDFAC Offset: 0x17EDFAC VA: 0x17EDFAC
	public short get_homeClubId() { }

	// RVA: 0x17EDFF0 Offset: 0x17EDFF0 VA: 0x17EDFF0
	public short get_awayClubId() { }

	// RVA: 0x17EE038 Offset: 0x17EE038 VA: 0x17EE038
	public sbyte get_homePenalties() { }

	// RVA: 0x17EE054 Offset: 0x17EE054 VA: 0x17EE054
	public sbyte get_awayPenalties() { }

	// RVA: 0x17EE070 Offset: 0x17EE070 VA: 0x17EE070
	public byte get_homeScore() { }

	// RVA: 0x17EE08C Offset: 0x17EE08C VA: 0x17EE08C
	public byte get_awayScore() { }

	// RVA: 0x17EE0A8 Offset: 0x17EE0A8 VA: 0x17EE0A8
	public string ownClubName() { }

	// RVA: 0x17EE178 Offset: 0x17EE178 VA: 0x17EE178
	public string oppClubName() { }
}

// Namespace: 
