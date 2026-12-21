using System;
using System.Collections.Generic;

[Serializable]
public class Fixture
{
	public short[] clubId;

	public FixtureClub[] fixtureClubs;

	private DateTime _003CTime_003Ek__BackingField;

	private int _003CfixtureID_003Ek__BackingField;

	private bool _003CisPlayed_003Ek__BackingField;

	private int _003Cdateoffset_003Ek__BackingField;

	private int _003Ccountryid_003Ek__BackingField;

	private int _003Ccompetitiontype_003Ek__BackingField;

	private bool _003CfinalCompetitionFixture_003Ek__BackingField;

	private int _003Ccompetitionid_003Ek__BackingField;

	public sbyte[] leg1Score;

	public byte[] score;

	public sbyte[] penalty;

	private int _003Cstadiumid_003Ek__BackingField;

	private int _003Cattendance_003Ek__BackingField;

	public int roundNumber;

	public List<Goal> goal;

	public List<Assist> assist;

	public List<GameEvent> yellow;

	public List<GameEvent> red;

	public List<Injury> injury;

	public List<Sub> sub;

	private int _003Cmanofmatch_003Ek__BackingField;

	public DateTime Time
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

	public int fixtureID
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

	public bool isPlayed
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

	public int dateoffset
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

	public int countryid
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

	public int competitiontype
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

	public bool finalCompetitionFixture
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

	public int competitionid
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

	public int stadiumid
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

	public int attendance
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

	public int manofmatch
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

	public bool IsPlayed
	{
		get
		{
			throw null;
		}
	}

	public byte homeScore
	{
		get
		{
			throw null;
		}
	}

	public byte awayScore
	{
		get
		{
			throw null;
		}
	}

	public byte homePosession
	{
		get
		{
			throw null;
		}
	}

	public byte awayPosession
	{
		get
		{
			throw null;
		}
	}

	public byte homeShotsOnTarget
	{
		get
		{
			throw null;
		}
	}

	public byte awayShotsOnTarget
	{
		get
		{
			throw null;
		}
	}

	public short homePenalties
	{
		get
		{
			throw null;
		}
	}

	public short awayPenalties
	{
		get
		{
			throw null;
		}
	}

	public short homeClubId
	{
		get
		{
			throw null;
		}
	}

	public short awayClubId
	{
		get
		{
			throw null;
		}
	}

	public byte homeFormationId
	{
		get
		{
			throw null;
		}
	}

	public byte awayFormationId
	{
		get
		{
			throw null;
		}
	}

	public sbyte homePenalty
	{
		get
		{
			throw null;
		}
	}

	public sbyte awayPenalty
	{
		get
		{
			throw null;
		}
	}

	public byte homeActualScore
	{
		get
		{
			throw null;
		}
	}

	public byte awayActualScore
	{
		get
		{
			throw null;
		}
	}

	public FixturePlayer[] tm1
	{
		get
		{
			throw null;
		}
	}

	public FixturePlayer[] tm2
	{
		get
		{
			throw null;
		}
	}

	public Fixture()
	{
		throw null;
	}

	public void InitPreMatch()
	{
		throw null;
	}

	internal void CreateEventLists()
	{
		throw null;
	}

	internal void CreateClubs()
	{
		throw null;
	}

	public Fixture(Fixture fixture)
	{
		throw null;
	}

	public static bool operator ==(Fixture f1, Fixture f2)
	{
		throw null;
	}

	public static bool operator !=(Fixture f1, Fixture f2)
	{
		throw null;
	}

	public override bool Equals(object obj)
	{
		throw null;
	}

	public override int GetHashCode()
	{
		throw null;
	}

	public int goalsForPlayer(int playerID)
	{
		throw null;
	}

	public int MinsForPlayer(int playerID)
	{
		throw null;
	}

	public int PerformanceForPlayer(int playerID)
	{
		throw null;
	}

	public void addAssist(int _playerId, int _time, int _type)
	{
		throw null;
	}

	public void addGoal(Goal _Goal)
	{
		throw null;
	}

	public int addGoal(int _PlayerId, int _Time, int _Type)
	{
		throw null;
	}

	public void addInjury(int _playerId, int _time, int _length, int _type)
	{
		throw null;
	}

	public void addSub(int _playerOffId, int _playerOnId, int _time)
	{
		throw null;
	}

	public void addYellow(int _playerId, int _time)
	{
		throw null;
	}

	public int countYellowForPlayer(int _playerId)
	{
		throw null;
	}

	public void addRed(int _playerId, int _time)
	{
		throw null;
	}

	public bool IsForClub(short _clubid)
	{
		throw null;
	}

	public static byte GetFavouritesValue(short clubid)
	{
		throw null;
	}

	public static byte GetFavouritesBasedOnValue(short ManagedClubID, short clubID2)
	{
		throw null;
	}

	public static bool IsFixtureForClub(Fixture fixture, int clubid)
	{
		throw null;
	}

	public static bool IsLeague(Fixture fixture)
	{
		throw null;
	}

	public static bool IsBigMatch(Fixture fixture)
	{
		throw null;
	}

	public float GetPlayerShareOfMatch(int playerID)
	{
		throw null;
	}

	public void UpdateClubStats(int _HorA, byte _Posession, byte _ShotsOnGoal, byte _ShotsOnTarget, byte _Corners)
	{
		throw null;
	}

	public void setPosession(byte _Home, byte _Away)
	{
		throw null;
	}

	public void setClubIds(short _HomeClub, short _AwayClub)
	{
		throw null;
	}

	public void setPenalties(sbyte _home, sbyte _away)
	{
		throw null;
	}

	public void setleg1Score(sbyte _home, sbyte _away)
	{
		throw null;
	}

	public void Score(int _Which, byte _Score)
	{
		throw null;
	}

	public void HomeScore(byte _x)
	{
		throw null;
	}

	public void AwayScore(byte _x)
	{
		throw null;
	}

	public void HomeClubId(short _Id)
	{
		throw null;
	}

	public void AwayClubId(short _Id)
	{
		throw null;
	}

	public short clubid(int _Which)
	{
		throw null;
	}

	public void FormationId(int _Which, byte _formationId)
	{
		throw null;
	}

	public void addToSQL()
	{
		throw null;
	}

	public void RestoreClubsFromSQL()
	{
		throw null;
	}

	public void RestoreFromSQL()
	{
		throw null;
	}

	public void PersistSQL()
	{
		throw null;
	}

	public void ClearSQL()
	{
		throw null;
	}

	public void DebugForceResult()
	{
		throw null;
	}

	private bool WasPlayerSentOff(int playerId)
	{
		throw null;
	}

	private bool WasPlayerInjured(int playerId)
	{
		throw null;
	}

	public FixtureHelper GetFixtureHelper()
	{
		throw null;
	}

	public void PostMatch(DateTime fixturetime)
	{
		throw null;
	}

	private void ReduceMatchBans()
	{
		throw null;
	}

	public void PreFixture(DateTime fixturetime, bool replay = false)
	{
		throw null;
	}
}
