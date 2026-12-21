// namespace: (global)
// kind: class
// source: dump.cs lines 479297-479329

public class CupFixtureHelper : FixtureHelper // TypeDefIndex: 9361
{
	// Fields
	private readonly Cup cup; // 0x18
	private readonly byte fixTurnIx; // 0x20
	private readonly byte fixRoundNum; // 0x21
	private readonly bool isRound2Legs; // 0x22

	// Methods

	// RVA: 0x16815B4 Offset: 0x16815B4 VA: 0x16815B4
	public void .ctor(Fixture fixture) { }

	// RVA: 0x1681638 Offset: 0x1681638 VA: 0x1681638 Slot: 4
	public override bool IsRound2Legs() { }

	// RVA: 0x1681640 Offset: 0x1681640 VA: 0x1681640 Slot: 5
	public override bool IsCupTie() { }

	// RVA: 0x1681648 Offset: 0x1681648 VA: 0x1681648 Slot: 6
	public override int GetLegOneHomeScore() { }

	// RVA: 0x1681684 Offset: 0x1681684 VA: 0x1681684 Slot: 7
	public override int GetLegOneAwayScore() { }

	// RVA: 0x16816C4 Offset: 0x16816C4 VA: 0x16816C4 Slot: 8
	protected override bool ShouldGoToExtraTimeIfTieBreaker() { }

	// RVA: 0x1681628 Offset: 0x1681628 VA: 0x1681628
	private bool IsRoundMultiLegged() { }
}

// Namespace: 
