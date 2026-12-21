using System.Collections.Generic;

public class PenaltyWriterCommentary
{
	public class commentaryData
	{
		public string type;

		public string text;

		public int pos;

		public int turn;

		public int score1;

		public int score2;

		public int club;

		public int team;

		public int p1;

		public int k;

		public commentaryData()
		{
			throw null;
		}
	}

	public class shootoutData
	{
		public string type;

		public List<commentaryData> lines;

		public string team;

		public int firstClub;

		public int secondClub;

		public shootoutData()
		{
			throw null;
		}
	}

	public class PenaltyTaker
	{
		public int id;

		public string forename;

		public string surname;

		public string clubname;

		public PenaltyTaker()
		{
			throw null;
		}
	}

	private List<commentaryData> commData;

	private List<string> errors;

	private List<int> firstPenTakers;

	private int firstClubID;

	private int firstClubHA;

	private int firstKeeper;

	private List<int> secondPenTakers;

	private int secondClubID;

	private int secondClubHA;

	private int secondKeeper;

	private int firstTaker;

	private int secondTaker;

	private int pwcWinner;

	private int pwcTurn;

	private bool finished;

	public shootoutData getCommentary()
	{
		throw null;
	}

	public void init(List<int> winningPenTakers, List<int> losingPenTakers, int winningKeeper, int losingKeeper, int winner, int winningClubID, int losingClubID, int[] score, int winningClubHA, int losingClubHA)
	{
		throw null;
	}

	public void penTurnStartCallback(int turn, int firstScore, int secondScore)
	{
		throw null;
	}

	public void penTurnHalfwayCallback(int turn, int firstScore, int secondScore)
	{
		throw null;
	}

	public void penTurnEndCallback(int turn, int firstScore, int secondScore)
	{
		throw null;
	}

	public void penProjectOutcomeCallback(int pos, int canBeWinner, int firstScore, int secondScore)
	{
		throw null;
	}

	public void setCommentaryGenerator()
	{
		throw null;
	}

	public void penTakeCallback(bool first, int scored)
	{
		throw null;
	}

	public void addCommentaryLine(string lineType, string commentaryTexts, int taker, int keeper, int pos, int firstScore, int secondScore, int club)
	{
		throw null;
	}

	public string getChanceStrings(int chanceType, string code)
	{
		throw null;
	}

	public void penAfterFirstCallback(int firstScore, int secondScore)
	{
		throw null;
	}

	public void penWonLostCallback(int pos, int shootoutWinner, int firstScore, int secondScore)
	{
		throw null;
	}

	public void penAfterSecondCallback(int firstScore, int secondScore)
	{
		throw null;
	}

	public void penWonEarlyError(int finalWinningScore, int finalLosingScore, int[] targetScore)
	{
		throw null;
	}

	public void penCheckScore(int finalWinningScore, int finalLosingScore, int[] targetScore, int[][] penScoreMissPositions, int winner)
	{
		throw null;
	}

	public string displayPenData(int[] penScore, int[][] penScoreMissPositions, int winner)
	{
		throw null;
	}

	public PenaltyWriterCommentary()
	{
		throw null;
	}
}
