using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineWithData
{
	private sealed class _003CRun_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CoroutineWithData _003C_003E4__this;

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

		public _003CRun_003Ed__7(int _003C_003E1__state)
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

	private Coroutine _003Ccoroutine_003Ek__BackingField;

	public object result;

	private IEnumerator target;

	public Coroutine coroutine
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

	public CoroutineWithData(MonoBehaviour owner, IEnumerator target)
	{
		throw null;
	}

	private IEnumerator Run()
	{
		throw null;
	}
}
