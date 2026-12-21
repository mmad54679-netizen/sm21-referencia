using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ScoutAssignmentSelect : MonoBehaviour
{
	public enum TransferStatusScoutTypes
	{
		ANY,
		NOT_LISTED,
		LOAN_LISTED,
		TRANSFER_LISTED,
		FREE_AGENT
	}

	private enum SearchType
	{
		PLAYER,
		CLUB,
		LEAGUE
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__23_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CStart_003Eb__23_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public ScoutAssignmentSelect _003C_003E4__this;

		public int numSelectablePositions;

		public GameObject modal;

		public _003C_003Ec__DisplayClass30_0()
		{
			throw null;
		}

		internal void _003CShowPlayerPositionOptions_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass30_1
	{
		public int position;

		public GameObject posBtnClone;

		public _003C_003Ec__DisplayClass30_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass30_1()
		{
			throw null;
		}

		internal void _003CShowPlayerPositionOptions_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public Slider minSlider;

		public Slider maxSlider;

		public ScoutAssignmentSelect _003C_003E4__this;

		public Text minText;

		public Text maxText;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeOptions_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerAgeOptions_003Eb__1(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerAgeOptions_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeOptions_003Eb__3()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeOptions_003Eb__4()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeOptions_003Eb__5()
		{
			throw null;
		}

		internal void _003CShowPlayerAgeOptions_003Eb__6()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public Text minText;

		public Slider slider;

		public ScoutAssignmentSelect _003C_003E4__this;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal void _003CShowPlayerContractOptions_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerContractOptions_003Eb__1()
		{
			throw null;
		}

		internal void _003CShowPlayerContractOptions_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowPlayerContractOptions_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public Slider minSlider;

		public Slider maxSlider;

		public ScoutAssignmentSelect _003C_003E4__this;

		public Text minText;

		public Text maxText;

		public _003C_003Ec__DisplayClass38_0()
		{
			throw null;
		}

		internal void _003CShowPlayerValueOptions_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerValueOptions_003Eb__1(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CShowPlayerValueOptions_003Eb__2()
		{
			throw null;
		}

		internal void _003CShowPlayerValueOptions_003Eb__3()
		{
			throw null;
		}

		internal void _003CShowPlayerValueOptions_003Eb__4()
		{
			throw null;
		}

		internal void _003CShowPlayerValueOptions_003Eb__5()
		{
			throw null;
		}

		internal void _003CShowPlayerValueOptions_003Eb__6()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public byte status;

		public ScoutAssignmentSelect _003C_003E4__this;

		public _003C_003Ec__DisplayClass39_0()
		{
			throw null;
		}

		internal void _003CShowPlayerTransferStatusOptions_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass41_0
	{
		public ChosenLeague league;

		public ScoutAssignmentSelect _003C_003E4__this;

		public _003C_003Ec__DisplayClass41_0()
		{
			throw null;
		}

		internal void _003CShowPlayerLeagueOptions_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public ScoutAssignmentSelect _003C_003E4__this;

		public int maxCountries;

		public GameObject countryModal;

		public _003C_003Ec__DisplayClass44_0()
		{
			throw null;
		}

		internal void _003CShowPlayerCountryOptions_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_1
	{
		public int countryID;

		public _003C_003Ec__DisplayClass44_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass44_1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_2
	{
		public GameObject btn;

		public _003C_003Ec__DisplayClass44_1 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass44_2()
		{
			throw null;
		}

		internal void _003CShowPlayerCountryOptions_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public KeyValuePair<int, CountryData> data;

		public ScoutAssignmentSelect _003C_003E4__this;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal void _003CShowPlayerNationalityOptions_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public bool club;

		public ScoutAssignmentSelect _003C_003E4__this;

		public _003C_003Ec__DisplayClass50_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass50_1
	{
		public int countryID;

		public _003C_003Ec__DisplayClass50_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass50_1()
		{
			throw null;
		}

		internal void _003CShowClubPicker_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public short clubID;

		public ScoutAssignmentSelect _003C_003E4__this;

		public _003C_003Ec__DisplayClass51_0()
		{
			throw null;
		}

		internal void _003CChangeCountryForClubSearch_003Eb__0()
		{
			throw null;
		}

		internal void _003CChangeCountryForClubSearch_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass55_0
	{
		public int leagueID;

		public ScoutAssignmentSelect _003C_003E4__this;

		public _003C_003Ec__DisplayClass55_0()
		{
			throw null;
		}

		internal void _003CChangeCountryForLeagueSearch_003Eb__0()
		{
			throw null;
		}
	}

	public Scout scout;

	public int slot;

	private List<int> selectedPositions;

	private List<int> selectedCountries;

	private GameObject selectScoutPositionModal;

	private int numSelectablePositions;

	private int minAge;

	private int maxAge;

	private double minValue;

	private double maxValue;

	private float minContract;

	private float maxContract;

	private byte transferStatus;

	private int selectedContinent;

	private int selectedCountry;

	private int selectedLeague;

	private int selectedClub;

	private int selectedNationality;

	private int maxTeamBoxes;

	private int selectedOptions;

	private int[] Nations;

	public void Start()
	{
		throw null;
	}

	private void ShowScoutPlayer()
	{
		throw null;
	}

	private void CreatePlayerSearch()
	{
		throw null;
	}

	private void SendScoutFirebaseEvent()
	{
		throw null;
	}

	private void CreateLeagueSearch()
	{
		throw null;
	}

	private void CreateClubSearch()
	{
		throw null;
	}

	private ScoutingOptions CreatePlayerScoutingOptions()
	{
		throw null;
	}

	private void ShowPlayerPositionOptions()
	{
		throw null;
	}

	private void SetPositionButtonText()
	{
		throw null;
	}

	private void ShowPlayerAgeOptions()
	{
		throw null;
	}

	private void SetAgeButtonText()
	{
		throw null;
	}

	private void ShowPlayerContractOptions()
	{
		throw null;
	}

	private void SetContractButtonText()
	{
		throw null;
	}

	private double GetSliderValue(float sliderVal)
	{
		throw null;
	}

	private void SetValueButtonText()
	{
		throw null;
	}

	private void ShowPlayerValueOptions()
	{
		throw null;
	}

	private void ShowPlayerTransferStatusOptions()
	{
		throw null;
	}

	private void SetTransferStatusButtonText()
	{
		throw null;
	}

	private void ShowPlayerLeagueOptions()
	{
		throw null;
	}

	private void SetLeagueButtonText()
	{
		throw null;
	}

	private List<int> GetSelectableNations(int selectedCont)
	{
		throw null;
	}

	private void ShowPlayerCountryOptions()
	{
		throw null;
	}

	public void ConfirmSearchContinent(int continentId)
	{
		throw null;
	}

	private void SetCountryButtonText()
	{
		throw null;
	}

	private void ShowPlayerNationalityOptions()
	{
		throw null;
	}

	private void SetNationalityButtonText()
	{
		throw null;
	}

	private void ResetPlayerSearch()
	{
		throw null;
	}

	private void ShowClubPicker(int continent, bool club)
	{
		throw null;
	}

	private void ChangeCountryForClubSearch(int country)
	{
		throw null;
	}

	private void DisableExtraTeams(int start)
	{
		throw null;
	}

	private void SetSelectedClub(short clubID)
	{
		throw null;
	}

	private void calculateStarRating(GameObject container, short clubChosen)
	{
		throw null;
	}

	private void ChangeCountryForLeagueSearch(int country)
	{
		throw null;
	}

	private void SetSelectedLeague(int league)
	{
		throw null;
	}

	private void DisableExtraLeagues(int start)
	{
		throw null;
	}

	public ScoutAssignmentSelect()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_0()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_1()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_2()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_3()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_4()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_5()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_6()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_7()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_8()
	{
		throw null;
	}

	private void _003CShowScoutPlayer_003Eb__24_9()
	{
		throw null;
	}

	private void _003CSetSelectedClub_003Eb__53_0()
	{
		throw null;
	}

	private void _003CSetSelectedLeague_003Eb__56_0()
	{
		throw null;
	}
}
