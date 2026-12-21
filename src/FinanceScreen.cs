using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FinanceScreen : MonoBehaviour
{
	private enum FinanceTabs
	{
		Overview,
		Detailed
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__19_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CDrawFinancePanel_003Eb__19_0()
		{
			throw null;
		}
	}

	private GameObject gameCanvas;

	private GameObject financesScreen;

	private List<BalanceSheet> balanceSheets;

	private Dictionary<FinanceTabs, GameObject> tabButtons;

	private FinanceTabs currentTab;

	private const int numIncomeRows = 9;

	private const int numOutgoingRows = 9;

	private Dictionary<string, List<double>> lineGraphValues;

	private Dictionary<BalanceType, List<double>> pieChartValues;

	private BalanceType pieChartType;

	private Dictionary<string, double> pieChartValuesDisplay;

	private List<string> pieItems;

	public void drawFinanceScreen()
	{
		throw null;
	}

	public void initScreen()
	{
		throw null;
	}

	private void InitTabObjects()
	{
		throw null;
	}

	private Dictionary<BalanceType, List<double>> getIncomeBreakdown()
	{
		throw null;
	}

	private Dictionary<BalanceType, List<double>> getOutgoingBreakdown()
	{
		throw null;
	}

	private void DrawIncomeOutgoingSummary(bool isIncome)
	{
		throw null;
	}

	public void DrawFinancePanel()
	{
		throw null;
	}

	private void DrawIncomePanel()
	{
		throw null;
	}

	private void DrawOutgoingPanel()
	{
		throw null;
	}

	private void SwitchTab(FinanceTabs selectedTab)
	{
		throw null;
	}

	private void SwitchGraphList(bool isIncome)
	{
		throw null;
	}

	private void DrawOverview()
	{
		throw null;
	}

	public void DrawBalanceProjectionGraph(GameObject graph)
	{
		throw null;
	}

	private void DrawProjectionGraph()
	{
		throw null;
	}

	private void DrawPieGraph(GameObject graph, bool isIncome, bool isWeekly, bool legend = false)
	{
		throw null;
	}

	private void GetPieChartItemNames(bool isIncome)
	{
		throw null;
	}

	public FinanceScreen()
	{
		throw null;
	}

	private void _003CInitTabObjects_003Eb__15_0()
	{
		throw null;
	}

	private void _003CInitTabObjects_003Eb__15_1()
	{
		throw null;
	}

	private void _003CDrawIncomeOutgoingSummary_003Eb__18_0()
	{
		throw null;
	}
}
