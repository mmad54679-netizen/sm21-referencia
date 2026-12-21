using System;
using System.Collections.Generic;

public class TrainingManager
{
	public List<Training.TrainingSession> Sessions;

	public Training.TrainingSession ManagerTraitSession;

	public DateTime LastSessionDate;

	public int SessionCount;

	private int SessionCap;

	public TrainingReportSummary LastReportSummary;

	public List<TrainingPlayerChanges> PlayerChanges;

	public Dictionary<int, DateTime> ImprovedPlayers;

	public static int TrainingCreditStartCost;

	public int TrainingCreditCost;

	public bool UsedRewardAd;

	public int TotalGameTime;

	public float CapacityPen;

	public int DebugYouthTraining;

	public TrainingManager()
	{
		throw null;
	}

	public static void CalcTotalGameTime()
	{
		throw null;
	}

	public static void CalcCapacityPen()
	{
		throw null;
	}

	public static bool HasUsedRewardAd()
	{
		throw null;
	}

	public static void SetUsedRewardAd(bool used)
	{
		throw null;
	}

	public static void AddImprovedPlayer(int playerID)
	{
		throw null;
	}

	public bool IsTrainingAvailable()
	{
		throw null;
	}

	public bool CanAddSession()
	{
		throw null;
	}

	public int GetSessionCap()
	{
		throw null;
	}

	public bool SessionAtLimit(Training.TrainingSession sel)
	{
		throw null;
	}

	public void AddSession(Training.TrainingSession sessionType, int index)
	{
		throw null;
	}

	public void RemoveSession(int index)
	{
		throw null;
	}

	public void EmptySessions()
	{
		throw null;
	}

	public void SetDrillsAvailable()
	{
		throw null;
	}

	public void ResetSessions()
	{
		throw null;
	}

	public static int[] GetIncreaseAmounts()
	{
		throw null;
	}

	public int GetFitnessIncrease()
	{
		throw null;
	}

	static TrainingManager()
	{
		throw null;
	}
}
