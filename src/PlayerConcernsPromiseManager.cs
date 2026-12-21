using System;
using System.Collections.Generic;

public class PlayerConcernsPromiseManager : PlayerConcern
{
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public ConcernType concernType;

		public _003C_003Ec__DisplayClass26_0()
		{
			throw null;
		}

		internal bool _003CShouldCreateMessage_003Eb__0(PlayerPromise x)
		{
			throw null;
		}
	}

	private static readonly (int, int) MinMax;

	private static readonly (int, int) MoraleMultiplier;

	private List<PlayerPromise> _003CRequestList_003Ek__BackingField;

	private List<PlayerPromise> _003CPromiseList_003Ek__BackingField;

	private List<PlayerPromise> _003CBrokenPromiseList_003Ek__BackingField;

	public List<PlayerPromise> RequestList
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

	public List<PlayerPromise> PromiseList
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

	public List<PlayerPromise> BrokenPromiseList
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

	public static void ConcernChanged(int playerID, PlayerConcern playerConcern, int concernChange)
	{
		throw null;
	}

	public static void ConcernMessageAnswered(int playerID, PlayerPromise playerPromise, ResponseEffectID effect)
	{
		throw null;
	}

	public bool HasPromiseGracePeriod(ConcernType concernType)
	{
		throw null;
	}

	public void CheckOnPromises(int playerID, ConcernType concernType)
	{
		throw null;
	}

	public void SetResultForPromises(int playerID, ConcernType concernType, bool hasConcern)
	{
		throw null;
	}

	private PlayerPromise GetConcernRequest(Type promiseType)
	{
		throw null;
	}

	private void RemoveConcernRequest(Type promiseType)
	{
		throw null;
	}

	public void Process(int playerID)
	{
		throw null;
	}

	private void RemoveExpiredRequests()
	{
		throw null;
	}

	private void RemoveExpiredPromises(int playerID)
	{
		throw null;
	}

	private void RemoveExpiredBrokenPromises(int playerID)
	{
		throw null;
	}

	private void AddToBrokenPromiseList(int playerID, PlayerPromise promise)
	{
		throw null;
	}

	public bool ShouldCreateMessage(ConcernType concernType)
	{
		throw null;
	}

	public override string GetReasonTextID(int playerID)
	{
		throw null;
	}

	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned)
	{
		throw null;
	}

	public override int GetMinValue()
	{
		throw null;
	}

	public override int GetMaxValue()
	{
		throw null;
	}

	public override ConcernType GetConcernType()
	{
		throw null;
	}

	protected void Debug(int playerID)
	{
		throw null;
	}

	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	public PlayerConcernsPromiseManager()
	{
		throw null;
	}

	static PlayerConcernsPromiseManager()
	{
		throw null;
	}
}
