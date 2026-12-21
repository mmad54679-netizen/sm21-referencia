using System;
using UnityEngine;
using UnityEngine.UI;

public class BoardScreen : MonoBehaviour
{
	public enum TabView
	{
		Board,
		JobOffers
	}

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public short club;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal void _003CInitJobVacancies_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass35_1
	{
		public string clubName;

		public GameObject jobRow;

		public _003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__2;

		public _003C_003Ec__DisplayClass35_1()
		{
			throw null;
		}

		internal void _003CInitJobVacancies_003Eb__0()
		{
			throw null;
		}

		internal void _003CInitJobVacancies_003Eb__2()
		{
			throw null;
		}
	}

	public static BoardScreen Instance;

	private Transform objectivesContainer;

	private Transform leftPanel;

	private Transform rightPanel;

	private Transform compContainer;

	private Transform financeContainer;

	private Transform clubGrowthContainer;

	private Transform compShortTerm;

	private Transform compLongTerm;

	private Transform financeShortTerm;

	private Transform financeLongTerm;

	private Transform clubGrowthShortTerm;

	private Transform clubGrowthLongTerm;

	private Transform fanConfidenceContainer;

	private Transform boardConfidenceContainer;

	private Transform fanConfidenceRating;

	private Transform boardConfidenceRating;

	private Transform feedbackBoard;

	private Transform feedbackFan;

	private Sprite ratingFull;

	private Sprite ratingEmpty;

	private Sprite thumbsUp;

	private Sprite thumbsDown;

	public static bool NewObjectives;

	private bool initialised;

	private Transform jobOffersContainer;

	private GameObject jobOfferRowContainer;

	private GameObject jobOffersRow;

	private GameObject noJobsRow;

	private Button boardTab;

	private Button jobOffersTab;

	private void Awake()
	{
		throw null;
	}

	private void InitTranslation()
	{
		throw null;
	}

	public void ChangeView(TabView view)
	{
		throw null;
	}

	private void InitJobVacancies()
	{
		throw null;
	}

	private void ClearJobVacancies()
	{
		throw null;
	}

	private void InitBoard()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void InitObjectives()
	{
		throw null;
	}

	private void SetNoObjectiveUI()
	{
		throw null;
	}

	private Transform GetObjectiveTranform(ClubObjectiveType type, ClubObjectiveLength length)
	{
		throw null;
	}

	private void SetNoObjectiveUI(Transform objectiveTransform)
	{
		throw null;
	}

	private void InitBoardConfidence()
	{
		throw null;
	}

	private void InitFanConfidence()
	{
		throw null;
	}

	private void InitFeedback()
	{
		throw null;
	}

	private void SetThumbImage(Image image, ClubConfidenceConstants.ConfidenceHighlight highlight)
	{
		throw null;
	}

	private void UpdateObjectives()
	{
		throw null;
	}

	public BoardScreen()
	{
		throw null;
	}

	static BoardScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__32_0()
	{
		throw null;
	}

	private void _003CAwake_003Eb__32_1()
	{
		throw null;
	}
}
