// namespace: UnityEngine.SocialPlatforms
// kind: class
// source: dump.cs lines 294876-294921

public class Local : ISocialPlatform // TypeDefIndex: 4643
{
	// Fields
	private static LocalUser m_LocalUser; // 0x0
	private List<UserProfile> m_Friends; // 0x10
	private List<UserProfile> m_Users; // 0x18
	private List<AchievementDescription> m_AchievementDescriptions; // 0x20
	private List<Achievement> m_Achievements; // 0x28
	private List<Leaderboard> m_Leaderboards; // 0x30
	private Texture2D m_DefaultTexture; // 0x38

	// Properties
	public ILocalUser localUser { get; }

	// Methods

	// RVA: 0x2BBEE0C Offset: 0x2BBEE0C VA: 0x2BBEE0C Slot: 4
	public ILocalUser get_localUser() { }

	// RVA: 0x2BBEED8 Offset: 0x2BBEED8 VA: 0x2BBEED8 Slot: 5
	private void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<bool> callback) { }

	// RVA: 0x2BBF760 Offset: 0x2BBF760 VA: 0x2BBF760 Slot: 6
	private void UnityEngine.SocialPlatforms.ISocialPlatform.Authenticate(ILocalUser user, Action<bool, string> callback) { }

	// RVA: 0x2BBF884 Offset: 0x2BBF884 VA: 0x2BBF884 Slot: 7
	private bool UnityEngine.SocialPlatforms.ISocialPlatform.GetLoading(ILeaderboard board) { }

	// RVA: 0x2BBF924 Offset: 0x2BBF924 VA: 0x2BBF924
	private bool VerifyUser() { }

	// RVA: 0x2BBF0D8 Offset: 0x2BBF0D8 VA: 0x2BBF0D8
	private void PopulateStaticData() { }

	// RVA: 0x2BBEFE0 Offset: 0x2BBEFE0 VA: 0x2BBEFE0
	private Texture2D CreateDummyTexture(int width, int height) { }

	// RVA: 0x2BBD9B4 Offset: 0x2BBD9B4 VA: 0x2BBD9B4
	public void .ctor() { }

	// RVA: 0x2BBFA20 Offset: 0x2BBFA20 VA: 0x2BBFA20
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDDFA5C Offset: 0xDDFA5C VA: 0xDDFA5C
