using System;
using System.Collections.Generic;

public static class UserManagerProfileData
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ManagerTrait, bool> _003C_003E9__11_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CPopulateStaticManagerTraits_003Eb__11_0(ManagerTrait i)
		{
			throw null;
		}
	}

	public static List<ManagerTrait> StaticTraits;

	public static Dictionary<int, UserManagerLevel> StaticManagerLevels;

	public static UserManagerProfile UserManagerProfile;

	public const string SaveFileUserProfile = "sm21_User_Profile";

	public const int GamesNeedForCareerEntry = 10;

	public const int MaxManagerLevels = 50;

	public const int PointsAwardWinMatch = 25;

	public const int PointsAwardWinComp = 100;

	public static bool NeedNewProfile;

	public static void LoadUserManagerProfile()
	{
		throw null;
	}

	public static void SaveUserManagerProfile()
	{
		throw null;
	}

	public static void PopulateStaticManagerTraits()
	{
		throw null;
	}

	public static void PopulateUserManagerLevels()
	{
		throw null;
	}

	static UserManagerProfileData()
	{
		throw null;
	}
}
