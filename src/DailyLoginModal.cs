using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DailyLoginModal : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__21_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CAwake_003Eb__21_0()
		{
			throw null;
		}
	}

	private const string DateFormat = "dd-MM-yyyy";

	private const int NumCells = 31;

	private const int MaxRewardDays = 25;

	private Transform calendar;

	private Transform rewards;

	private Transform rewardsList;

	private Transform loadingPanel;

	private List<Transform> injectedPrefabsPool;

	private GameObject prefabLoggedInDay;

	private GameObject prefabLoggedInActiveDay;

	private GameObject prefabMissedDay;

	private GameObject prefabBlankDay;

	private Text title;

	private Text rewardTitle;

	private Text daysLoggedInText;

	private Button closeButton;

	private Image progressBar;

	private List<int> claimedDays;

	private int claimedDaysCount;

	private DateTime currentDate;

	private Dictionary<string, DailyLoginRewardsContents> rewardsData;

	public static bool DebugMode;

	public void Awake()
	{
		throw null;
	}

	public void Start()
	{
		throw null;
	}

	public static bool LaunchIfRequired()
	{
		throw null;
	}

	private void StartServerRequest()
	{
		throw null;
	}

	private void NewServerUpdateReceived(bool newRewardReceived)
	{
		throw null;
	}

	private void AnalyticsHandler(bool newRewardReceived)
	{
		throw null;
	}

	private void ProcessRequiredData()
	{
		throw null;
	}

	private void SetStaticTexts()
	{
		throw null;
	}

	private void DrawRewardTexts()
	{
		throw null;
	}

	private void UpdateGeneralTexts()
	{
		throw null;
	}

	public void Draw()
	{
		throw null;
	}

	private void DrawRewards()
	{
		throw null;
	}

	private void UpdateRewardTicks(int days)
	{
		throw null;
	}

	private void UpdateProgressBar(int days)
	{
		throw null;
	}

	private void ClearInjectedPrefabs()
	{
		throw null;
	}

	private void DrawDays()
	{
		throw null;
	}

	private void InjectCellAccordingToLoggedInOnDay(Transform gridCell, int cellIndex, int daysInMonth)
	{
		throw null;
	}

	private void SimulationLoadDebugPanelIfRequired()
	{
		throw null;
	}

	public DailyLoginModal()
	{
		throw null;
	}
}
