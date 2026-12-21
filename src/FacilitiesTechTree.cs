using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class FacilitiesTechTree : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public FacilitiesTechTree _003C_003E4__this;

		public int unlockCost;

		public FacilityLevel nextLevel;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CInitCreditAndVideoButton_003Eb__0()
		{
			throw null;
		}

		internal void _003CInitCreditAndVideoButton_003Eb__1()
		{
			throw null;
		}

		internal void _003CInitCreditAndVideoButton_003Eb__2()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__12_3;

		public static UnityAction _003C_003E9__16_0;

		public static UnityAction _003C_003E9__26_0;

		public static UnityAction _003C_003E9__26_1;

		public static Action _003C_003E9__37_0;

		public static Action _003C_003E9__38_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CInitCreditAndVideoButton_003Eb__12_3()
		{
			throw null;
		}

		internal void _003CInitUpgradeButton_003Eb__16_0()
		{
			throw null;
		}

		internal void _003CDrawBalanceAndCredits_003Eb__26_0()
		{
			throw null;
		}

		internal void _003CDrawBalanceAndCredits_003Eb__26_1()
		{
			throw null;
		}

		internal void _003CUnlockForCredits_003Eb__37_0()
		{
			throw null;
		}

		internal void _003CFinishNowFacilityUpgradeCallback_003Eb__38_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public FacilitiesTechTree _003C_003E4__this;

		public FacilityLevel nextLevel;

		public _003C_003Ec__DisplayClass16_0()
		{
			throw null;
		}

		internal void _003CInitUpgradeButton_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public FacilitiesTechTree _003C_003E4__this;

		public FacilityLevel nextLevel;

		public int facilityID;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal void _003CShowConfirmPanel_003Eb__0()
		{
			throw null;
		}

		internal void _003CShowConfirmPanel_003Eb__1()
		{
			throw null;
		}
	}

	private GameObject screen;

	private GameObject container;

	private int facilityID;

	public GameObject RowToRedraw;

	public FacilityLevel ItemToRedraw;

	public FacilityLevel PurchasedFacility;

	public bool needToRefresh;

	public Sprite star;

	private bool ConfirmPanelTrans;

	private int UpgradeCost;

	public void DrawUpgradeModal(GameObject container, int facilityID)
	{
		throw null;
	}

	private void InitButtons()
	{
		throw null;
	}

	private void InitCreditAndVideoButton()
	{
		throw null;
	}

	private void SetUnlockDateText()
	{
		throw null;
	}

	private void SetFullyUpgraded()
	{
		throw null;
	}

	private void ToggleButtons(bool upgradeAvailable)
	{
		throw null;
	}

	private void InitUpgradeButton(GameObject upgradeBtn, FacilityLevel nextLevel)
	{
		throw null;
	}

	private void SetUpgradeCost()
	{
		throw null;
	}

	private int GetClubZoneUpgradeCost()
	{
		throw null;
	}

	private void DrawNextLevelUpgrades()
	{
		throw null;
	}

	private bool ShowStar(int upgrade)
	{
		throw null;
	}

	private void HideUnfilledRows(int start)
	{
		throw null;
	}

	private void DeleteOldRows(GameObject container)
	{
		throw null;
	}

	private void DrawNextLevel()
	{
		throw null;
	}

	private void FillStars(GameObject starContainer, float level)
	{
		throw null;
	}

	public static void DrawCurrentLevelPanel(GameObject currentLevelPanel, int facilityID)
	{
		throw null;
	}

	private static void DrawBalanceAndCredits(GameObject currencybar)
	{
		throw null;
	}

	public static void DrawTopPanelLevels(GameObject currentLevelPanel, int facilityID)
	{
		throw null;
	}

	private static void DrawClubZoneTopPanel(GameObject currentLevelPanel, int facilityID)
	{
		throw null;
	}

	private static void DrawTrainingTopPanel(GameObject currentLevelPanel, int facilityID)
	{
		throw null;
	}

	private static void DrawScoutingTopPanel(GameObject currentLevelPanel, int facilityID)
	{
		throw null;
	}

	private static void DrawYouthTopPanel(GameObject currentLevelPanel, int facilityID)
	{
		throw null;
	}

	public static void FillLevel(GameObject container, int level)
	{
		throw null;
	}

	public int GetCost(int upgradeLevel)
	{
		throw null;
	}

	public void ShowConfirmPanel(FacilityLevel nextLevel, int facilityID)
	{
		throw null;
	}

	public void SetUpgradeInProgress(FacilityLevel item, int facilityID)
	{
		throw null;
	}

	public int GetUnlockCost(int facilityID)
	{
		throw null;
	}

	public void UnlockForCredits(FacilityLevel item)
	{
		throw null;
	}

	public void FinishNowFacilityUpgradeCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void UpdateScreenTopBars()
	{
		throw null;
	}

	public void WatchRewardVideo(FacilityUnlock item)
	{
		throw null;
	}

	public void UpdateUnlockTimeFromRewardAd()
	{
		throw null;
	}

	public void CloseOpenTraitBox(Animator traitAnim)
	{
		throw null;
	}

	private void ResetConfirmPanelFlag()
	{
		throw null;
	}

	public FacilitiesTechTree()
	{
		throw null;
	}
}
