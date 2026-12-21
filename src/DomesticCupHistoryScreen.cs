using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DomesticCupHistoryScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass20_0()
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

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__20_0;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__20_1;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__20_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__20_0(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__20_1(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CDrawHistoryTable_003Eb__20_2(KeyValuePair<short, short> x)
		{
			throw null;
		}
	}

	public static DomesticCupHistoryScreen Instance;

	private Cup cupToShow;

	private List<Cup> cupsLoaded;

	private Transform container;

	private Transform optionsBar;

	private Transform historyTable;

	private Transform historyPanel;

	private GameObject currentHoldersRow;

	private GameObject historyRow;

	public Dropdown countryDropdown;

	public Dropdown cupDropdown;

	private List<GameObject> gameObjectPool;

	public void Awake()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void LoadOptionsBar()
	{
		throw null;
	}

	private void ChangeCup()
	{
		throw null;
	}

	private void InitialiseCountryFilter()
	{
		throw null;
	}

	private void UpdateCountryFilter(int value)
	{
		throw null;
	}

	private void InitialiseCupFilter()
	{
		throw null;
	}

	private void UpdateCupFilter(int value)
	{
		throw null;
	}

	private void DrawHistoryTable()
	{
		throw null;
	}

	public DomesticCupHistoryScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__12_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__12_1()
	{
		throw null;
	}

	private void _003CAwake_003Eb__12_2(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__12_3()
	{
		throw null;
	}
}
