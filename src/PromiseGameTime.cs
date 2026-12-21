using System;

public class PromiseGameTime : PlayerPromise
{
	private const int TwoMonthsToCorrect = 60;

	private const int SixMonthsToCorrect = 180;

	public override bool CanMakeRequest(int playerID)
	{
		throw null;
	}

	protected override PlayerPromise MakeRequest(int playerID)
	{
		throw null;
	}

	private void MakeGameTimeRequest(int playerID)
	{
		throw null;
	}

	private void MakeTransferRequest()
	{
		throw null;
	}

	public override PlayerPromise MakePromise(int playerID, ResponseEffectID effect)
	{
		throw null;
	}

	public override bool IsPromiseKept(int playerID)
	{
		throw null;
	}

	public override void SendBrokenPromiseMessage(int playerID)
	{
		throw null;
	}

	private DateTime GetSeasonEndDate(short clubID)
	{
		throw null;
	}

	public override ConcernReasonType GetPromiseConcernReasonType()
	{
		throw null;
	}

	public override ConcernType GetConcernType()
	{
		throw null;
	}

	public override bool DeleteAfterCheck()
	{
		throw null;
	}

	public PromiseGameTime()
	{
		throw null;
	}
}
