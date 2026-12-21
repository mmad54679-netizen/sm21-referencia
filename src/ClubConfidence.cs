using System;
using System.Collections.Generic;

public class ClubConfidence
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Predicate<ClubConfidenceConstants.ConfidenceHighlight> _003C_003E9__25_0;

		public static Predicate<ClubConfidenceConstants.ConfidenceHighlight> _003C_003E9__25_1;

		public static Predicate<ClubConfidenceConstants.ConfidenceHighlight> _003C_003E9__26_0;

		public static Predicate<ClubConfidenceConstants.ConfidenceHighlight> _003C_003E9__26_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CAddBoardHighlight_003Eb__25_0(ClubConfidenceConstants.ConfidenceHighlight i)
		{
			throw null;
		}

		internal bool _003CAddBoardHighlight_003Eb__25_1(ClubConfidenceConstants.ConfidenceHighlight i)
		{
			throw null;
		}

		internal bool _003CAddFanHighlight_003Eb__26_0(ClubConfidenceConstants.ConfidenceHighlight i)
		{
			throw null;
		}

		internal bool _003CAddFanHighlight_003Eb__26_1(ClubConfidenceConstants.ConfidenceHighlight i)
		{
			throw null;
		}
	}

	private int _003CBoardConfidence_003Ek__BackingField;

	private int _003CFanConfidence_003Ek__BackingField;

	private int _003CCurrentFormPoints_003Ek__BackingField;

	private int _003CManagerRating_003Ek__BackingField;

	public List<ClubConfidenceConstants.ConfidenceHighlight> BoardHighlights;

	public List<ClubConfidenceConstants.ConfidenceHighlight> FanHighlights;

	public DateTime BoardConfidenceMonth;

	public List<DebugConfidenceData> DebugConfidenceData;

	private int numClubs;

	private int numTopClubs;

	private int numTopMidClubs;

	private int numLowMidClubs;

	public int BoardConfidence
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public int FanConfidence
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public int CurrentFormPoints
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public int ManagerRating
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public static string GetHighlightString(ClubConfidenceConstants.ConfidenceHighlight highlight)
	{
		throw null;
	}

	private void AddBoardHighlight(ClubConfidenceConstants.ConfidenceHighlight highlight)
	{
		throw null;
	}

	private void AddFanHighlight(ClubConfidenceConstants.ConfidenceHighlight highlight)
	{
		throw null;
	}

	private void LimitManagerRating()
	{
		throw null;
	}

	public int GetManagerRating()
	{
		throw null;
	}

	private void LimitBoardConfidence()
	{
		throw null;
	}

	public void CalculateWinCompBoardConfidence(int compID)
	{
		throw null;
	}

	public void CalculateObjectivesCompleteBoardConfidence(ClubObjectiveLength length)
	{
		throw null;
	}

	public void CalculateObjectivesFailedBoardConfidence(ClubObjectiveLength length)
	{
		throw null;
	}

	internal void CalculatePostMatchBoardConfidence(Matchday.MatchResult result, short userClubID, short oppClubID)
	{
		throw null;
	}

	public void CalculateBoardConfidenceMonthly()
	{
		throw null;
	}

	private void SetChallengeTitleBoardConfidence()
	{
		throw null;
	}

	private void SetPlayoffBoardConfidence()
	{
		throw null;
	}

	private void SetTopHalfBoardConfidence()
	{
		throw null;
	}

	private void SetMidTableBoardConfidence()
	{
		throw null;
	}

	private void SetRelegationBoardConfidence()
	{
		throw null;
	}

	public void CalculateFanConfidence()
	{
		throw null;
	}

	private void SetChallengeTitleFanConfidence()
	{
		throw null;
	}

	private void SetPlayoffFanConfidence()
	{
		throw null;
	}

	private void SetTopHalfFanConfidence()
	{
		throw null;
	}

	private void SetMidTableFanConfidence()
	{
		throw null;
	}

	private void SetAvoidRelegationFanConfidence()
	{
		throw null;
	}

	private void GetCurrentForm()
	{
		throw null;
	}

	public ClubConfidence()
	{
		throw null;
	}
}
