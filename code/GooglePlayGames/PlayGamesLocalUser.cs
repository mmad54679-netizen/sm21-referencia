// namespace: GooglePlayGames
// kind: class
// source: dump.cs lines 556778-556851

public class PlayGamesLocalUser : PlayGamesUserProfile, ILocalUser, IUserProfile // TypeDefIndex: 11037
{
	// Fields
	internal PlayGamesPlatform mPlatform; // 0x38
	private string emailAddress; // 0x40
	private PlayerStats mStats; // 0x48

	// Properties
	public IUserProfile[] friends { get; }
	public bool authenticated { get; }
	public bool underage { get; }
	public string userName { get; }
	public string id { get; }
	public bool isFriend { get; }
	public UserState state { get; }
	public string AvatarURL { get; }
	public string Email { get; }

	// Methods

	// RVA: 0x1CE76BC Offset: 0x1CE76BC VA: 0x1CE76BC
	internal void .ctor(PlayGamesPlatform plaf) { }

	// RVA: 0x1CE7794 Offset: 0x1CE7794 VA: 0x1CE7794 Slot: 11
	public void Authenticate(Action<bool> callback) { }

	// RVA: 0x1CE77B8 Offset: 0x1CE77B8 VA: 0x1CE77B8 Slot: 9
	public void Authenticate(Action<bool, string> callback) { }

	// RVA: 0x1CE77DC Offset: 0x1CE77DC VA: 0x1CE77DC
	public void Authenticate(Action<bool> callback, bool silent) { }

	// RVA: 0x1CE78B0 Offset: 0x1CE78B0 VA: 0x1CE78B0
	public void Authenticate(Action<bool, string> callback, bool silent) { }

	// RVA: 0x1CE79F0 Offset: 0x1CE79F0 VA: 0x1CE79F0 Slot: 12
	public void LoadFriends(Action<bool> callback) { }

	// RVA: 0x1CE7B44 Offset: 0x1CE7B44 VA: 0x1CE7B44 Slot: 13
	public IUserProfile[] get_friends() { }

	// RVA: 0x1CE7C68 Offset: 0x1CE7C68 VA: 0x1CE7C68
	public string GetIdToken() { }

	// RVA: 0x1CE7D70 Offset: 0x1CE7D70 VA: 0x1CE7D70 Slot: 10
	public bool get_authenticated() { }

	// RVA: 0x1CE7E48 Offset: 0x1CE7E48 VA: 0x1CE7E48 Slot: 14
	public bool get_underage() { }

	// RVA: 0x1CE7E50 Offset: 0x1CE7E50 VA: 0x1CE7E50 Slot: 15
	public string get_userName() { }

	// RVA: 0x1CE8284 Offset: 0x1CE8284 VA: 0x1CE8284 Slot: 16
	public string get_id() { }

	// RVA: 0x1CE8358 Offset: 0x1CE8358 VA: 0x1CE8358 Slot: 17
	public bool get_isFriend() { }

	// RVA: 0x1CE8360 Offset: 0x1CE8360 VA: 0x1CE8360 Slot: 18
	public UserState get_state() { }

	// RVA: 0x1CE8368 Offset: 0x1CE8368 VA: 0x1CE8368
	public string get_AvatarURL() { }

	// RVA: 0x1CE843C Offset: 0x1CE843C VA: 0x1CE843C
	public string get_Email() { }

	// RVA: 0x1CE85AC Offset: 0x1CE85AC VA: 0x1CE85AC
	public void GetStats(Action<CommonStatusCodes, PlayerStats> callback) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3CAD8 Offset: 0xE3CAD8 VA: 0xE3CAD8
