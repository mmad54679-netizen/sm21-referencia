using System;
using System.Collections;
using System.Collections.Generic;

public class PromiseSquadStatusNotNeeded : PlayerPromise
{
	private sealed class _003CDrawPlayerModal_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int playerID;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CDrawPlayerModal_003Ed__4(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	protected override PlayerPromise MakeRequest(int playerID)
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

	private IEnumerator DrawPlayerModal(int playerID)
	{
		throw null;
	}

	public override bool CanMakeRequest(int playerID)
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

	public PromiseSquadStatusNotNeeded()
	{
		throw null;
	}
}
