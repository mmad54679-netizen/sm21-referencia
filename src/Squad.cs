using System.Collections.Generic;
using UnityEngine;

public class Squad : MonoBehaviour
{
	public enum SquadTab
	{
		FirstTeam,
		ReserveTeam,
		LoanedOut
	}

	public GameObject PlayerCard;

	private bool isOwnSquad;

	private static GameObject SelectedRow;

	private GameObject squadSize;

	private int clubID;

	private Dictionary<int, bool> firstTeamPlayers;

	private int selectedPlayerID;

	private string selectedPhotoFileName;

	private bool drawPlayerImage;

	private GameObject overlayCanvas;

	private int sel;

	private SquadTab currentTab;

	private SquadList squadList;

	public GameObject numberOfPlayersObject;

	public void InitManagedSquadScreen()
	{
		throw null;
	}

	public void InitUnmanagedSquadScreen()
	{
		throw null;
	}

	public void InitSquadScreen()
	{
		throw null;
	}

	private void ToggleContentView()
	{
		throw null;
	}

	private void DisplayContentView()
	{
		throw null;
	}

	public void ResetSquadScreen()
	{
		throw null;
	}

	public void ResetSquadScreen(SquadScreenStackOpts opts)
	{
		throw null;
	}

	public void ResetSquadListSort()
	{
		throw null;
	}

	public void DrawSquad(short clubID)
	{
		throw null;
	}

	public void Refresh(SquadTab? tab = null)
	{
		throw null;
	}

	public short GetClubID()
	{
		throw null;
	}

	private string DebugRGYBCodes()
	{
		throw null;
	}

	private string DebugRGYBCode(string debugString, RGYBCode code)
	{
		throw null;
	}

	private string DebugSquadStatuses()
	{
		throw null;
	}

	public void setSquadTab(SquadTab tabName = SquadTab.FirstTeam)
	{
		throw null;
	}

	public void ChangeTab(GameObject tab)
	{
		throw null;
	}

	public Squad()
	{
		throw null;
	}

	private void _003CInitSquadScreen_003Eb__17_0()
	{
		throw null;
	}

	private void _003CInitSquadScreen_003Eb__17_1()
	{
		throw null;
	}

	private void _003CInitSquadScreen_003Eb__17_2()
	{
		throw null;
	}

	private void _003CInitSquadScreen_003Eb__17_3()
	{
		throw null;
	}
}
