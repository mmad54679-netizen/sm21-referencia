using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SquadReportController : MonoBehaviour
{
	public enum SquadTab
	{
		Overview,
		InjurySuspension,
		Concerns,
		Contracts,
		Ratings,
		Youth
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<Top3Players, int> _003C_003E9__67_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CDrawSquadReport_003Eb__67_0(Top3Players g)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass69_0()
		{
			throw null;
		}

		internal void _003CPopulatePlayerConcerns_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass70_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass70_0()
		{
			throw null;
		}

		internal void _003CPopulateInjuredPlayers_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass71_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass71_0()
		{
			throw null;
		}

		internal void _003CPopulateContracts_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass72_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass72_0()
		{
			throw null;
		}

		internal void _003CPopulateYouthRatings_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass73_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass73_0()
		{
			throw null;
		}

		internal void _003CPopulatePlayerRatings_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass74_0
	{
		public int PlayerID;

		public _003C_003Ec__DisplayClass74_0()
		{
			throw null;
		}

		internal void _003CPopulateSuspensions_003Eb__0()
		{
			throw null;
		}
	}

	private Dictionary<SquadTab, GameObject> tabButtons;

	private Dictionary<SquadTab, GameObject> tabContent;

	public GameObject squadReportsNavBar;

	private List<int> InjuredPlayers;

	private List<int> SuspendedPlayers;

	private List<int> ContractPlayers;

	private List<int> ConcernedPlayers;

	private List<int> Top3Players;

	private List<int> ImprovedPlayers;

	private List<int> youngPlayerpotential;

	public GameObject OverviewObj;

	public GameObject InjurySuspensionObj;

	public GameObject ConcernsObj;

	public GameObject ContractObj;

	public GameObject RatingsObj;

	public GameObject YouthObj;

	public GameObject OverTabBtn;

	public GameObject InjTabBtn;

	public GameObject ConcernsTabBtn;

	public GameObject ContractsTabBtn;

	public GameObject RatTabBtn;

	public GameObject YouthTabBtn;

	public GameObject concerntHelpers;

	public GameObject concernParent;

	public GameObject issuetHelpers;

	public GameObject issueParent;

	public GameObject injuriesHelper;

	public GameObject injuryParent;

	public GameObject suspenHelper;

	public GameObject suspenParent;

	public GameObject contractHelper;

	public GameObject contractParent;

	public GameObject ratingsHelper;

	public GameObject ratingsParent;

	public GameObject youthParent;

	public GameObject youthHelper;

	public GameObject TopPlayer1;

	public GameObject TopPlayer2;

	public GameObject TopPlayer3;

	public Text squadSize;

	public Text squadSizeValue;

	public Text squadAvgAge;

	public Text squadAvgAgeVal;

	public Text squadAvgRat;

	public Text squadAvgRatValue;

	public Text squadAvgValue;

	public Text squadAvgValValue;

	public Text squadTotalVal;

	public Text squadTotalValValue;

	public short managedClubID;

	public ManagedClub club;

	private Scout tempScout;

	private int comparisonRatingFactor;

	private int comparisonRatingFactorPotential;

	private bool drawnContracts;

	private bool drawnInjuries;

	private bool drawnConcerns;

	private bool drawnRatings;

	private bool drawnYouth;

	private bool drawOnce;

	private void Start()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void refreshScreen()
	{
		throw null;
	}

	private void ResetScreen()
	{
		throw null;
	}

	private void SetUpTabsBtnAndObj()
	{
		throw null;
	}

	private void SwitchTab(SquadTab selectedTab)
	{
		throw null;
	}

	private void DrawSquadReport()
	{
		throw null;
	}

	private void DrawPositiveNegativePoint(bool positive, string TextDisplay)
	{
		throw null;
	}

	private void PopulatePlayerConcerns()
	{
		throw null;
	}

	private void PopulateInjuredPlayers()
	{
		throw null;
	}

	private void PopulateContracts()
	{
		throw null;
	}

	private void PopulateYouthRatings()
	{
		throw null;
	}

	private void PopulatePlayerRatings()
	{
		throw null;
	}

	private void PopulateSuspensions()
	{
		throw null;
	}

	public static Dictionary<int, float> GetPlayerChanges()
	{
		throw null;
	}

	public SquadReportController()
	{
		throw null;
	}

	private void _003CSetUpTabsBtnAndObj_003Eb__65_0()
	{
		throw null;
	}

	private void _003CSetUpTabsBtnAndObj_003Eb__65_1()
	{
		throw null;
	}

	private void _003CSetUpTabsBtnAndObj_003Eb__65_2()
	{
		throw null;
	}

	private void _003CSetUpTabsBtnAndObj_003Eb__65_3()
	{
		throw null;
	}

	private void _003CSetUpTabsBtnAndObj_003Eb__65_4()
	{
		throw null;
	}

	private void _003CSetUpTabsBtnAndObj_003Eb__65_5()
	{
		throw null;
	}
}
