using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class StadiumScreen : FacilitiesTechTree
{
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public StadiumScreen _003C_003E4__this;

		public double standCost;

		public _003C_003Ec__DisplayClass31_0()
		{
			throw null;
		}

		internal void _003CUpdateStandPanel_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass31_1
	{
		public int cost;

		public _003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass31_1()
		{
			throw null;
		}

		internal void _003CUpdateStandPanel_003Eb__1()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__31_2;

		public static Action _003C_003E9__47_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CUpdateStandPanel_003Eb__31_2()
		{
			throw null;
		}

		internal void _003CShowNotEnoughCredits_003Eb__47_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public StadiumScreen _003C_003E4__this;

		public double standCost;

		public _003C_003Ec__DisplayClass49_0()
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

	public static short UnmanagedClubID;

	public Camera StadiumCamera;

	public int CurrentStand;

	public int NextStand;

	private int StandLevelImprovement;

	private Vector3 startRot;

	private Vector3 moveRot;

	private float cameraLerp;

	private float moveTime;

	private bool cameraMoving;

	private int maxLevel;

	private int capacityDifference;

	private int ticketPrice;

	private int fanbase;

	public void Update()
	{
		throw null;
	}

	public void drawStadiumScreen(bool comingFromUpgrade = false)
	{
		throw null;
	}

	private void ResetFacilityGroups()
	{
		throw null;
	}

	public void drawStadiumScreenUnmanaged(short clubID)
	{
		throw null;
	}

	public static int GetClubZoneBlobs()
	{
		throw null;
	}

	private void MoveStandLeft()
	{
		throw null;
	}

	private void MoveStandRight()
	{
		throw null;
	}

	private Vector3 GetNewRotation(int direction)
	{
		throw null;
	}

	private void SetCurrentStandLevel()
	{
		throw null;
	}

	private void IncreaseStandLevel()
	{
		throw null;
	}

	private void DecreaseStandLevel()
	{
		throw null;
	}

	private bool CanDecreaseStandLevel()
	{
		throw null;
	}

	private void ToggleArrowButtons()
	{
		throw null;
	}

	private bool AtMinLevel()
	{
		throw null;
	}

	private bool FullyUpgraded()
	{
		throw null;
	}

	private bool AtMaxLevel()
	{
		throw null;
	}

	public double GetStandCost(StadiumPiece stadiumPiece, int level, int capacityDif)
	{
		throw null;
	}

	private void UpdateStandPanel(int stand)
	{
		throw null;
	}

	public void ToggleButtonsInteractable(bool interactable)
	{
		throw null;
	}

	private bool PieceIsUpgradable(StadiumPiece piece, int levelToDraw)
	{
		throw null;
	}

	private void DrawConstructionPanel()
	{
		throw null;
	}

	public static StadiumPiece GetUnderConstructionPiece()
	{
		throw null;
	}

	public static int GetNewFanbase(short clubid, int newStadiumSize)
	{
		throw null;
	}

	public static int GetMaxFanbase()
	{
		throw null;
	}

	private void UpgradePiece(double standCost)
	{
		throw null;
	}

	private void TrackUpgrade(StadiumPiece stadiumPiece)
	{
		throw null;
	}

	private void ShowPrefabForStand()
	{
		throw null;
	}

	private void SetStandUnderConstruction(string path)
	{
		throw null;
	}

	private void DisableAllStandsExceptLevel(string parentPath, int level)
	{
		throw null;
	}

	private string GetParentPathForStand(StadiumPiece stadiumPiece)
	{
		throw null;
	}

	public void ResetPreviousStandPrefab()
	{
		throw null;
	}

	public void FinishNowStadiumUpgrade(int cost)
	{
		throw null;
	}

	public void FinishNowStadiumUpgradeCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void ShowNotEnoughCredits()
	{
		throw null;
	}

	public void UpdateFinishedStand()
	{
		throw null;
	}

	private void ShowConfirmPanel(double standCost)
	{
		throw null;
	}

	public StadiumScreen()
	{
		throw null;
	}

	static StadiumScreen()
	{
		throw null;
	}

	private void _003CdrawStadiumScreen_003Eb__15_0()
	{
		throw null;
	}

	private void _003CdrawStadiumScreen_003Eb__15_1()
	{
		throw null;
	}

	private void _003CdrawStadiumScreen_003Eb__15_2()
	{
		throw null;
	}

	private void _003CdrawStadiumScreen_003Eb__15_3()
	{
		throw null;
	}
}
