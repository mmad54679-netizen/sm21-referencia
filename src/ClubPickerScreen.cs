using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ClubPickerScreen : MonoBehaviour
{
	private enum OptionsButtons
	{
		leftButton,
		rightButton
	}

	public class CountryBoxInfo : MonoBehaviour
	{
		public int CountryID;

		public int StartMonth;

		public bool CurrentlySelectable;

		public CountryBoxInfo()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__38_0;

		public static Func<short, string> _003C_003E9__42_0;

		public static UnityAction _003C_003E9__43_0;

		public static UnityAction _003C_003E9__43_2;

		public static Predicate<int> _003C_003E9__49_1;

		public static Predicate<int> _003C_003E9__49_2;

		public static Predicate<short> _003C_003E9__49_3;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CDrawClubPickerChina_003Eb__38_0()
		{
			throw null;
		}

		internal string _003CPopulateAvailableLeaguesClubs_003Eb__42_0(short clubid)
		{
			throw null;
		}

		internal void _003CDrawClubPicker_003Eb__43_0()
		{
			throw null;
		}

		internal void _003CDrawClubPicker_003Eb__43_2()
		{
			throw null;
		}

		internal bool _003CSelectClubFromSearch_003Eb__49_1(int x)
		{
			throw null;
		}

		internal bool _003CSelectClubFromSearch_003Eb__49_2(int x)
		{
			throw null;
		}

		internal bool _003CSelectClubFromSearch_003Eb__49_3(short x)
		{
			throw null;
		}
	}

	private sealed class _003CGrabImagesThenShowClubPicker_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool showClubPicker;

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

		public _003CGrabImagesThenShowClubPicker_003Ed__40(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public ClubPickerScreen _003C_003E4__this;

		public List<string> countryPickerFlags;

		public GameObject optionsPanel;

		public _003C_003Ec__DisplayClass44_0()
		{
			throw null;
		}

		internal void _003CSetupCounrtyPickerModal_003Eb__0()
		{
			throw null;
		}

		internal void _003CSetupCounrtyPickerModal_003Eb__1()
		{
			throw null;
		}

		internal void _003CSetupCounrtyPickerModal_003Eb__2()
		{
			throw null;
		}

		internal void _003CSetupCounrtyPickerModal_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_1
	{
		public GameObject flagBox;

		public int countryID;

		public _003C_003Ec__DisplayClass44_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass44_1()
		{
			throw null;
		}

		internal void _003CSetupCounrtyPickerModal_003Eb__4(bool _003Cp0_003E)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public int index;

		public ClubPickerScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CDrawFlags_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public ClubPickerScreen _003C_003E4__this;

		public Dictionary<short, string> searchResults;

		public _003C_003Ec__DisplayClass48_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass48_1
	{
		public Dropdown clubListDropDown;

		public _003C_003Ec__DisplayClass48_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass48_1()
		{
			throw null;
		}

		internal void _003CSearchForClub_003Eb__0(int _003Cp0_003E)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public string value;

		public _003C_003Ec__DisplayClass49_0()
		{
			throw null;
		}

		internal bool _003CSelectClubFromSearch_003Eb__0(KeyValuePair<short, string> x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public GameObject countryPanel;

		public ClubPickerScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass53_0()
		{
			throw null;
		}

		internal void _003CDrawClubPickerCountries_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawClubPickerCountries_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass55_0
	{
		public GameObject leaguePanel;

		public ClubPickerScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass55_0()
		{
			throw null;
		}

		internal void _003CDrawLeagues_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawLeagues_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass57_0
	{
		public ClubPickerScreen _003C_003E4__this;

		public GameObject teamsPanel;

		public int clubIndex;

		public short clubid;

		public int league;

		public GameObject clubPanel;

		public int stadiumID;

		public int startingBal;

		public bool buttonPressed;

		public _003C_003Ec__DisplayClass57_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass57_1
	{
		public int boxIndex;

		public _003C_003Ec__DisplayClass57_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass57_1()
		{
			throw null;
		}

		internal void _003CDrawClubs_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CPickClub_003Ed__64 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClubPickerScreen _003C_003E4__this;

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

		public _003CPickClub_003Ed__64(int _003C_003E1__state)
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

	private static UI ui;

	public ContinetalPickerScreen contpickerScreen;

	public bool modalMode;

	private int continentSelectedForFlags;

	private static int countryIndex;

	private static int leagueIndex;

	private static int clubIndex;

	private static int countryCodeSelected;

	private static int leagueCodeSelected;

	private static int clubCodeSelected;

	private static short clubIdPicked;

	public static List<int> countriesSelected;

	private static Dictionary<int, List<int>> leaguesSelected;

	private static Dictionary<int, List<short>> clubsSelected;

	public List<string> countryFlags;

	private GameObject clubList;

	private GameObject[] newTeamBoxes;

	public Sprite StarOn;

	public Sprite StarOff;

	public Sprite StarHalf;

	public Text expectedPostionText;

	public Text budgetText;

	public Text selectTeam;

	public Text countriesToSelect;

	public Text backButtonText;

	public Button backBtn;

	public Button leagueSettings;

	private void Start()
	{
		throw null;
	}

	private void Close()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void UpdateSelectedCountryCount()
	{
		throw null;
	}

	private void ClearCountryList()
	{
		throw null;
	}

	private void ClearLeagueList()
	{
		throw null;
	}

	private void drawLeaguesFromSelectedCountries()
	{
		throw null;
	}

	public void DrawCountryList()
	{
		throw null;
	}

	private void SelectContinent(List<int> continentCountries)
	{
		throw null;
	}

	public void DrawClubPickerChina()
	{
		throw null;
	}

	private void GetClubImagesWithTimeout(int leagueID = -1, int countryID = -1)
	{
		throw null;
	}

	public IEnumerator GrabImagesThenShowClubPicker(int leagueID = -1, int countryID = -1, bool showClubPicker = true)
	{
		throw null;
	}

	private void DoneWithImageLoading(object res)
	{
		throw null;
	}

	private void PopulateAvailableLeaguesClubs()
	{
		throw null;
	}

	public void DrawClubPicker(int leagueID = 0, int countryID = 0)
	{
		throw null;
	}

	public void SetupCounrtyPickerModal(GameObject modal)
	{
		throw null;
	}

	private void SelectDeselectAll(bool selecting, List<string> countryPickerFlags, GameObject optionsPanel)
	{
		throw null;
	}

	public void DrawFlags(bool firstTimeOpen)
	{
		throw null;
	}

	private void DeselectCountries(GameObject optionsPanel)
	{
		throw null;
	}

	public void SearchForClub(string searchString)
	{
		throw null;
	}

	public void SelectClubFromSearch(string value, Dictionary<short, string> searchResults)
	{
		throw null;
	}

	private static bool SearchString(string clubName, string searchString)
	{
		throw null;
	}

	private void ResetScreen()
	{
		throw null;
	}

	private void ResetText()
	{
		throw null;
	}

	private void DrawClubPickerCountries()
	{
		throw null;
	}

	private string ChangeCountry(int countrySelectedIndex)
	{
		throw null;
	}

	private void DrawLeagues()
	{
		throw null;
	}

	private string ChangeLeague(int leagueSelectedIndex)
	{
		throw null;
	}

	private void DrawClubs()
	{
		throw null;
	}

	private void SelectTeam(GameObject teamsPanel, int teamToSelect)
	{
		throw null;
	}

	private int calculateExpectedPosition(int clubChosen)
	{
		throw null;
	}

	private void calculateStarRating(GameObject container, int clubChosen)
	{
		throw null;
	}

	private string ChangeClubs(int clubSelectedIndex)
	{
		throw null;
	}

	public void LaunchPickClubCoroutine(short clubID)
	{
		throw null;
	}

	private HashSet<string> GetChosenCountryClubImageInfo(int selectedLeagueID = -1, int selectedCountryID = -1)
	{
		throw null;
	}

	public IEnumerator PickClub(short clubID)
	{
		throw null;
	}

	private void RunNewUserLandingScreenAnalyticsTest()
	{
		throw null;
	}

	private void HideClubPickerUI()
	{
		throw null;
	}

	private void GetAndPlayClubPopUps(GameObject obj)
	{
		throw null;
	}

	public static short getPickedClubID()
	{
		throw null;
	}

	public ClubPickerScreen()
	{
		throw null;
	}

	static ClubPickerScreen()
	{
		throw null;
	}

	private void _003CDrawCountryList_003Eb__36_0()
	{
		throw null;
	}

	private void _003CDrawCountryList_003Eb__36_1()
	{
		throw null;
	}

	private void _003CDrawCountryList_003Eb__36_2()
	{
		throw null;
	}

	private void _003CDrawClubPicker_003Eb__43_1()
	{
		throw null;
	}
}
