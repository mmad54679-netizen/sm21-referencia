// namespace: (global)
// kind: class
// source: dump.cs lines 466163-466196

public static class UserManagerProfileData // TypeDefIndex: 9007
{
	// Fields
	public static List<ManagerTrait> StaticTraits; // 0x0
	public static Dictionary<int, UserManagerLevel> StaticManagerLevels; // 0x8
	public static UserManagerProfile UserManagerProfile; // 0x10
	public const string SaveFileUserProfile = "sm21_User_Profile";
	public const int GamesNeedForCareerEntry = 10;
	public const int MaxManagerLevels = 50;
	public const int PointsAwardWinMatch = 25;
	public const int PointsAwardWinComp = 100;
	public static bool NeedNewProfile; // 0x18

	// Methods

	// RVA: 0x162B4B8 Offset: 0x162B4B8 VA: 0x162B4B8
	public static void LoadUserManagerProfile() { }

	// RVA: 0x162B67C Offset: 0x162B67C VA: 0x162B67C
	public static void SaveUserManagerProfile() { }

	// RVA: 0x162B72C Offset: 0x162B72C VA: 0x162B72C
	public static void PopulateStaticManagerTraits() { }

	// RVA: 0x162B974 Offset: 0x162B974 VA: 0x162B974
	public static void PopulateUserManagerLevels() { }

	// RVA: 0x162BAF4 Offset: 0x162BAF4 VA: 0x162BAF4
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE396E8 Offset: 0xE396E8 VA: 0xE396E8
[Serializable]
