using System.Collections.Generic;

public class UnattachedPlayerManager
{
	private readonly RespawnPlayerManager _003CrespawnPlayerManager_003Ek__BackingField;

	private readonly FreeAgentManager _003CfreeAgentManager_003Ek__BackingField;

	internal RespawnPlayerManager respawnPlayerManager
	{
		get
		{
			throw null;
		}
	}

	internal FreeAgentManager freeAgentManager
	{
		get
		{
			throw null;
		}
	}

	internal void AddToRespawnList(int playerId)
	{
		throw null;
	}

	internal void RemovePlayer(int playerId)
	{
		throw null;
	}

	internal void RebuildLists()
	{
		throw null;
	}

	internal void givePlayersToSmallSquads(short clubId)
	{
		throw null;
	}

	internal void TrySignRespawn(short clubId)
	{
		throw null;
	}

	internal void TrySignFromList(List<int> list, Club club, PlayerSquad squad, short clubId, int bidAmount)
	{
		throw null;
	}

	public List<int> UnattachedPlayersForClub(short clubId)
	{
		throw null;
	}

	internal void RebuildAssociationList(List<short> partnerClubs, short assocId)
	{
		throw null;
	}

	public UnattachedPlayerManager()
	{
		throw null;
	}
}
