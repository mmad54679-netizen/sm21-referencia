using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImageControllerTest : MonoBehaviour
{
	private sealed class _003CStart_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ImageControllerTest _003C_003E4__this;

		private DataPackController _003CdataPackController_003E5__2;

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

		public _003CStart_003Ed__6(int _003C_003E1__state)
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

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<short, Club>, bool> _003C_003E9__11_0;

		public static Func<KeyValuePair<short, Club>, bool> _003C_003E9__11_1;

		public static Func<KeyValuePair<int, PlayerData>, bool> _003C_003E9__12_0;

		public static Func<KeyValuePair<int, PlayerData>, bool> _003C_003E9__12_1;

		public static Func<KeyValuePair<int, LeagueData>, bool> _003C_003E9__13_0;

		public static Func<KeyValuePair<int, LeagueData>, bool> _003C_003E9__13_1;

		public static Func<KeyValuePair<int, CupData>, bool> _003C_003E9__14_0;

		public static Func<KeyValuePair<int, ContinentalComp>, bool> _003C_003E9__15_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CRunImageControllerClubTests_003Eb__11_0(KeyValuePair<short, Club> kvp)
		{
			throw null;
		}

		internal bool _003CRunImageControllerClubTests_003Eb__11_1(KeyValuePair<short, Club> kvp)
		{
			throw null;
		}

		internal bool _003CRunImageControllerPlayerTests_003Eb__12_0(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}

		internal bool _003CRunImageControllerPlayerTests_003Eb__12_1(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}

		internal bool _003CRunImageControllerLeagueTests_003Eb__13_0(KeyValuePair<int, LeagueData> kvp)
		{
			throw null;
		}

		internal bool _003CRunImageControllerLeagueTests_003Eb__13_1(KeyValuePair<int, LeagueData> kvp)
		{
			throw null;
		}

		internal bool _003CRunImageControllerCupTests_003Eb__14_0(KeyValuePair<int, CupData> kvp)
		{
			throw null;
		}

		internal bool _003CRunImageControllerContiCompTests_003Eb__15_0(KeyValuePair<int, ContinentalComp> kvp)
		{
			throw null;
		}
	}

	private const short ManchesterUnitedClubDataID = 49;

	private const short CFRClujClubDataID = 730;

	private const int LionelMessiPlayerDataID = 2772;

	private const int MatejKovarPlayerDataID = 103179;

	private const int PremiershipLeagueDataID = 28;

	private const int ChampionshipLeagueDataID = 29;

	private IEnumerator Start()
	{
		throw null;
	}

	private void RunTrophyImageTests()
	{
		throw null;
	}

	private void RunContinentImageTests()
	{
		throw null;
	}

	private void RunCountryFlagImageTests()
	{
		throw null;
	}

	private void RunImageControllerTests()
	{
		throw null;
	}

	private void RunImageControllerClubTests()
	{
		throw null;
	}

	private void RunImageControllerPlayerTests()
	{
		throw null;
	}

	private void RunImageControllerLeagueTests()
	{
		throw null;
	}

	private void RunImageControllerCupTests()
	{
		throw null;
	}

	private void RunImageControllerContiCompTests()
	{
		throw null;
	}

	private void AddSpriteToCanvas(Sprite sprite)
	{
		throw null;
	}

	private void AddNewImageToCanvas(ImageType type, int id)
	{
		throw null;
	}

	public ImageControllerTest()
	{
		throw null;
	}
}
