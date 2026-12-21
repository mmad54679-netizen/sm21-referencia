using System;
using System.Collections;
using System.Collections.Generic;

namespace CielaSpike;

public class Task : IEnumerator
{
	private enum RunningState
	{
		Init,
		RunningAsync,
		PendingYield,
		ToBackground,
		RunningSync,
		CancellationRequested,
		Done,
		Error
	}

	private sealed class _003CWait_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Task _003C_003E4__this;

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

		public _003CWait_003Ed__19(int _003C_003E1__state)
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

	private object _003CCurrent_003Ek__BackingField;

	private readonly IEnumerator _innerRoutine;

	private RunningState _state;

	private RunningState _previousState;

	private object _pendingCurrent;

	private Exception _003CException_003Ek__BackingField;

	public object Current
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public TaskState State
	{
		get
		{
			throw null;
		}
	}

	public Exception Exception
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public bool MoveNext()
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public Task(IEnumerator routine)
	{
		throw null;
	}

	public void Cancel()
	{
		throw null;
	}

	public IEnumerator Wait()
	{
		throw null;
	}

	private void GotoState(RunningState state)
	{
		throw null;
	}

	private void SetPendingCurrentObject(object current)
	{
		throw null;
	}

	private bool OnMoveNext()
	{
		throw null;
	}

	private void MoveNextAsync()
	{
		throw null;
	}

	private void BackgroundRunner(object state)
	{
		throw null;
	}

	private void MoveNextUnity()
	{
		throw null;
	}
}
