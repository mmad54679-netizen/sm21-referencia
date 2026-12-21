using System;
using System.Collections.Generic;

public class InjuredPlayers
{
	public Dictionary<int, InjuredPlayer> Injuries;

	public Dictionary<int, List<InjuredPlayer>> InjuriesThisSeason;

	public Dictionary<int, List<InjuredPlayer>> InjuriesCompleted;

	public void AddPlayerInjury(int playerId, DateTime startDate, DateTime endDate, int type)
	{
		throw null;
	}

	public bool ReduceInjuryLength(int playerId, int NumDays)
	{
		throw null;
	}

	public void Process()
	{
		throw null;
	}

	public void ClearSeasonHistory()
	{
		throw null;
	}

	public bool isRecovered(int playerId)
	{
		throw null;
	}

	public void Recovered(int playerId)
	{
		throw null;
	}

	public void AddInjuryToCompletedList(int playerId, InjuredPlayer injury)
	{
		throw null;
	}

	public void AddInjuryToSeasonList(int playerId, InjuredPlayer injury)
	{
		throw null;
	}

	public void Persist()
	{
		throw null;
	}

	public InjuredPlayers()
	{
		throw null;
	}
}
