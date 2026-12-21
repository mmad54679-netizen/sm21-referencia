using System;
using System.Collections.Generic;

public abstract class PlayerPromise
{
	public enum PlayerPromiseStatus
	{
		Request,
		Promise,
		BrokenPromise
	}

	public PlayerPromiseStatus Status;

	public float Amount;

	public DateTime DeadlineDate;

	public DateTime ExpiryDate;

	public List<PromiseResponseOption> Options;

	public abstract bool CanMakeRequest(int playerID);

	protected abstract PlayerPromise MakeRequest(int playerID);

	public abstract PlayerPromise MakePromise(int playerID, ResponseEffectID effect);

	public abstract bool IsPromiseKept(int playerID);

	public abstract void SendBrokenPromiseMessage(int playerID);

	public abstract ConcernReasonType GetPromiseConcernReasonType();

	public abstract ConcernType GetConcernType();

	public abstract bool DeleteAfterCheck();

	public PlayerPromise CreateRequest(int playerID)
	{
		throw null;
	}

	protected void ConvertToPromise(float promiseAmount, DateTime deadline, DateTime expiry)
	{
		throw null;
	}

	public PromiseResponseOption GetSelectedOption(ResponseEffectID effect)
	{
		throw null;
	}

	protected void AddOption(ResponseEffectID effect, float value = 0f)
	{
		throw null;
	}

	public bool RandomChanceOfReducingConcern(double chance)
	{
		throw null;
	}

	protected PlayerPromise()
	{
		throw null;
	}
}
