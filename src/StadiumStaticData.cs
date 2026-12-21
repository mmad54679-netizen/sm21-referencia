using System.Collections.Generic;

public class StadiumStaticData
{
	public class StadiumBuilding
	{
		public byte[] stands;

		public byte[] roof;

		public StadiumBuilding(byte[] Stands, byte[] Roofs)
		{
			throw null;
		}
	}

	private static Dictionary<short, StadiumBuilding> _003CStadiumList_003Ek__BackingField;

	private static Dictionary<int, StadiumCapacities> _003CStadiumPieceCapacitiesList_003Ek__BackingField;

	private static Dictionary<int, StadiumBuildTimes> _003CStadiumPieceConstructDaysList_003Ek__BackingField;

	private static bool isLoaded;

	public static Dictionary<short, StadiumBuilding> StadiumList
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public static Dictionary<int, StadiumCapacities> StadiumPieceCapacitiesList
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public static Dictionary<int, StadiumBuildTimes> StadiumPieceConstructDaysList
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	internal static void Load()
	{
		throw null;
	}

	private static void LoadStadiumList()
	{
		throw null;
	}

	private static void LoadStadiumCapacitiesList()
	{
		throw null;
	}

	private static void LoadStadiumConstructDaysList()
	{
		throw null;
	}

	public static int GetStadiumPieceCapacity(int level, StadiumGenerator.StadiumPos pos)
	{
		throw null;
	}

	public static int GetStadiumPieceBuildDays(int level, StadiumGenerator.StadiumPos pos)
	{
		throw null;
	}

	public static StadiumBuilding GetFallbackStadium(short clubID)
	{
		throw null;
	}

	public StadiumStaticData()
	{
		throw null;
	}

	static StadiumStaticData()
	{
		throw null;
	}
}
