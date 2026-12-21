using System;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeScreen : MonoBehaviour
{
	private enum RewardType
	{
		Bronze,
		Silver,
		Gold
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Predicate<ChallengeRewards> _003C_003E9__7_0;

		public static Predicate<ChallengeRewards> _003C_003E9__7_1;

		public static Predicate<ChallengeRewards> _003C_003E9__7_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CStart_003Eb__7_0(ChallengeRewards x)
		{
			throw null;
		}

		internal bool _003CStart_003Eb__7_1(ChallengeRewards x)
		{
			throw null;
		}

		internal bool _003CStart_003Eb__7_2(ChallengeRewards x)
		{
			throw null;
		}
	}

	private GameObject challengeInfoPanel;

	private GameObject progressPanel;

	private Sprite ratingFull;

	private Sprite ratingEmpty;

	private bool initialised;

	private ChallengeRewards[] rewards;

	private void Start()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void InitScreen()
	{
		throw null;
	}

	private void InitRewards()
	{
		throw null;
	}

	private void InitMainObjective()
	{
		throw null;
	}

	private void InitOptionalObjectives()
	{
		throw null;
	}

	private void InitProgress()
	{
		throw null;
	}

	private void GetProgressImage(Image image)
	{
		throw null;
	}

	private string GetProgressString(int historyIndex)
	{
		throw null;
	}

	private void SetDifficultyRating(GameObject ratingBar, int difficulty)
	{
		throw null;
	}

	public ChallengeScreen()
	{
		throw null;
	}
}
