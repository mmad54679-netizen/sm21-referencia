// namespace: UnityEngine.SocialPlatforms.Impl
// kind: class
// source: dump.cs lines 295082-295110

public class LocalUser : UserProfile, ILocalUser, IUserProfile // TypeDefIndex: 4657
{
	// Fields
	private IUserProfile[] m_Friends; // 0x40
	private bool m_Authenticated; // 0x48
	private bool m_Underage; // 0x49

	// Properties
	public bool authenticated { get; }

	// Methods

	// RVA: 0x2BBE5D8 Offset: 0x2BBE5D8 VA: 0x2BBE5D8
	public void .ctor() { }

	// RVA: 0x2BBE6DC Offset: 0x2BBE6DC VA: 0x2BBE6DC Slot: 8
	public void Authenticate(Action<bool, string> callback) { }

	// RVA: 0x2BBE7A8 Offset: 0x2BBE7A8 VA: 0x2BBE7A8
	public void SetAuthenticated(bool value) { }

	// RVA: 0x2BBE7B4 Offset: 0x2BBE7B4 VA: 0x2BBE7B4
	public void SetUnderage(bool value) { }

	// RVA: 0x2BBE7C0 Offset: 0x2BBE7C0 VA: 0x2BBE7C0 Slot: 9
	public bool get_authenticated() { }
}

// Namespace: UnityEngine.SocialPlatforms.Impl
