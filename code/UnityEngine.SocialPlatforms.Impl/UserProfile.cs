// namespace: UnityEngine.SocialPlatforms.Impl
// kind: class
// source: dump.cs lines 295111-295164

public class UserProfile : IUserProfile // TypeDefIndex: 4658
{
	// Fields
	protected string m_UserName; // 0x10
	protected string m_ID; // 0x18
	private string m_legacyID; // 0x20
	protected bool m_IsFriend; // 0x28
	protected UserState m_State; // 0x2C
	protected Texture2D m_Image; // 0x30
	private string m_gameID; // 0x38

	// Properties
	public string userName { get; }
	public string id { get; }
	public bool isFriend { get; }
	public UserState state { get; }

	// Methods

	// RVA: 0x2BBE63C Offset: 0x2BBE63C VA: 0x2BBE63C
	public void .ctor() { }

	// RVA: 0x2BBEB10 Offset: 0x2BBEB10 VA: 0x2BBEB10
	public void .ctor(string name, string id, bool friend, UserState state, Texture2D image) { }

	// RVA: 0x2BBEB6C Offset: 0x2BBEB6C VA: 0x2BBEB6C
	public void .ctor(string name, string teamId, string gameId, bool friend, UserState state, Texture2D image) { }

	// RVA: 0x2BBEBD4 Offset: 0x2BBEBD4 VA: 0x2BBEBD4 Slot: 3
	public override string ToString() { }

	// RVA: 0x2BBEDF4 Offset: 0x2BBEDF4 VA: 0x2BBEDF4
	public void SetUserName(string name) { }

	// RVA: 0x2BBEDFC Offset: 0x2BBEDFC VA: 0x2BBEDFC
	public void SetUserID(string id) { }

	// RVA: 0x2BBEE04 Offset: 0x2BBEE04 VA: 0x2BBEE04
	public void SetImage(Texture2D image) { }

	// RVA: 0x2BBEDDC Offset: 0x2BBEDDC VA: 0x2BBEDDC Slot: 4
	public string get_userName() { }

	// RVA: 0x2BBEDD4 Offset: 0x2BBEDD4 VA: 0x2BBEDD4 Slot: 5
	public string get_id() { }

	// RVA: 0x2BBEDE4 Offset: 0x2BBEDE4 VA: 0x2BBEDE4 Slot: 6
	public bool get_isFriend() { }

	// RVA: 0x2BBEDEC Offset: 0x2BBEDEC VA: 0x2BBEDEC Slot: 7
	public UserState get_state() { }
}

// Namespace: UnityEngine.SocialPlatforms.Impl
