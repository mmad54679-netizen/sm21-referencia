using System.Collections.Generic;
using UnityEngine;

public class DebugDataTool : MonoBehaviour
{
	private enum Tabs
	{
		Facilities,
		FacilityVals,
		Finances,
		ManagerLevels,
		ManagerTraits,
		Training
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Tabs tab;

		public DebugDataTool _003C_003E4__this;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CDrawTabs_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public DebugDataTool _003C_003E4__this;

		public Tabs tab;

		public KeyValuePair<string, object> data;

		public GameObject newRow;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal void _003CCreateRowForData_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public DebugDataTool _003C_003E4__this;

		public GameObject newRow;

		public FacilityLevel level;

		public int tree;

		public _003C_003Ec__DisplayClass19_0()
		{
			throw null;
		}

		internal void _003CDrawFacilityValues_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public DebugDataTool _003C_003E4__this;

		public GameObject newRow;

		public ManagerTrait trait;

		public _003C_003Ec__DisplayClass23_0()
		{
			throw null;
		}

		internal void _003CDrawManagerTrait_003Eb__0()
		{
			throw null;
		}
	}

	public bool hasInit;

	private Tabs currentTab;

	private Dictionary<string, Dictionary<string, object>> ChangesMade;

	private bool facilityChangesMade;

	private bool managerTraitChangesMade;

	private static Dictionary<Tabs, string> TabNames;

	public void Init()
	{
		throw null;
	}

	private void InitExportButton()
	{
		throw null;
	}

	private void DrawTabs()
	{
		throw null;
	}

	private void ToggleHeading(Tabs tab)
	{
		throw null;
	}

	private void DrawData(Tabs tab)
	{
		throw null;
	}

	private void DestroyOldRows()
	{
		throw null;
	}

	private void DrawGenericData(Tabs tab, Dictionary<string, object> values)
	{
		throw null;
	}

	private void CreateRowForData(KeyValuePair<string, object> data, int count, Tabs tab)
	{
		throw null;
	}

	private void EditValueFromTab(Tabs tab, KeyValuePair<string, object> data, string newVal)
	{
		throw null;
	}

	private void AddChangeToDictionary(string className, KeyValuePair<string, object> data)
	{
		throw null;
	}

	private void ClearOrAddClassToChanges(string className)
	{
		throw null;
	}

	private void DrawFacilityTreeData(Tabs tab, Dictionary<int, FacilityTree> values)
	{
		throw null;
	}

	private void DrawFacilityValues(FacilityLevel level, int tree)
	{
		throw null;
	}

	private void EditFacility(GameObject row, int id, int tree)
	{
		throw null;
	}

	private void CreateFacilityTreeHeader(int tree)
	{
		throw null;
	}

	private void DrawManagerTraitData(Tabs tab, List<ManagerTrait> values)
	{
		throw null;
	}

	private void DrawManagerTrait(ManagerTrait trait)
	{
		throw null;
	}

	private void EditManagerTrait(GameObject row, int traitID)
	{
		throw null;
	}

	private object GetClassFromTab(Tabs tab)
	{
		throw null;
	}

	private Dictionary<string, object> GetValuesFromClass(Tabs tab)
	{
		throw null;
	}

	private Dictionary<string, object> GetValuesFromFields(object classType)
	{
		throw null;
	}

	private Dictionary<string, object> GetValuesFromFacilities(object classType)
	{
		throw null;
	}

	public void CreateGenericJSONFiles()
	{
		throw null;
	}

	public void CreateFacilitiesJSONFile()
	{
		throw null;
	}

	public void CreateManagerTraitsJSONFile()
	{
		throw null;
	}

	public DebugDataTool()
	{
		throw null;
	}

	static DebugDataTool()
	{
		throw null;
	}

	private void _003CInitExportButton_003Eb__8_0()
	{
		throw null;
	}
}
