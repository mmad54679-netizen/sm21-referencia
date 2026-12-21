using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ScoutStartAssignmentModal : MonoBehaviour
{
	public enum ScoutAssignmentParameter
	{
		Country,
		SquadStatus,
		Position,
		Attribute
	}

	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public ScoutStartAssignmentModal _003C_003E4__this;

		public GameObject continentModal;

		public _003C_003Ec__DisplayClass28_0()
		{
			throw null;
		}

		internal void _003CChooseSearchContinent_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass28_1
	{
		public int continentId;

		public _003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass28_1()
		{
			throw null;
		}

		internal void _003CChooseSearchContinent_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public int countryID;

		public ScoutStartAssignmentModal _003C_003E4__this;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_1
	{
		public GameObject btn;

		public _003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass32_1()
		{
			throw null;
		}

		internal void _003CChooseSearchCountry_003Eb__2()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__32_1;

		public static Func<bool, bool> _003C_003E9__37_0;

		public static UnityAction _003C_003E9__38_0;

		public static UnityAction _003C_003E9__42_0;

		public static UnityAction _003C_003E9__51_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CChooseSearchCountry_003Eb__32_1()
		{
			throw null;
		}

		internal bool _003CCanSelectAnotherSquadStatus_003Eb__37_0(bool i)
		{
			throw null;
		}

		internal void _003CChooseSearchSquadStatus_003Eb__38_0()
		{
			throw null;
		}

		internal void _003CChooseSearchPosition_003Eb__42_0()
		{
			throw null;
		}

		internal void _003CChooseSearchAttribute_003Eb__51_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public ScoutStartAssignmentModal _003C_003E4__this;

		public int countryID;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal void _003CAddSelectedCountry_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public int squadStatusId;

		public GameObject btn;

		public ScoutStartAssignmentModal _003C_003E4__this;

		public _003C_003Ec__DisplayClass38_0()
		{
			throw null;
		}

		internal void _003CChooseSearchSquadStatus_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public ScoutStartAssignmentModal _003C_003E4__this;

		public int squadStatusId;

		public _003C_003Ec__DisplayClass40_0()
		{
			throw null;
		}

		internal void _003CAddSelectedSquadStatus_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass42_0
	{
		public int positionId;

		public ScoutStartAssignmentModal _003C_003E4__this;

		public _003C_003Ec__DisplayClass42_0()
		{
			throw null;
		}

		internal void _003CChooseSearchPosition_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public ScoutStartAssignmentModal _003C_003E4__this;

		public int positionId;

		public _003C_003Ec__DisplayClass48_0()
		{
			throw null;
		}

		internal void _003CAddSelectedPosition_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public bool isKeeper;

		public ScoutStartAssignmentModal _003C_003E4__this;

		public _003C_003Ec__DisplayClass51_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_1
	{
		public int attrId;

		public _003C_003Ec__DisplayClass51_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass51_1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_2
	{
		public GameObject btn;

		public _003C_003Ec__DisplayClass51_1 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass51_2()
		{
			throw null;
		}

		internal void _003CChooseSearchAttribute_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public ScoutStartAssignmentModal _003C_003E4__this;

		public int attributeId;

		public _003C_003Ec__DisplayClass53_0()
		{
			throw null;
		}

		internal void _003CAddSelectedAttribute_003Eb__0()
		{
			throw null;
		}
	}

	public Dictionary<ScoutAssignmentParameter, int> SCOUT_ASSIGNMENT_MIN_NUM_SELECTIONS;

	private Scout scout;

	private GameObject selectScoutPositionModal;

	private GameObject selectContinentButton;

	private GameObject selectCountryButton;

	private GameObject selectSquadStatusButton;

	private GameObject selectPositionButton;

	private GameObject selectAttributesButton;

	private GameObject countriesSelectedPanel;

	private GameObject squadStatusSelectedPanel;

	private GameObject positionsSelectedPanel;

	private GameObject attributesSelectedPanel;

	private GameObject durationPanel;

	private GameObject createButton;

	private GameObject repeatButton;

	public int[] searchContinents;

	public int numSelectableCountries;

	public int numSelectableRoles;

	public int numSelectablePositions;

	public int numSelectableAttributes;

	public int searchDuration;

	private int selectedContinent;

	private Dictionary<int, bool> selectedCountries;

	private bool[] scoutingFor;

	private Dictionary<int, bool> selectedPositions;

	private Dictionary<int, bool> selectedAttributes;

	public void DrawAssignScoutPopup(int scoutId)
	{
		throw null;
	}

	public void ChooseSearchContinent()
	{
		throw null;
	}

	public void ToggleContinentButton(GameObject modal, int contID)
	{
		throw null;
	}

	public void ConfirmSearchContinent(int continentId)
	{
		throw null;
	}

	public bool CanSelectAnotherCountry()
	{
		throw null;
	}

	public void ChooseSearchCountry()
	{
		throw null;
	}

	public bool IsCountrySelectable(int countryID)
	{
		throw null;
	}

	public void ToggleSearchCountry(int countryID, GameObject button)
	{
		throw null;
	}

	public void AddSelectedCountry(int countryID)
	{
		throw null;
	}

	public void RemoveSelectedCountry(int countryID)
	{
		throw null;
	}

	public bool CanSelectAnotherSquadStatus()
	{
		throw null;
	}

	public void ChooseSearchSquadStatus()
	{
		throw null;
	}

	public void ToggleSearchSquadStatus(int squadStatusId, GameObject button)
	{
		throw null;
	}

	public void AddSelectedSquadStatus(int squadStatusId)
	{
		throw null;
	}

	public void RemoveSelectedSquadStatus(int squadStatusId)
	{
		throw null;
	}

	public void ChooseSearchPosition()
	{
		throw null;
	}

	public void SetPitchPositionColor(bool isOn, int positionId)
	{
		throw null;
	}

	public void ToggleSearchPosition(int positionId, bool forceOn = false)
	{
		throw null;
	}

	public void ToggleSelectAllSearchPosition()
	{
		throw null;
	}

	public void DeselectSearchPosition()
	{
		throw null;
	}

	public void SelectAllSearchPosition()
	{
		throw null;
	}

	public void AddSelectedPosition(int positionId)
	{
		throw null;
	}

	public void RemoveSelectedPosition(int positionId)
	{
		throw null;
	}

	public bool CanSelectAnotherAttribute()
	{
		throw null;
	}

	public void ChooseSearchAttribute()
	{
		throw null;
	}

	public void ToggleSearchAttribute(int attributeId, bool isKeeper, GameObject button)
	{
		throw null;
	}

	public void AddSelectedAttribute(int attributeId, bool isKeeper)
	{
		throw null;
	}

	public void RemoveSelectedAttribute(int attributeId)
	{
		throw null;
	}

	public void ClearSearchAttributes()
	{
		throw null;
	}

	public void UpdateDurationDays(int days)
	{
		throw null;
	}

	public int GetNumSelectedScoutParameter(ScoutAssignmentParameter param)
	{
		throw null;
	}

	public void UpdateSelectionCount(ScoutAssignmentParameter param)
	{
		throw null;
	}

	public void UpdateCreateButton()
	{
		throw null;
	}

	public List<int> GetPreviousPositions(int bin)
	{
		throw null;
	}

	public void RemoveAllSelected()
	{
		throw null;
	}

	public void FillPreviousReport()
	{
		throw null;
	}

	public void CreateScoutSearch()
	{
		throw null;
	}

	public Color32 GetToggleColour(bool isOn)
	{
		throw null;
	}

	public ScoutStartAssignmentModal()
	{
		throw null;
	}

	private void _003CDrawAssignScoutPopup_003Eb__27_0()
	{
		throw null;
	}

	private void _003CDrawAssignScoutPopup_003Eb__27_1()
	{
		throw null;
	}

	private void _003CDrawAssignScoutPopup_003Eb__27_2()
	{
		throw null;
	}

	private void _003CDrawAssignScoutPopup_003Eb__27_3()
	{
		throw null;
	}

	private void _003CDrawAssignScoutPopup_003Eb__27_4()
	{
		throw null;
	}

	private void _003CDrawAssignScoutPopup_003Eb__27_5()
	{
		throw null;
	}

	private void _003CChooseSearchCountry_003Eb__32_0()
	{
		throw null;
	}
}
