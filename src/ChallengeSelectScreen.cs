using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeSelectScreen : MonoBehaviour
{
	public enum ChallengeSelectView
	{
		Challenges,
		Achievements
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public List<int> challengeIDsCompleted;

		public ChallengeData challenge;

		public int challengeIndex;

		public ChallengeSelectScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal bool _003CPopulateMainChallengeList_003Eb__1(MainChallenge c)
		{
			throw null;
		}

		internal void _003CPopulateMainChallengeList_003Eb__2()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ChallengeCompleted, int> _003C_003E9__25_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CPopulateMainChallengeList_003Eb__25_0(ChallengeCompleted c)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public ChallengeData challengeData;

		public _003C_003Ec__DisplayClass26_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass26_1
	{
		public int i;

		public _003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass26_1()
		{
			throw null;
		}

		internal bool _003CPopulateChallengeList_003Eb__0(ChallengeCompleted item)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public MainChallenge challengeData;

		public ChallengeSelectScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal bool _003CPopulateDifficultys_003Eb__0(ChallengeRewards x)
		{
			throw null;
		}

		internal bool _003CPopulateDifficultys_003Eb__1(ChallengeRewards x)
		{
			throw null;
		}

		internal bool _003CPopulateDifficultys_003Eb__2(ChallengeRewards x)
		{
			throw null;
		}

		internal bool _003CPopulateDifficultys_003Eb__3(ChallengeRewards x)
		{
			throw null;
		}

		internal void _003CPopulateDifficultys_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003CStartChallenge_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChallengeSelectScreen _003C_003E4__this;

		public int countryCode;

		public short clubID;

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

		public _003CStartChallenge_003Ed__32(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public MainChallenge challengeData;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal bool _003CPopulateCompletedChallenges_003Eb__0(ChallengeCompleted c)
		{
			throw null;
		}

		internal bool _003CPopulateCompletedChallenges_003Eb__1(ChallengeCompleted c)
		{
			throw null;
		}
	}

	private Text title;

	private Text listHeader;

	private Button backButton;

	private Button completedToggleButton;

	private GameObject challengeCategoryScreen;

	private GameObject mainChallengeList;

	private GameObject challengeDifficultyContainer;

	private GameObject challengeDifficultyList;

	private GameObject mainChallengeRow;

	private GameObject challengeCompletedList;

	private GameObject challengeCompletedContainer;

	public MainChallenge challengeDifficultySelected;

	public ChallengeData challengeDataSelected;

	public string challengeIDSelected;

	private int challengeIndexSelected;

	private short countryCodeSelected;

	private Sprite ratingFull;

	private Sprite ratingEmpty;

	private ChallengeSelectView view;

	private void Awake()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void LaunchChallengeSelectScreen()
	{
		throw null;
	}

	private void ChangeView()
	{
		throw null;
	}

	private void ChangeView(ChallengeSelectView challengeSelectView)
	{
		throw null;
	}

	private void PopulateMainChallengeList()
	{
		throw null;
	}

	public void PopulateChallengeList(GameObject categoryScreen, ChallengeData challengeData, int challengeID)
	{
		throw null;
	}

	private void PopulateDifficultys(ChallengeData challenge)
	{
		throw null;
	}

	private void SetDifficultyRating(GameObject ratingBar, int difficulty)
	{
		throw null;
	}

	private void SelectChallenge(int challengeIndex)
	{
		throw null;
	}

	private void PopulateChosenCountries(int countryCode)
	{
		throw null;
	}

	public void LaunchChallenge()
	{
		throw null;
	}

	public IEnumerator StartChallenge(short clubID, int countryCode)
	{
		throw null;
	}

	private void SetTrophyAwardUI(MainChallenge challenge, GameObject trophyContainer, int trophyAwarded)
	{
		throw null;
	}

	private void PopulateCompletedChallenges(ChallengeData challenge)
	{
		throw null;
	}

	public ChallengeSelectScreen()
	{
		throw null;
	}

	private void _003CLaunchChallengeSelectScreen_003Eb__22_0()
	{
		throw null;
	}

	private void _003CLaunchChallengeSelectScreen_003Eb__22_1()
	{
		throw null;
	}
}
