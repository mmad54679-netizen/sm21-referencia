// namespace: GooglePlayGames
// kind: class
// source: dump.cs lines 557416-557474

public class PlayGamesUserProfile : IUserProfile // TypeDefIndex: 11053
{
	// Fields
	private string mDisplayName; // 0x10
	private string mPlayerId; // 0x18
	private string mAvatarUrl; // 0x20
	private bool mImageLoading; // 0x28
	private Texture2D mImage; // 0x30

	// Properties
	public string userName { get; }
	public string id { get; }
	public bool isFriend { get; }
	public UserState state { get; }
	public Texture2D image { get; }
	public string AvatarURL { get; }

	// Methods

	// RVA: 0x1CE774C Offset: 0x1CE774C VA: 0x1CE774C
	internal void .ctor(string displayName, string playerId, string avatarUrl) { }

	// RVA: 0x1CE823C Offset: 0x1CE823C VA: 0x1CE823C
	protected void ResetIdentity(string displayName, string playerId, string avatarUrl) { }

	// RVA: 0x1CECE08 Offset: 0x1CECE08 VA: 0x1CECE08 Slot: 4
	public string get_userName() { }

	// RVA: 0x1CECE10 Offset: 0x1CECE10 VA: 0x1CECE10 Slot: 5
	public string get_id() { }

	// RVA: 0x1CECE18 Offset: 0x1CECE18 VA: 0x1CECE18 Slot: 6
	public bool get_isFriend() { }

	// RVA: 0x1CECE20 Offset: 0x1CECE20 VA: 0x1CECE20 Slot: 7
	public UserState get_state() { }

	// RVA: 0x1CECE28 Offset: 0x1CECE28 VA: 0x1CECE28 Slot: 8
	public Texture2D get_image() { }

	// RVA: 0x1CECFC0 Offset: 0x1CECFC0 VA: 0x1CECFC0
	public string get_AvatarURL() { }

	[IteratorStateMachineAttribute] // RVA: 0xE630DC Offset: 0xE630DC VA: 0xE630DC
	// RVA: 0x1CECF50 Offset: 0x1CECF50 VA: 0x1CECF50
	internal IEnumerator LoadImage() { }

	// RVA: 0x1CECFF4 Offset: 0x1CECFF4 VA: 0x1CECFF4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1CED124 Offset: 0x1CED124 VA: 0x1CED124 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1CED1D0 Offset: 0x1CED1D0 VA: 0x1CED1D0 Slot: 3
	public override string ToString() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3CBA8 Offset: 0xE3CBA8 VA: 0xE3CBA8
