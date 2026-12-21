using System.Collections.Generic;

public class PenaltyShootout
{
	public class ScoreMissPositions
	{
		public int[][] positions;

		public int winner;

		public ScoreMissPositions()
		{
			throw null;
		}
	}

	public int[] score;

	public int[] shootoutScore;

	public List<int> winningPenTakers;

	public List<int> losingPenTakers;

	public int winningKeeper;

	public int losingKeeper;

	public int winningClubID;

	public int losingClubID;

	public int winningClubHA;

	public int losingClubHA;

	public int rand0to100;

	public int[] penNumShots;

	public int[][] penScoreMissPositions;

	public int winner;

	public PenaltyWriterCommentary penaltyWriter;

	private PenaltyShootout()
	{
		throw null;
	}

	public int[] GetPenScore(int rand0to100)
	{
		throw null;
	}

	public int[] getPenNumShots(int[] penScore, int rand0to100)
	{
		throw null;
	}

	public ScoreMissPositions getPenScoreMissPositions(int[] penScore, int[] penNumShots)
	{
		throw null;
	}

	public PenaltyWriterCommentary getPenaltyWriter()
	{
		throw null;
	}

	public void setCommentaryGenerator()
	{
		throw null;
	}

	public bool runShootout()
	{
		throw null;
	}

	public int isShootoutWinner(int firstScore, int secondScore, int firstTaken, int secondTaken)
	{
		throw null;
	}
}
