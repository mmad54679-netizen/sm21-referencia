using System;
using System.Collections.Generic;
using UnityEngine;

public class TrainingScreen : FacilitiesTechTree
{
	public enum ScreenMode
	{
		DrillSelection,
		TrainingReport
	}

	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public int player;

		public float[] inputIncreases;

		public _003C_003Ec__DisplayClass31_0()
		{
			throw null;
		}

		internal void _003CDrawProgress_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawProgress_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawProgress_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public int player;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_1
	{
		public float[] inputIncreases;

		public _003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass32_1()
		{
			throw null;
		}

		internal void _003CUpdateProgress_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public TrainingScreen _003C_003E4__this;

		public int index;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_1
	{
		public int day;

		public _003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass33_1()
		{
			throw null;
		}

		internal void _003CDrawDrills_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public TrainingScreen _003C_003E4__this;

		public GameObject modal;

		public int time;

		public int day;

		public _003C_003Ec__DisplayClass38_0()
		{
			throw null;
		}

		internal void _003CDrawChooseDrillModal_003Eb__0(float _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CDrawChooseDrillModal_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_1
	{
		public int drillID;

		public _003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass38_1()
		{
			throw null;
		}

		internal void _003CDrawChooseDrillModal_003Eb__2(bool _003Cp0_003E)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__50_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__50_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__50_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__50_3;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__50_4;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__50_5;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__51_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__51_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__51_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__51_3;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__51_4;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__51_5;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__52_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__52_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__52_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__52_3;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__52_4;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__52_5;

		public static Func<KeyValuePair<int, string>, string> _003C_003E9__53_0;

		public static Func<KeyValuePair<int, string>, int> _003C_003E9__53_1;

		public static Func<KeyValuePair<int, string>, string> _003C_003E9__53_2;

		public static Func<KeyValuePair<int, string>, string> _003C_003E9__53_3;

		public static Func<KeyValuePair<int, string>, int> _003C_003E9__53_4;

		public static Func<KeyValuePair<int, string>, string> _003C_003E9__53_5;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__54_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__54_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__54_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__54_3;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__54_4;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__54_5;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__55_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__55_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__55_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__55_3;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__55_4;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__55_5;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__56_0;

		public static Func<KeyValuePair<int, float>, int> _003C_003E9__56_1;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__56_2;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__56_3;

		public static Func<KeyValuePair<int, float>, int> _003C_003E9__56_4;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__56_5;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__57_0;

		public static Func<KeyValuePair<int, float>, int> _003C_003E9__57_1;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__57_2;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__57_3;

		public static Func<KeyValuePair<int, float>, int> _003C_003E9__57_4;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__57_5;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__58_0;

		public static Func<KeyValuePair<int, float>, int> _003C_003E9__58_1;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__58_2;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__58_3;

		public static Func<KeyValuePair<int, float>, int> _003C_003E9__58_4;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__58_5;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CSortByPos_003Eb__50_0(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByPos_003Eb__50_1(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByPos_003Eb__50_2(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByPos_003Eb__50_3(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByPos_003Eb__50_4(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByPos_003Eb__50_5(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNum_003Eb__51_0(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByNum_003Eb__51_1(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNum_003Eb__51_2(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNum_003Eb__51_3(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByNum_003Eb__51_4(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNum_003Eb__51_5(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNat_003Eb__52_0(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByNat_003Eb__52_1(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNat_003Eb__52_2(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNat_003Eb__52_3(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByNat_003Eb__52_4(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByNat_003Eb__52_5(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal string _003CSortByName_003Eb__53_0(KeyValuePair<int, string> x)
		{
			throw null;
		}

		internal int _003CSortByName_003Eb__53_1(KeyValuePair<int, string> pair)
		{
			throw null;
		}

		internal string _003CSortByName_003Eb__53_2(KeyValuePair<int, string> pair)
		{
			throw null;
		}

		internal string _003CSortByName_003Eb__53_3(KeyValuePair<int, string> x)
		{
			throw null;
		}

		internal int _003CSortByName_003Eb__53_4(KeyValuePair<int, string> pair)
		{
			throw null;
		}

		internal string _003CSortByName_003Eb__53_5(KeyValuePair<int, string> pair)
		{
			throw null;
		}

		internal int _003CSortByRating_003Eb__54_0(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByRating_003Eb__54_1(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByRating_003Eb__54_2(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByRating_003Eb__54_3(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByRating_003Eb__54_4(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByRating_003Eb__54_5(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByAge_003Eb__55_0(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByAge_003Eb__55_1(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByAge_003Eb__55_2(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByAge_003Eb__55_3(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CSortByAge_003Eb__55_4(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CSortByAge_003Eb__55_5(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal float _003CSortByPhys_003Eb__56_0(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal int _003CSortByPhys_003Eb__56_1(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByPhys_003Eb__56_2(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByPhys_003Eb__56_3(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal int _003CSortByPhys_003Eb__56_4(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByPhys_003Eb__56_5(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByTech_003Eb__57_0(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal int _003CSortByTech_003Eb__57_1(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByTech_003Eb__57_2(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByTech_003Eb__57_3(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal int _003CSortByTech_003Eb__57_4(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByTech_003Eb__57_5(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByMent_003Eb__58_0(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal int _003CSortByMent_003Eb__58_1(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByMent_003Eb__58_2(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByMent_003Eb__58_3(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal int _003CSortByMent_003Eb__58_4(KeyValuePair<int, float> pair)
		{
			throw null;
		}

		internal float _003CSortByMent_003Eb__58_5(KeyValuePair<int, float> pair)
		{
			throw null;
		}
	}

	private const int ATTACKING_DRILL = 0;

	private const int DEFENDING_DRILL = 1;

	private const int PHYSICAL_DRILL = 2;

	public GameObject trainingScreen;

	public static Color32 attackingDrillColour;

	public static Color32 defendingDrillColour;

	public static Color32 physicalDrillColour;

	private int currentSel;

	private bool hasDrawnProgess;

	private List<float[]> increases;

	private float[] playerIncrease;

	private int[] techAttr;

	private int[] physAttr;

	private int[] mentAttr;

	private float sum;

	private List<int> trainedAttributes;

	private PlayerAttributes playerAttributesFuture;

	private PlayerAttributes playerAttributesCurrent;

	private AttrOpts opts;

	private PlayerSquad players;

	private Dictionary<int, int> blobs;

	public Sprite training_low;

	public Sprite training_mid;

	public Sprite training_high;

	public void drawTrainingScreen()
	{
		throw null;
	}

	public void SwitchContainer(bool drills)
	{
		throw null;
	}

	public void SwitchScreensFromInbox()
	{
		throw null;
	}

	public void switchScreens(int forceScreen = 0)
	{
		throw null;
	}

	public void UpdateTrainingScreen()
	{
		throw null;
	}

	public void UpdateDrills()
	{
		throw null;
	}

	public void DrawProgress()
	{
		throw null;
	}

	public void UpdateProgress()
	{
		throw null;
	}

	public void DrawDrills(int index)
	{
		throw null;
	}

	public void SetMatchDayFitnessInjury(int day)
	{
		throw null;
	}

	public Sprite GetIntensitySprite(int intensity)
	{
		throw null;
	}

	public string GetIntensityString(int intensity)
	{
		throw null;
	}

	public void UpdateDrillModal(GameObject modal, int intensity, int time, int day)
	{
		throw null;
	}

	public void DrawChooseDrillModal(int time, int day)
	{
		throw null;
	}

	public void SetDrillBtnColour(GameObject button, int drill)
	{
		throw null;
	}

	public void ShowCurrentDrill(GameObject modal, int time, int day)
	{
		throw null;
	}

	private List<int> GetMatchDaysThisWeek()
	{
		throw null;
	}

	private float GetTotalFitnessChange()
	{
		throw null;
	}

	private void DrawFitnessTitle()
	{
		throw null;
	}

	private void ClearDrills()
	{
		throw null;
	}

	private Color SetTextColour(float amount)
	{
		throw null;
	}

	public void SetSelectedDrill(GameObject modal)
	{
		throw null;
	}

	public void UpdateFitnessInjuryValues(int day)
	{
		throw null;
	}

	public static void SetMonthProgress(GameObject bar)
	{
		throw null;
	}

	public static Color32 GetDrillColour(int drillType)
	{
		throw null;
	}

	public void SortByPos(bool ascending)
	{
		throw null;
	}

	public void SortByNum(bool ascending)
	{
		throw null;
	}

	public void SortByNat(bool ascending)
	{
		throw null;
	}

	public void SortByName(bool ascending)
	{
		throw null;
	}

	public void SortByRating(bool ascending)
	{
		throw null;
	}

	public void SortByAge(bool ascending)
	{
		throw null;
	}

	public void SortByPhys(bool ascending)
	{
		throw null;
	}

	public void SortByTech(bool ascending)
	{
		throw null;
	}

	public void SortByMent(bool ascending)
	{
		throw null;
	}

	public TrainingScreen()
	{
		throw null;
	}

	static TrainingScreen()
	{
		throw null;
	}

	private void _003CdrawTrainingScreen_003Eb__25_0()
	{
		throw null;
	}

	private void _003CdrawTrainingScreen_003Eb__25_1()
	{
		throw null;
	}

	private void _003CdrawTrainingScreen_003Eb__25_2()
	{
		throw null;
	}

	private void _003CdrawTrainingScreen_003Eb__25_3()
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_0(bool _003Cp0_003E)
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_1(bool _003Cp0_003E)
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_2(bool _003Cp0_003E)
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_3(bool _003Cp0_003E)
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_4(bool _003Cp0_003E)
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_5(bool _003Cp0_003E)
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_6(bool _003Cp0_003E)
	{
		throw null;
	}

	private void _003CSwitchContainer_003Eb__26_7(bool _003Cp0_003E)
	{
		throw null;
	}
}
