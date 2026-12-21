using System;
using System.Collections;
using System.Collections.Generic;

public class ScheduleIterator
{
	private sealed class _003CGetNextFixture_003Ed__4 : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public ScheduleIterator _003C_003E4__this;

		private int _003Ci_003E5__2;

		private int _003Cj_003E5__3;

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

		public _003CGetNextFixture_003Ed__4(int _003C_003E1__state)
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

		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private FixtureSetList fixtureSetList;

	private DateTime startingAt;

	public ScheduleIterator(FixtureSetList fixtureSetList)
	{
		throw null;
	}

	public ScheduleIterator(FixtureSetList fixtureSetList, DateTime startingAt)
	{
		throw null;
	}

	public IEnumerable GetNextFixture()
	{
		throw null;
	}
}
