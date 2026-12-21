using System.Collections.Generic;
using UnityEngine;

public class ClubTransfersScreen : MonoBehaviour
{
	private enum ClubTransfersTabs
	{
		TransfersIn,
		TransfersOut,
		LoansIn,
		LoansOut,
		Shortlist
	}

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public ClubTransfersTabs Tab;

		public ClubTransfersScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass16_0()
		{
			throw null;
		}

		internal void _003CInitNavBar_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public int playerID;

		public GameObject playerRow;

		public _003C_003Ec__DisplayClass17_0()
		{
			throw null;
		}

		internal void _003CdrawPlayerRow_003Eb__0()
		{
			throw null;
		}

		internal void _003CdrawPlayerRow_003Eb__1()
		{
			throw null;
		}
	}

	private GameObject clubTransfersScreen;

	private GameObject NavBar;

	private Dictionary<ClubTransfersTabs, GameObject> TabsContents;

	private Dictionary<ClubTransfersTabs, GameObject> TabButtons;

	private Dictionary<ClubTransfersTabs, bool> tabRowsFound;

	private TransferSearch transferSearch;

	private short clubID;

	public void DrawClubTransfers(short clubid = 0)
	{
		throw null;
	}

	private void SetupTransfersInPage()
	{
		throw null;
	}

	private void SetupTransfersOutPage()
	{
		throw null;
	}

	private void SetupLoanInPage()
	{
		throw null;
	}

	private void SetupLoanOutPage()
	{
		throw null;
	}

	private void SetupTransferList(IEnumerable<Transfer> transferList, ClubTransfersTabs tab)
	{
		throw null;
	}

	private void SetUpShortlistPage()
	{
		throw null;
	}

	private void resetScreen()
	{
		throw null;
	}

	private void InitNavBar()
	{
		throw null;
	}

	private void drawPlayerRow(ClubTransfersTabs tabID, int playerID, short OldclubID, short NewclubID, int amount)
	{
		throw null;
	}

	private void switchTabs(ClubTransfersTabs tabToShow)
	{
		throw null;
	}

	public ClubTransfersScreen()
	{
		throw null;
	}
}
