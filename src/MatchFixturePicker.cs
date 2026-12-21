using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MatchFixturePicker : MonoBehaviour
{
	private sealed class _003CInit_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MatchFixturePicker _003C_003E4__this;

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

		public _003CInit_003Ed__27(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public int countryID;

		public MatchFixturePicker _003C_003E4__this;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}

		internal void _003CGenerateCountryRows_003Eb__0(bool value)
		{
			throw null;
		}

		internal void _003CGenerateCountryRows_003Eb__1(bool value)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public int leagueID;

		public MatchFixturePicker _003C_003E4__this;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal void _003CGenerateHomeLeagueRows_003Eb__0(bool value)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public int leagueID;

		public MatchFixturePicker _003C_003E4__this;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal void _003CGenerateAwayLeagueRows_003Eb__0(bool value)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public short clubID;

		public MatchFixturePicker _003C_003E4__this;

		public _003C_003Ec__DisplayClass36_0()
		{
			throw null;
		}

		internal void _003CGenerateHomeClubRows_003Eb__0(bool value)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public short clubID;

		public MatchFixturePicker _003C_003E4__this;

		public _003C_003Ec__DisplayClass37_0()
		{
			throw null;
		}

		internal void _003CGenerateAwayClubRows_003Eb__0(bool value)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass42_0
	{
		public string searchString;

		public _003C_003Ec__DisplayClass42_0()
		{
			throw null;
		}

		internal bool _003CSearchForPlayer_003Eb__3(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, PlayerData>, bool> _003C_003E9__42_0;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__42_1;

		public static Func<KeyValuePair<int, PlayerData>, PlayerData> _003C_003E9__42_2;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__42_4;

		public static Func<KeyValuePair<int, PlayerData>, PlayerData> _003C_003E9__42_5;

		public static Func<KeyValuePair<int, PlayerData>, float> _003C_003E9__42_6;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__42_7;

		public static Func<KeyValuePair<int, PlayerData>, PlayerData> _003C_003E9__42_8;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CSearchForPlayer_003Eb__42_0(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}

		internal int _003CSearchForPlayer_003Eb__42_1(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal PlayerData _003CSearchForPlayer_003Eb__42_2(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal int _003CSearchForPlayer_003Eb__42_4(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal PlayerData _003CSearchForPlayer_003Eb__42_5(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal float _003CSearchForPlayer_003Eb__42_6(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}

		internal int _003CSearchForPlayer_003Eb__42_7(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}

		internal PlayerData _003CSearchForPlayer_003Eb__42_8(KeyValuePair<int, PlayerData> i)
		{
			throw null;
		}
	}

	public GameObject clubSelectScreen;

	public GameObject tacticsSelectScreen;

	public RectTransform homeCountryScrollview;

	public RectTransform awayCountryScrollview;

	public RectTransform homeLeagueScrollview;

	public RectTransform awayLeagueScrollview;

	public RectTransform homeClubScrollview;

	public RectTransform awayClubScrollview;

	public Button next1Button;

	public Button next2Button;

	public Button backButton;

	public Button changeViewButton;

	public InputField customPlayerInput;

	private cTactics homeTacticsObject;

	private cTactics awayTacticsObject;

	private int homeCountryID;

	private int awayCountryID;

	private int homeLeagueID;

	private int awayLeagueID;

	private short homeClubID;

	private short awayClubID;

	public Game fakeGame;

	public UI UIRef;

	public Fixture fakeFixture;

	private bool homeTacticsShown;

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private IEnumerator Init()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void DrawCountries()
	{
		throw null;
	}

	private void DrawLeague(bool home)
	{
		throw null;
	}

	private void DrawClubs(bool home)
	{
		throw null;
	}

	private void DestroyNonTemplateRows(RectTransform parent)
	{
		throw null;
	}

	private void GenerateCountryRows()
	{
		throw null;
	}

	private void GenerateHomeLeagueRows()
	{
		throw null;
	}

	private void GenerateAwayLeagueRows()
	{
		throw null;
	}

	private void GenerateHomeClubRows()
	{
		throw null;
	}

	private void GenerateAwayClubRows()
	{
		throw null;
	}

	private void CreateFakeGame()
	{
		throw null;
	}

	private void OpenTactics()
	{
		throw null;
	}

	public cTactics GetTeamTactics(bool home)
	{
		throw null;
	}

	private void SwapTacticsView()
	{
		throw null;
	}

	private int SearchForPlayer(string searchString)
	{
		throw null;
	}

	private void LoadIntoMatch()
	{
		throw null;
	}

	private Team TacticsToTeam(cTactics tacticsIn, Team teamOut)
	{
		throw null;
	}

	public MatchFixturePicker()
	{
		throw null;
	}

	private void _003CStart_003Eb__26_0()
	{
		throw null;
	}

	private void _003CStart_003Eb__26_1()
	{
		throw null;
	}

	private void _003CStart_003Eb__26_2()
	{
		throw null;
	}
}
