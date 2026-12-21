// namespace: (global)
// kind: class
// source: dump.cs lines 447449-447495

public class PenaltyShootout // TypeDefIndex: 8555
{
	// Fields
	public int[] score; // 0x10
	public int[] shootoutScore; // 0x18
	public List<int> winningPenTakers; // 0x20
	public List<int> losingPenTakers; // 0x28
	public int winningKeeper; // 0x30
	public int losingKeeper; // 0x34
	public int winningClubID; // 0x38
	public int losingClubID; // 0x3C
	public int winningClubHA; // 0x40
	public int losingClubHA; // 0x44
	public int rand0to100; // 0x48
	public int[] penNumShots; // 0x50
	public int[][] penScoreMissPositions; // 0x58
	public int winner; // 0x60
	public PenaltyWriterCommentary penaltyWriter; // 0x68

	// Methods

	// RVA: 0x12DB350 Offset: 0x12DB350 VA: 0x12DB350
	private void .ctor() { }

	// RVA: 0x12DC0E8 Offset: 0x12DC0E8 VA: 0x12DC0E8
	public int[] GetPenScore(int rand0to100) { }

	// RVA: 0x12DB558 Offset: 0x12DB558 VA: 0x12DB558
	public int[] getPenNumShots(int[] penScore, int rand0to100) { }

	// RVA: 0x12DB868 Offset: 0x12DB868 VA: 0x12DB868
	public PenaltyShootout.ScoreMissPositions getPenScoreMissPositions(int[] penScore, int[] penNumShots) { }

	// RVA: 0x12DC224 Offset: 0x12DC224 VA: 0x12DC224
	public PenaltyWriterCommentary getPenaltyWriter() { }

	// RVA: 0x12DC22C Offset: 0x12DC22C VA: 0x12DC22C
	public void setCommentaryGenerator() { }

	// RVA: 0x12DC234 Offset: 0x12DC234 VA: 0x12DC234
	public bool runShootout() { }

	// RVA: 0x12DC7D8 Offset: 0x12DC7D8 VA: 0x12DC7D8
	public int isShootoutWinner(int firstScore, int secondScore, int firstTaken, int secondTaken) { }
}

// Namespace: 
