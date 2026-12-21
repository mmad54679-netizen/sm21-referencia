using System.Collections.Generic;

public class cMatchStats
{
	public cSoccerEngine soccerEngine;

	public SeFixtureInfo.SeFixtureInfoData fixtureInfo;

	public bool hasChanges;

	public float time;

	public List<cDomination> domination;

	public Dictionary<float, int> timingEvents;

	private bool timingEventsChanged;

	public Dictionary<string, cTeamStats> teams;

	public cPlayerStats createPlayerStatsEntry()
	{
		throw null;
	}

	public void initPlayerStats(cTeamStats teamStats)
	{
		throw null;
	}

	public void init(cSoccerEngine soccerEngine)
	{
		throw null;
	}

	private float toClockTime(float time, bool FTclamp = true)
	{
		throw null;
	}

	public void registerTimingEvent(float time, int type)
	{
		throw null;
	}

	public void updatePossession(string homeAway, float timeOnBall)
	{
		throw null;
	}

	public void updateFitness(string homeAway, int playerID, float fitness)
	{
		throw null;
	}

	public void updateShootout(string[] order, int[] score)
	{
		throw null;
	}

	public void updatePerf(string homeAway, int playerID, float perf)
	{
		throw null;
	}

	public void registerGoal(string homeAway, string scorerTeam, int playerID, int goalType, float time, string assistHomeAway, int assistPlayerID, int prevAction)
	{
		throw null;
	}

	public void registerInjury(string homeAway, int playerID, int injType, int injLen, float time)
	{
		throw null;
	}

	public void registerCard(string homeAway, int playerID, string cardType, float time)
	{
		throw null;
	}

	public void registerSub(string homeAway, int playerOn, int PlayerOff, float time)
	{
		throw null;
	}

	public void registerEvent(string homeAway, int playerID, string type)
	{
		throw null;
	}

	public cMatchStats()
	{
		throw null;
	}
}
