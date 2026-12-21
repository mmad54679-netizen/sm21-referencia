using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClubZoneReportScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public ClubZoneReportScreen _003C_003E4__this;

		public GameObject sponsorBox;

		public Sponsor sponsor;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}

		internal void _003CDrawSponsor_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public ClubZoneReportScreen _003C_003E4__this;

		public Sponsor sponsor;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CDrawExpandBox_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CReSetAnimators_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClubZoneReportScreen _003C_003E4__this;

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

		public _003CReSetAnimators_003Ed__14(int _003C_003E1__state)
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

	public List<Animator> traitsAnimators;

	public void DrawScreen()
	{
		throw null;
	}

	private void SetBlockersAndButton(bool on)
	{
		throw null;
	}

	private void DrawCurrentSponsor(bool displayFlyingCash = false)
	{
		throw null;
	}

	private void DrawAvailableSponsors()
	{
		throw null;
	}

	private void DrawSponsor(GameObject sponsorBox, Sponsor sponsor)
	{
		throw null;
	}

	public static string GetSponsorAmountPerTime(Sponsor sponsor)
	{
		throw null;
	}

	private void DrawExpandBox(GameObject sponsorBox, Sponsor sponsor)
	{
		throw null;
	}

	private void SignDeal(Sponsor sponsor)
	{
		throw null;
	}

	private void SendSignDealMessage()
	{
		throw null;
	}

	public static string GetTimePaidString(Sponsor.PaymentType type)
	{
		throw null;
	}

	public static bool ShouldGenerateSponsors()
	{
		throw null;
	}

	public static void GenerateSponsors()
	{
		throw null;
	}

	public void CloseOpenTraitBox(Animator traitAnim)
	{
		throw null;
	}

	private IEnumerator ReSetAnimators()
	{
		throw null;
	}

	public ClubZoneReportScreen()
	{
		throw null;
	}
}
