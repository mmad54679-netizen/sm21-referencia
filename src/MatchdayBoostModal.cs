using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MatchdayBoostModal : MonoBehaviour
{
	private sealed class _003CPauseAnimating_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float time;

		public MatchdayBoostModal _003C_003E4__this;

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

		public _003CPauseAnimating_003Ed__21(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public MatchdayBoostModal _003C_003E4__this;

		public int idx;

		public int boostCost;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal void _003CSetRewardBoostButton_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public MatchdayBoostModal _003C_003E4__this;

		public int idx;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}

		internal void _003CSetRewardVideoButton_003Eb__0()
		{
			throw null;
		}
	}

	private MatchdayBoost matchdayBoost;

	private bool startAnimating;

	private float[] startRating;

	private float[] endRating;

	private float[][] startAttributes;

	private float[][] endAttributes;

	private int numPlayers;

	private Transform cardContainer;

	private Transform[] cardHolders;

	private GameObject[] playerRatingStar;

	private GameObject[] playerAttributesPanel;

	private bool[] selectedPlayers;

	private float t;

	private float duration;

	private double lerpedRating;

	private double lerpedAttribute;

	private Color lerpedColour;

	private Color finalColour;

	private void Start()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private IEnumerator PauseAnimating(float time)
	{
		throw null;
	}

	private void RestartAnimations()
	{
		throw null;
	}

	public void DrawPlayers(MatchdayBoost matchdayBoost)
	{
		throw null;
	}

	public void HandleRewardVideoCompleted()
	{
		throw null;
	}

	public void HandleBoostCompleted()
	{
		throw null;
	}

	private void MarkClickedBoostAsCompletedVideo()
	{
		throw null;
	}

	private void MarkClickedBoostAsCompletedBoost()
	{
		throw null;
	}

	private void SetButtonComplete(int index)
	{
		throw null;
	}

	private void InitAnimationPlayerRatings()
	{
		throw null;
	}

	private void FillPlayerCard(PlayerCard playerCard, int playerId)
	{
		throw null;
	}

	private void FillBoostAmount(Text text, float boostAmount)
	{
		throw null;
	}

	private void SetRewardBoostButton(GameObject rewardBoostButton, int idx)
	{
		throw null;
	}

	private void SetRewardVideoButton(GameObject rewardVideoButton, int idx)
	{
		throw null;
	}

	private void SetCloseModalButton()
	{
		throw null;
	}

	private void ContinueFromModal()
	{
		throw null;
	}

	public MatchdayBoostModal()
	{
		throw null;
	}

	private void _003CSetCloseModalButton_003Eb__34_0()
	{
		throw null;
	}
}
