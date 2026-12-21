using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchClubScreen : MonoBehaviour
{
	private sealed class _003CSearch_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SearchClubScreen _003C_003E4__this;

		private GameObject _003CsearchScreen_003E5__2;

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

		public _003CSearch_003Ed__17(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public string searchString;

		public _003C_003Ec__DisplayClass18_0()
		{
			throw null;
		}

		internal bool _003CGetResults_003Eb__2(KeyValuePair<short, Club> kvp)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<short, Club>, short> _003C_003E9__18_0;

		public static Func<KeyValuePair<short, Club>, Club> _003C_003E9__18_1;

		public static Func<KeyValuePair<short, Club>, short> _003C_003E9__18_3;

		public static Func<KeyValuePair<short, Club>, Club> _003C_003E9__18_4;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal short _003CGetResults_003Eb__18_0(KeyValuePair<short, Club> i)
		{
			throw null;
		}

		internal Club _003CGetResults_003Eb__18_1(KeyValuePair<short, Club> i)
		{
			throw null;
		}

		internal short _003CGetResults_003Eb__18_3(KeyValuePair<short, Club> i)
		{
			throw null;
		}

		internal Club _003CGetResults_003Eb__18_4(KeyValuePair<short, Club> i)
		{
			throw null;
		}
	}

	private sealed class _003CGetResults_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SearchClubScreen _003C_003E4__this;

		private _003C_003Ec__DisplayClass18_0 _003C_003E8__1;

		private Game _003Cgame_003E5__2;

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

		public _003CGetResults_003Ed__18(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass19_0()
		{
			throw null;
		}

		internal void _003CdrawSearchResults_003Eb__0()
		{
			throw null;
		}
	}

	private static Dictionary<int, CountryData> nationalityList;

	private static Dictionary<int, LeagueData> leagueList;

	private static Dictionary<int, Club> clubList;

	public static int clubID;

	public static int[] selectedAmount;

	public static bool searched;

	public static bool searching;

	public static bool searchChanged;

	protected string searchTerm;

	private Dictionary<short, Club> results;

	private bool isFirstTime;

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void drawSearchClubScreen()
	{
		throw null;
	}

	public static void PopulateClubs(int associd)
	{
		throw null;
	}

	public void resetSearch()
	{
		throw null;
	}

	public void resetInput()
	{
		throw null;
	}

	public IEnumerator Search()
	{
		throw null;
	}

	private IEnumerator GetResults()
	{
		throw null;
	}

	private void drawSearchResults(Dictionary<short, Club> results)
	{
		throw null;
	}

	public SearchClubScreen()
	{
		throw null;
	}

	static SearchClubScreen()
	{
		throw null;
	}

	private void _003CdrawSearchClubScreen_003Eb__13_0()
	{
		throw null;
	}
}
