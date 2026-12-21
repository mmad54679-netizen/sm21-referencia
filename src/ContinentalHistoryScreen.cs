using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContinentalHistoryScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CDrawHistoryTable_003Eb__3()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__15_0;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__15_1;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__15_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__15_0(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__15_1(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__15_2(KeyValuePair<short, short> x)
		{
			throw null;
		}
	}

	public static ContinentalHistoryScreen Instance;

	private ContinentalComp compToShow;

	private List<int> loadedCompetitionIDs;

	private Transform container;

	private Transform optionsBar;

	private Transform historyTable;

	private Transform historyPanel;

	private GameObject currentHoldersRow;

	private GameObject historyRow;

	public Dropdown compDropdown;

	public void Awake()
	{
		throw null;
	}

	public void OnPageShown()
	{
		throw null;
	}

	private void InitialiseCompFilter()
	{
		throw null;
	}

	private void UpdateCompFilter(int value = 0)
	{
		throw null;
	}

	private void ChangeCompetition(int competitionId = 0)
	{
		throw null;
	}

	private void DrawHistoryTable()
	{
		throw null;
	}

	public ContinentalHistoryScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__10_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__10_1()
	{
		throw null;
	}
}
