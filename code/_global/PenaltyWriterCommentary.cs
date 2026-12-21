// namespace: (global)
// kind: class
// source: dump.cs lines 447509-447582

public class PenaltyWriterCommentary // TypeDefIndex: 8557
{
	// Fields
	private List<PenaltyWriterCommentary.commentaryData> commData; // 0x10
	private List<string> errors; // 0x18
	private List<int> firstPenTakers; // 0x20
	private int firstClubID; // 0x28
	private int firstClubHA; // 0x2C
	private int firstKeeper; // 0x30
	private List<int> secondPenTakers; // 0x38
	private int secondClubID; // 0x40
	private int secondClubHA; // 0x44
	private int secondKeeper; // 0x48
	private int firstTaker; // 0x4C
	private int secondTaker; // 0x50
	private int pwcWinner; // 0x54
	private int pwcTurn; // 0x58
	private bool finished; // 0x5C

	// Methods

	// RVA: 0x12DD2E4 Offset: 0x12DD2E4 VA: 0x12DD2E4
	public PenaltyWriterCommentary.shootoutData getCommentary() { }

	// RVA: 0x12DC584 Offset: 0x12DC584 VA: 0x12DC584
	public void init(List<int> winningPenTakers, List<int> losingPenTakers, int winningKeeper, int losingKeeper, int winner, int winningClubID, int losingClubID, int[] score, int winningClubHA, int losingClubHA) { }

	// RVA: 0x12DC6A4 Offset: 0x12DC6A4 VA: 0x12DC6A4
	public void penTurnStartCallback(int turn, int firstScore, int secondScore) { }

	// RVA: 0x12DD3D8 Offset: 0x12DD3D8 VA: 0x12DD3D8
	public void penTurnHalfwayCallback(int turn, int firstScore, int secondScore) { }

	// RVA: 0x12DCB70 Offset: 0x12DCB70 VA: 0x12DCB70
	public void penTurnEndCallback(int turn, int firstScore, int secondScore) { }

	// RVA: 0x12DC80C Offset: 0x12DC80C VA: 0x12DC80C
	public void penProjectOutcomeCallback(int pos, int canBeWinner, int firstScore, int secondScore) { }

	// RVA: 0x12DD46C Offset: 0x12DD46C VA: 0x12DD46C
	public void setCommentaryGenerator() { }

	// RVA: 0x12DC85C Offset: 0x12DC85C VA: 0x12DC85C
	public void penTakeCallback(bool first, int scored) { }

	// RVA: 0x12DD3DC Offset: 0x12DD3DC VA: 0x12DD3DC
	public void addCommentaryLine(string lineType, string commentaryTexts, int taker, int keeper, int pos, int firstScore, int secondScore, int club) { }

	// RVA: 0x12DD474 Offset: 0x12DD474 VA: 0x12DD474
	public string getChanceStrings(int chanceType, string code) { }

	// RVA: 0x12DC9BC Offset: 0x12DC9BC VA: 0x12DC9BC
	public void penAfterFirstCallback(int firstScore, int secondScore) { }

	// RVA: 0x12DCA9C Offset: 0x12DCA9C VA: 0x12DCA9C
	public void penWonLostCallback(int pos, int shootoutWinner, int firstScore, int secondScore) { }

	// RVA: 0x12DCB74 Offset: 0x12DCB74 VA: 0x12DCB74
	public void penAfterSecondCallback(int firstScore, int secondScore) { }

	// RVA: 0x12DCB0C Offset: 0x12DCB0C VA: 0x12DCB0C
	public void penWonEarlyError(int finalWinningScore, int finalLosingScore, int[] targetScore) { }

	// RVA: 0x12DCC54 Offset: 0x12DCC54 VA: 0x12DCC54
	public void penCheckScore(int finalWinningScore, int finalLosingScore, int[] targetScore, int[][] penScoreMissPositions, int winner) { }

	// RVA: 0x12DD4C8 Offset: 0x12DD4C8 VA: 0x12DD4C8
	public string displayPenData(int[] penScore, int[][] penScoreMissPositions, int winner) { }

	// RVA: 0x12DB4C0 Offset: 0x12DB4C0 VA: 0x12DB4C0
	public void .ctor() { }
}

// Namespace: 
