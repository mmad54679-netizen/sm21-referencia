using System.Collections.Generic;

public class cSquad
{
	public class cTestRes
	{
		public bool success;

		public string reason;

		public cTestRes()
		{
			throw null;
		}
	}

	public class cPendingRes
	{
		public bool success;

		public cTestRes swapResult;

		public cTestRes instResult;

		public List<int>[] subs;

		public List<int>[] swaps;

		public List<int> lineUp;

		public int instChanges;

		public bool hasChanges;

		public cPendingRes()
		{
			throw null;
		}
	}

	public class cInstChange
	{
		public cInstChange()
		{
			throw null;
		}
	}

	public class cChanges
	{
		public bool success;

		public cTestRes swapResult;

		public cTestRes instResult;

		public bool hasChanges;

		public cChanges()
		{
			throw null;
		}
	}

	public SeFixtureInfo.SeFixtureInfoTeamData teamInfo;

	public string homeAway;

	public int startingFormation;

	public cSquadPlayer[] starting;

	public List<cTactics> timeline;

	public float time;

	public int currentFormation;

	public int[] currentLineUp;

	public cInstructions currentInst;

	public cTactics pendingChanges;

	public int numSubsMade;

	public bool hasChanges;

	public int numStart;

	public int numSubs;

	public int totalPlayers;

	public int subsPermitted;

	public bool isAI;

	public cSoccerEngine soccerEngine;

	public cSquad(string homeAway, SeFixtureInfo.SeFixtureInfoTeamData teamInfo, cSoccerEngine soccerEngine = null)
	{
		throw null;
	}

	public void update(float t)
	{
		throw null;
	}

	public cInstructions getCurrentInst()
	{
		throw null;
	}

	public cPendingRes testPendingInstructions()
	{
		throw null;
	}

	public void clearPendingChanges()
	{
		throw null;
	}

	public bool hasPendingInstructions()
	{
		throw null;
	}

	public bool isAvailable(int playerNum)
	{
		throw null;
	}

	public bool playerExists(int playerNum)
	{
		throw null;
	}

	public List<int> getPlayersOnPitch()
	{
		throw null;
	}

	public void addFitnessEvent(int playerNum, float time, float fitness)
	{
		throw null;
	}

	public void init(cMatchSetup setup)
	{
		throw null;
	}

	public void clearFutureTimeline(float t)
	{
		throw null;
	}

	public cInstructions getCurrentInstStringKeys()
	{
		throw null;
	}

	public cInstructions instructionDataFromStringKeys(cInstructions instructionData)
	{
		throw null;
	}

	public cInstructions instructionDataToStringKeys(cInstructions instructionData)
	{
		throw null;
	}

	public cInstructions createInstructionData(cInstructions overrides)
	{
		throw null;
	}

	public cSquadPlayer createStartingData()
	{
		throw null;
	}

	public float getFitness(int playerNum)
	{
		throw null;
	}

	public void invalidateFuture(float t)
	{
		throw null;
	}

	public cInjuryData createInjuryData()
	{
		throw null;
	}

	public cTactics getPrevTimelineEntry(float time)
	{
		throw null;
	}

	public cTactics createTimelineData(float time)
	{
		throw null;
	}

	public void sendOff(int playerNum, float time)
	{
		throw null;
	}

	public void giveWarning(int playerNum, float time)
	{
		throw null;
	}

	public bool giveYC(int playerNum, float time)
	{
		throw null;
	}

	public void injure(int playerNum, float time, int id, float injLen)
	{
		throw null;
	}

	public bool usedAllSubs()
	{
		throw null;
	}

	public bool isSentOff(int playerNum)
	{
		throw null;
	}

	public bool isSubbedOff(int playerNum)
	{
		throw null;
	}

	public List<float> getYCs(int playerNum)
	{
		throw null;
	}

	public bool isOffInjured(int playerNum)
	{
		throw null;
	}

	public bool isValidKeeperPos(int pos)
	{
		throw null;
	}

	public bool isValidOutfieldPos(int pos)
	{
		throw null;
	}

	public int getChangesFromInstructionData(cInstructions currentInst, cInstructions reqInst)
	{
		throw null;
	}

	private bool PlayerRolesEqual(cInstructions current, cInstructions reqInst)
	{
		throw null;
	}

	public List<int>[] getSubsFromSwapData(int[] currentLineUp, int[] swapData)
	{
		throw null;
	}

	public List<int>[] getOnPitchSwaps(int[] currentLineUp, int[] swapData)
	{
		throw null;
	}

	public cTactics getPendingChangesStringKeys()
	{
		throw null;
	}

	public cChanges doPendingInstructions(float time)
	{
		throw null;
	}

	public cChanges requestChanges(cTactics changes, float time, bool force = false)
	{
		throw null;
	}

	public cChanges _requestChangesInternal(cTactics changes, float time, bool force)
	{
		throw null;
	}

	public cTestRes _testInst(cInstructions instData)
	{
		throw null;
	}

	public cTestRes _testSwaps(int[] swapData)
	{
		throw null;
	}

	public cTestRes _doInst(cInstructions instData, float time)
	{
		throw null;
	}

	public cTestRes _doSwaps(int[] swapData, float time)
	{
		throw null;
	}
}
