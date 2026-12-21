using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContinentalTableScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public Fixture fixture;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal void _003CDrawMostAdvancedKnockoutTurn_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawMostAdvancedKnockoutTurn_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawMostAdvancedKnockoutTurn_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawMostAdvancedKnockoutTurn_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public short clubId;

		public _003C_003Ec__DisplayClass37_0()
		{
			throw null;
		}

		internal void _003CDrawQualifierTeamRow_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public short clubId;

		public _003C_003Ec__DisplayClass40_0()
		{
			throw null;
		}

		internal void _003CDrawGroup_003Eb__0()
		{
			throw null;
		}
	}

	private string groupTextPrefix;

	public static ContinentalTableScreen Instance;

	private ContinentalComp compToShow;

	private List<int> loadedCompetitionIDs;

	private List<GameObject> rowsPool;

	private Transform container;

	private Transform optionsBar;

	private Transform table;

	private Transform tableHeader;

	private Transform tableHelperRow;

	private Transform noInfoAvailablePanel;

	private Transform knockoutPanel;

	private Transform qualifierContainer;

	private Transform qualifiedAutoPanel;

	private Transform playOffsPanel;

	private Transform qualifyAutoHeader;

	private Transform qualifyAutoHelper;

	private Transform playOffsHeader;

	private Transform playOffsHelper;

	public Dropdown compDropdown;

	public void Awake()
	{
		throw null;
	}

	public void OnPageShown()
	{
		throw null;
	}

	private void Translate()
	{
		throw null;
	}

	private void InitialiseCompFilter()
	{
		throw null;
	}

	private void UpdateCompFilter(int value)
	{
		throw null;
	}

	private void ChangeCompetition(int competitionId = 0)
	{
		throw null;
	}

	private void ClearRows()
	{
		throw null;
	}

	private bool DoDrawGroupStage()
	{
		throw null;
	}

	private bool DoDrawAwaitingDrawStage()
	{
		throw null;
	}

	private bool DoDrawKnockoutStage()
	{
		throw null;
	}

	private bool DoDrawQualificationStage()
	{
		throw null;
	}

	private void DrawCurrentStage()
	{
		throw null;
	}

	private void UpdateTopBarPageName(string text)
	{
		throw null;
	}

	private void DrawKnockoutStage()
	{
		throw null;
	}

	private void DrawMostAdvancedKnockoutTurn()
	{
		throw null;
	}

	private bool HighlightFixtureRequired(Fixture fixture)
	{
		throw null;
	}

	private void DrawQualifierStage()
	{
		throw null;
	}

	private void DrawQualifierTeamRow(Transform helperRow, short clubId)
	{
		throw null;
	}

	private void DrawNothingToShow()
	{
		throw null;
	}

	private void DrawGroupTables()
	{
		throw null;
	}

	private void DrawGroup(CupGroup group, char groupLetter)
	{
		throw null;
	}

	private void SetPositionHighlighting(Transform positionHighlight, short position)
	{
		throw null;
	}

	private bool HighlightRowRequired(short clubId)
	{
		throw null;
	}

	public ContinentalTableScreen()
	{
		throw null;
	}

	private void _003CAwake_003Eb__20_0(int value)
	{
		throw null;
	}

	private void _003CAwake_003Eb__20_1()
	{
		throw null;
	}
}
