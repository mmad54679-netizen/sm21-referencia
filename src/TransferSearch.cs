using System;
using System.Collections.Generic;

public class TransferSearch
{
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public short ClubId;

		public _003C_003Ec__DisplayClass2_0()
		{
			throw null;
		}

		internal bool _003CSearchByClubTransfersIn_003Eb__0(Transfer x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public short ClubId;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}

		internal bool _003CSearchByClubLoansIn_003Eb__0(Transfer x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public short ClubId;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}

		internal bool _003CSearchByClubTransfersOut_003Eb__0(Transfer x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public short ClubId;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}

		internal bool _003CSearchByClubLoansOut_003Eb__0(Transfer x)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<Transfer, bool> _003C_003E9__6_0;

		public static Func<Transfer, int> _003C_003E9__6_1;

		public static Func<Transfer, bool> _003C_003E9__7_0;

		public static Func<Transfer, int> _003C_003E9__7_1;

		public static Func<Transfer, DateTime> _003C_003E9__8_1;

		public static Func<Transfer, DateTime> _003C_003E9__9_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CPaidTransfers_003Eb__6_0(Transfer x)
		{
			throw null;
		}

		internal int _003CPaidTransfers_003Eb__6_1(Transfer x)
		{
			throw null;
		}

		internal bool _003CTopPaidTransfers_003Eb__7_0(Transfer x)
		{
			throw null;
		}

		internal int _003CTopPaidTransfers_003Eb__7_1(Transfer x)
		{
			throw null;
		}

		internal DateTime _003CSearchByCountry_003Eb__8_1(Transfer x)
		{
			throw null;
		}

		internal DateTime _003CSearchByLeague_003Eb__9_1(Transfer x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public int countryID;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal bool _003CSearchByCountry_003Eb__0(Transfer x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public int leagueID;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal bool _003CSearchByLeague_003Eb__0(Transfer x)
		{
			throw null;
		}
	}

	public TransferSearch()
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public IEnumerable<Transfer> SearchByClubTransfersIn(short ClubId)
	{
		throw null;
	}

	public IEnumerable<Transfer> SearchByClubLoansIn(short ClubId)
	{
		throw null;
	}

	public IEnumerable<Transfer> SearchByClubTransfersOut(short ClubId)
	{
		throw null;
	}

	public IEnumerable<Transfer> SearchByClubLoansOut(short ClubId)
	{
		throw null;
	}

	public List<Transfer> PaidTransfers()
	{
		throw null;
	}

	public List<Transfer> TopPaidTransfers(int count)
	{
		throw null;
	}

	public List<Transfer> SearchByCountry(int countryID)
	{
		throw null;
	}

	public List<Transfer> SearchByLeague(int leagueID)
	{
		throw null;
	}

	public List<Transfer> SearchByPlayer(int PlayerID)
	{
		throw null;
	}
}
