using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScheduleScreen : MonoBehaviour
{
	private sealed class _003CSetScrollPosition_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ScheduleScreen _003C_003E4__this;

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

		public _003CSetScrollPosition_003Ed__7(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public ClubScheduleInfo scheduleItem;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal void _003CdrawScheduleRows_003Eb__0()
		{
			throw null;
		}

		internal void _003CdrawScheduleRows_003Eb__1()
		{
			throw null;
		}

		internal void _003CdrawScheduleRows_003Eb__2()
		{
			throw null;
		}

		internal void _003CdrawScheduleRows_003Eb__3()
		{
			throw null;
		}

		internal void _003CdrawScheduleRows_003Eb__4()
		{
			throw null;
		}

		internal void _003CdrawScheduleRows_003Eb__5()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public ScheduleScreen _003C_003E4__this;

		public int nextMonth;

		public int prevMonth;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CsetMonthArrowOnclicks_003Eb__0()
		{
			throw null;
		}

		internal void _003CsetMonthArrowOnclicks_003Eb__1()
		{
			throw null;
		}
	}

	private static GameObject SelectedRow;

	public Sprite leagueTicket;

	public Sprite contCompTicket;

	public Sprite friendlyTicket;

	private GameObject scheduleScreen;

	public bool isModal;

	public void drawScheduleScreen(short clubid = 0)
	{
		throw null;
	}

	private IEnumerator SetScrollPosition()
	{
		throw null;
	}

	private void drawScheduleRows(List<ClubScheduleInfo> schedule, int theMonth, int viewingClubId)
	{
		throw null;
	}

	private void setMonthArrowOnclicks(int currentMonth)
	{
		throw null;
	}

	private void removeScheduleRows()
	{
		throw null;
	}

	public void switchMonths(int theMonth)
	{
		throw null;
	}

	public void drawFixtureDetails(ClubScheduleInfo scheduleItem)
	{
		throw null;
	}

	private Sprite GetTicketImage(int compType)
	{
		throw null;
	}

	public ScheduleScreen()
	{
		throw null;
	}
}
