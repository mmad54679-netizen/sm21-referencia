using System;
using System.Collections.Generic;

public class CustomFormationController
{
	public enum CustomFormationError
	{
		LeftWing,
		RightWing,
		Column,
		Defence,
		Midfield,
		Forward
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<TacticsGridSpace, bool> _003C_003E9__27_0;

		public static Func<TacticsGridSpace, bool> _003C_003E9__27_1;

		public static Func<TacticsGridSpace, bool> _003C_003E9__28_0;

		public static Func<TacticsGridSpace, bool> _003C_003E9__28_1;

		public static Func<TacticsGridSpace, bool> _003C_003E9__28_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CSetCurrentWingCount_003Eb__27_0(TacticsGridSpace i)
		{
			throw null;
		}

		internal bool _003CSetCurrentWingCount_003Eb__27_1(TacticsGridSpace i)
		{
			throw null;
		}

		internal bool _003CSetCurrentPositionCount_003Eb__28_0(TacticsGridSpace i)
		{
			throw null;
		}

		internal bool _003CSetCurrentPositionCount_003Eb__28_1(TacticsGridSpace i)
		{
			throw null;
		}

		internal bool _003CSetCurrentPositionCount_003Eb__28_2(TacticsGridSpace i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public int column;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal bool _003CGetColumnCount_003Eb__0(TacticsGridSpace i)
		{
			throw null;
		}
	}

	public static CustomFormationController Instance;

	public static FormationPosData[] CustomFormationSpaces;

	public const int CustomFormationID1 = 28;

	public const int CustomFormationID2 = 29;

	public const int CustomFormationID3 = 30;

	public const int CustomFormationIDSoftSave = 31;

	public static List<int> CustomFormationIDs;

	public const int MaxColumnCount = 5;

	public const int MaxWingCount = 3;

	public const int MinDefenceCount = 2;

	public const int MinMidfieldCount = 2;

	public const int MinForwardCount = 1;

	private int currLeftWingCount;

	private int currRightWingCount;

	private int currDefenceCount;

	private int currMidfieldCount;

	private int currForwardCount;

	public List<TacticsGridSpace> TacticSpaces;

	public FormationPosData[] CurrentFormation;

	public static bool SoftSavedFormation;

	public static bool NewSavedFormation;

	public static CustomFormationController GetInstance()
	{
		throw null;
	}

	public static void LoadSavedFormations()
	{
		throw null;
	}

	public void InitCurrentFormation()
	{
		throw null;
	}

	public void SoftSaveCustomFormation()
	{
		throw null;
	}

	public void SetCurrentWingAndPositionCounts()
	{
		throw null;
	}

	private void SetCurrentWingCount()
	{
		throw null;
	}

	private void SetCurrentPositionCount()
	{
		throw null;
	}

	public static int GetColumnCount(int column)
	{
		throw null;
	}

	public static int GetWingCount(TacticsGridSpace.GridSection gridSection)
	{
		throw null;
	}

	public static int GetCurrentLeftWingCount()
	{
		throw null;
	}

	public static int GetCurrentRightWingCount()
	{
		throw null;
	}

	public static int GetMinimumPositionCount(TacticsGridSpace.PositionSection positionSection)
	{
		throw null;
	}

	public static int GetPositionCount(TacticsGridSpace.PositionSection positionSection)
	{
		throw null;
	}

	public static int GetCurrentDefenceCount()
	{
		throw null;
	}

	public static int GetCurrentMidfieldCount()
	{
		throw null;
	}

	public static int GetCurrentForwardCount()
	{
		throw null;
	}

	public void UpdateCurrentFormation(int formationIndex, TacticsGridSpace tacticSpace)
	{
		throw null;
	}

	public void CheckFormationExists()
	{
		throw null;
	}

	public static void ShowPositionError(TacticsGridSpace.PositionSection positionSection)
	{
		throw null;
	}

	private int FindCustomFormationSaveSlot()
	{
		throw null;
	}

	public static void ShowWingError(TacticsGridSpace.GridSection gridSection)
	{
		throw null;
	}

	public static void ShowColumnError()
	{
		throw null;
	}

	public CustomFormationController()
	{
		throw null;
	}

	static CustomFormationController()
	{
		throw null;
	}
}
