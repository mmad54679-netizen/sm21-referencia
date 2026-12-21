using System;

public class PromiseTransferRequest : PlayerPromise
{
	protected override PlayerPromise MakeRequest(int playerID)
	{
		throw null;
	}

	public override PlayerPromise MakePromise(int playerID, ResponseEffectID effect)
	{
		throw null;
	}

	private DateTime GetNextSeasonStartDate(int seasonID)
	{
		throw null;
	}

	public override void SendBrokenPromiseMessage(int playerID)
	{
		throw null;
	}

	public override bool CanMakeRequest(int playerID)
	{
		throw null;
	}

	public override bool IsPromiseKept(int playerID)
	{
		throw null;
	}

	public override bool DeleteAfterCheck()
	{
		throw null;
	}

	public override ConcernType GetConcernType()
	{
		throw null;
	}

	public override ConcernReasonType GetPromiseConcernReasonType()
	{
		throw null;
	}

	public PromiseTransferRequest()
	{
		throw null;
	}
}
