using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransferScreen : MonoBehaviour
{
	public enum ScreenTypes
	{
		TransferList,
		LoanList,
		ShortList,
		FreeTransferList,
		AllTransfers
	}

	private sealed class _003Csearch_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TransferScreen _003C_003E4__this;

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

		public _003Csearch_003Ed__13(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public int clubId;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal bool _003CDrawFreeAgentSearchResults_003Eb__2(int id)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, PlayerData>, int> _003C_003E9__14_0;

		public static Func<int, bool> _003C_003E9__14_1;

		public static Func<int, float> _003C_003E9__14_3;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CDrawFreeAgentSearchResults_003Eb__14_0(KeyValuePair<int, PlayerData> kvp)
		{
			throw null;
		}

		internal bool _003CDrawFreeAgentSearchResults_003Eb__14_1(int id)
		{
			throw null;
		}

		internal float _003CDrawFreeAgentSearchResults_003Eb__14_3(int id)
		{
			throw null;
		}
	}

	private sealed class _003CDrawFreeAgentSearchResults_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		public TransferScreen _003C_003E4__this;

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

		public _003CDrawFreeAgentSearchResults_003Ed__14(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public int playerId;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CdrawSearchResults_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public int playerid;

		public _003C_003Ec__DisplayClass16_0()
		{
			throw null;
		}

		internal void _003CdrawTransferList_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public DateTime SeasonStart;

		public DateTime SeasonEnd;

		public _003C_003Ec__DisplayClass17_0()
		{
			throw null;
		}

		internal bool _003CdrawAllTransfers_003Eb__0(Transfer x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass17_1
	{
		public Transfer transfer;

		public _003C_003Ec__DisplayClass17_1()
		{
			throw null;
		}

		internal void _003CdrawAllTransfers_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public int playerid;

		public _003C_003Ec__DisplayClass19_0()
		{
			throw null;
		}

		internal void _003CdrawShortListScreen_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public int playerid;

		public _003C_003Ec__DisplayClass20_0()
		{
			throw null;
		}

		internal void _003CdrawLoanList_003Eb__0()
		{
			throw null;
		}
	}

	private GameObject screen;

	private GameObject Container;

	private GameObject Panel;

	private GameObject HelperRow;

	private GameObject ListHelperRow;

	private GameObject ListHeader;

	private GameObject AllTransfersHeader;

	private List<int> playersOnAFree;

	private List<int> playersAlreadyAdded;

	private int multiplyer;

	public void initScreen()
	{
		throw null;
	}

	public void drawScreen(ScreenTypes screenType)
	{
		throw null;
	}

	public IEnumerator search()
	{
		throw null;
	}

	private IEnumerator DrawFreeAgentSearchResults()
	{
		throw null;
	}

	public void drawSearchResults(List<int> results)
	{
		throw null;
	}

	public void drawTransferList()
	{
		throw null;
	}

	public void drawAllTransfers()
	{
		throw null;
	}

	public string getTransferCostText(int value)
	{
		throw null;
	}

	public void drawShortListScreen()
	{
		throw null;
	}

	public void drawLoanList()
	{
		throw null;
	}

	private void removeOldRows()
	{
		throw null;
	}

	private void initSortButtons()
	{
		throw null;
	}

	private void sortListByInt(string ColumnName)
	{
		throw null;
	}

	public void sortListByString(string ColumnName)
	{
		throw null;
	}

	public TransferScreen()
	{
		throw null;
	}

	private void _003CinitSortButtons_003Eb__22_0()
	{
		throw null;
	}

	private void _003CinitSortButtons_003Eb__22_1()
	{
		throw null;
	}

	private void _003CinitSortButtons_003Eb__22_2()
	{
		throw null;
	}

	private void _003CinitSortButtons_003Eb__22_3()
	{
		throw null;
	}

	private int _003CsortListByInt_003Eb__23_0(KeyValuePair<int, int> x, KeyValuePair<int, int> y)
	{
		throw null;
	}

	private int _003CsortListByString_003Eb__24_0(KeyValuePair<int, string> x, KeyValuePair<int, string> y)
	{
		throw null;
	}
}
