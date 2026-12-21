// namespace: System.Net
// kind: class
// source: dump.cs lines 218813-218865

public class NetworkCredential : ICredentials // TypeDefIndex: 2829
{
	// Fields
	private string m_domain; // 0x10
	private string m_userName; // 0x18
	private SecureString m_password; // 0x20

	// Properties
	public string UserName { get; set; }
	public string Password { get; set; }
	public string Domain { get; set; }

	// Methods

	// RVA: 0x1DE469C Offset: 0x1DE469C VA: 0x1DE469C
	public void .ctor(string userName, string password) { }

	// RVA: 0x1DE470C Offset: 0x1DE470C VA: 0x1DE470C
	public void .ctor(string userName, string password, string domain) { }

	// RVA: 0x1DE48F8 Offset: 0x1DE48F8 VA: 0x1DE48F8
	public string get_UserName() { }

	// RVA: 0x1DE47EC Offset: 0x1DE47EC VA: 0x1DE47EC
	public void set_UserName(string value) { }

	// RVA: 0x1DE4900 Offset: 0x1DE4900 VA: 0x1DE4900
	public string get_Password() { }

	// RVA: 0x1DE485C Offset: 0x1DE485C VA: 0x1DE485C
	public void set_Password(string value) { }

	// RVA: 0x1DE4918 Offset: 0x1DE4918 VA: 0x1DE4918
	public string get_Domain() { }

	// RVA: 0x1DE4888 Offset: 0x1DE4888 VA: 0x1DE4888
	public void set_Domain(string value) { }

	// RVA: 0x1DE4920 Offset: 0x1DE4920 VA: 0x1DE4920
	internal string InternalGetUserName() { }

	// RVA: 0x1DE490C Offset: 0x1DE490C VA: 0x1DE490C
	internal string InternalGetPassword() { }

	// RVA: 0x1DE4928 Offset: 0x1DE4928 VA: 0x1DE4928
	internal string InternalGetDomain() { }

	// RVA: 0x1DE4930 Offset: 0x1DE4930 VA: 0x1DE4930 Slot: 4
	public NetworkCredential GetCredential(Uri uri, string authType) { }
}

// Namespace: System.Net
[Serializable]
