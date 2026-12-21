using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpScreen : MonoBehaviour
{
	private sealed class _003CStartRewardClips_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LevelUpScreen _003C_003E4__this;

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

		public _003CStartRewardClips_003Ed__13(int _003C_003E1__state)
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

	public Text continueButtonText;

	public GameObject progressBar;

	private int maxXP;

	public Text awardedPoints;

	public Text currentManagerPoints;

	public Text boostReward;

	public Text creditsReward;

	public GameObject creditsAnim;

	public GameObject boostAnim;

	public GameObject particle;

	private void OnEnable()
	{
		throw null;
	}

	private void SetUpProgressBarData()
	{
		throw null;
	}

	private void SetUpRewardsText()
	{
		throw null;
	}

	private IEnumerator StartRewardClips()
	{
		throw null;
	}

	public LevelUpScreen()
	{
		throw null;
	}
}
