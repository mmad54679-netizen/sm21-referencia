using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RateAppManager : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__7_1;

		public static UnityAction _003C_003E9__7_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CStart_003Eb__7_1()
		{
			throw null;
		}

		internal void _003CStart_003Eb__7_2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public int rating;

		public RateAppManager _003C_003E4__this;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal void _003CEnableStars_003Eb__0()
		{
			throw null;
		}
	}

	public static int currentRating;

	public GameObject[] whiteStars;

	public GameObject[] goldStars;

	private Button rateAppBtn;

	private Button dontAskBtn;

	private Button remindMeBtn;

	private const int rateFeedbackLimit = 4;

	private void Start()
	{
		throw null;
	}

	private void EnableStars()
	{
		throw null;
	}

	public void ChangeRating(int newRating)
	{
		throw null;
	}

	private void HandleButtonInput()
	{
		throw null;
	}

	private void RedirectBasedOnRating()
	{
		throw null;
	}

	private bool ShouldTakeToRate()
	{
		throw null;
	}

	private void RedirectToFeedback()
	{
		throw null;
	}

	public void RedirectUserToRate()
	{
		throw null;
	}

	public void DontAskAgain()
	{
		throw null;
	}

	public RateAppManager()
	{
		throw null;
	}

	static RateAppManager()
	{
		throw null;
	}

	private void _003CStart_003Eb__7_0()
	{
		throw null;
	}
}
