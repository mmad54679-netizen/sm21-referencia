using System;
using System.Collections.Generic;

public class PlayerRespawnProfile
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<int[]> _003C_003E9__24_0;

		public static Comparison<int[]> _003C_003E9__29_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CInit_003Eb__24_0(int[] a, int[] b)
		{
			throw null;
		}

		internal int _003CRespawnProfileOrderNationalitiesByQuantity_003Eb__29_0(int[] a, int[] b)
		{
			throw null;
		}
	}

	public const byte CONST_AGECAT_U18 = 0;

	public const byte CONST_AGECAT_U21 = 1;

	public const byte CONST_AGECAT_ALL = 2;

	public const byte CONST_NUM_AGE_CATEGORIES = 3;

	public const byte CONST_NUM_YOUTH_AGE_CATEGORIES = 2;

	public const byte CONST_NUM_RATING_BANDINGS = 6;

	public const byte CONST_RATING_BANDING_60_69 = 0;

	public const byte CONST_RATING_BANDING_70_79 = 1;

	public const byte CONST_RATING_BANDING_80_84 = 2;

	public const byte CONST_RATING_BANDING_85_89 = 3;

	public const byte CONST_RATING_BANDING_90_94 = 4;

	public const byte CONST_RATING_BANDING_95_99 = 5;

	private bool isInitialised;

	public DateTime lastupdate;

	public int[,] origsummary;

	public int[,] currsummary;

	public int[,] diffsummary;

	public PlayerNationalityProfile[,,] origprofile;

	public PlayerNationalityProfile[,,] currprofile;

	public List<int> orderedAssociationIds;

	public int lastassocrespawn;

	public PlayerNationalityChance[,] nationalitychance;

	public int firstRespawnPlayerId;

	public PlayerRespawnProfile()
	{
		throw null;
	}

	public void Init()
	{
		throw null;
	}

	public void ReInit()
	{
		throw null;
	}

	internal void FillRespawnProfile(bool setOriginalRatings = false)
	{
		throw null;
	}

	public void ResetRespawnProfile()
	{
		throw null;
	}

	public void RespawnProfileSetNationalityChance()
	{
		throw null;
	}

	public void RespawnProfileOrderNationalitiesByQuantity()
	{
		throw null;
	}

	public void RespawnProfileAddPlayer(PlayerNationalityProfile[,,] profile, int position, byte age, byte rating, int countrydataid)
	{
		throw null;
	}

	public void RespawnProfileAddPlayerSummary(int[,] profile, byte age, byte rating)
	{
		throw null;
	}

	public bool FillSummaryForRequiredRespawns()
	{
		throw null;
	}

	public bool CheckSummaryForRequiredRespawns()
	{
		throw null;
	}

	public static int GetRespawnProfileAgeCategory(int age)
	{
		throw null;
	}

	public static byte GetRespawnProfileRatingBrand(byte rating)
	{
		throw null;
	}

	public static List<int[]> GetAssociationsPlayerCount()
	{
		throw null;
	}

	public static string GetRatingBandString(int band)
	{
		throw null;
	}
}
