// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83308-83379

public sealed class CspParameters // TypeDefIndex: 973
{
	// Fields
	public int ProviderType; // 0x10
	public string ProviderName; // 0x18
	public string KeyContainerName; // 0x20
	public int KeyNumber; // 0x28
	private int m_flags; // 0x2C
	private CryptoKeySecurity m_cryptoKeySecurity; // 0x30
	private SecureString m_keyPassword; // 0x38
	private IntPtr m_parentWindowHandle; // 0x40

	// Properties
	public CspProviderFlags Flags { get; set; }
	public CryptoKeySecurity CryptoKeySecurity { get; set; }
	public SecureString KeyPassword { get; set; }
	public IntPtr ParentWindowHandle { get; set; }

	// Methods

	// RVA: 0x22CCB4C Offset: 0x22CCB4C VA: 0x22CCB4C
	public CspProviderFlags get_Flags() { }

	// RVA: 0x22CCB54 Offset: 0x22CCB54 VA: 0x22CCB54
	public void set_Flags(CspProviderFlags value) { }

	// RVA: 0x22CCC64 Offset: 0x22CCC64 VA: 0x22CCC64
	public CryptoKeySecurity get_CryptoKeySecurity() { }

	// RVA: 0x22CCC6C Offset: 0x22CCC6C VA: 0x22CCC6C
	public void set_CryptoKeySecurity(CryptoKeySecurity value) { }

	// RVA: 0x22CCC74 Offset: 0x22CCC74 VA: 0x22CCC74
	public SecureString get_KeyPassword() { }

	// RVA: 0x22CCC7C Offset: 0x22CCC7C VA: 0x22CCC7C
	public void set_KeyPassword(SecureString value) { }

	// RVA: 0x22CCCCC Offset: 0x22CCCCC VA: 0x22CCCCC
	public IntPtr get_ParentWindowHandle() { }

	// RVA: 0x22CCCD4 Offset: 0x22CCCD4 VA: 0x22CCCD4
	public void set_ParentWindowHandle(IntPtr value) { }

	// RVA: 0x22CCCDC Offset: 0x22CCCDC VA: 0x22CCCDC
	public void .ctor() { }

	// RVA: 0x22CCD5C Offset: 0x22CCD5C VA: 0x22CCD5C
	public void .ctor(int dwTypeIn) { }

	// RVA: 0x22CCD68 Offset: 0x22CCD68 VA: 0x22CCD68
	public void .ctor(int dwTypeIn, string strProviderNameIn) { }

	// RVA: 0x22CCCEC Offset: 0x22CCCEC VA: 0x22CCCEC
	public void .ctor(int dwTypeIn, string strProviderNameIn, string strContainerNameIn) { }

	// RVA: 0x22CCDCC Offset: 0x22CCDCC VA: 0x22CCDCC
	public void .ctor(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, SecureString keyPassword) { }

	// RVA: 0x22CCE00 Offset: 0x22CCE00 VA: 0x22CCE00
	public void .ctor(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, IntPtr parentWindowHandle) { }

	// RVA: 0x22CCD70 Offset: 0x22CCD70 VA: 0x22CCD70
	internal void .ctor(int providerType, string providerName, string keyContainerName, CspProviderFlags flags) { }

	// RVA: 0x22CCE38 Offset: 0x22CCE38 VA: 0x22CCE38
	internal void .ctor(CspParameters parameters) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91270 Offset: 0xD91270 VA: 0xD91270
[Serializable]
