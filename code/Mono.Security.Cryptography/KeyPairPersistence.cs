// namespace: Mono.Security.Cryptography
// kind: class
// source: dump.cs lines 2046-2160

internal class KeyPairPersistence // TypeDefIndex: 62
{
	// Fields
	private static bool _userPathExists; // 0x0
	private static string _userPath; // 0x8
	private static bool _machinePathExists; // 0x10
	private static string _machinePath; // 0x18
	private CspParameters _params; // 0x10
	private string _keyvalue; // 0x18
	private string _filename; // 0x20
	private string _container; // 0x28
	private static object lockobj; // 0x20

	// Properties
	public string Filename { get; }
	public string KeyValue { get; set; }
	public CspParameters Parameters { get; }
	private static string UserPath { get; }
	private static string MachinePath { get; }
	private bool CanChange { get; }
	private bool UseDefaultKeyContainer { get; }
	private bool UseMachineKeyStore { get; }
	private string ContainerName { get; }

	// Methods

	// RVA: 0x21DA2D0 Offset: 0x21DA2D0 VA: 0x21DA2D0
	public void .ctor(CspParameters parameters) { }

	// RVA: 0x21DA2D8 Offset: 0x21DA2D8 VA: 0x21DA2D8
	public void .ctor(CspParameters parameters, string keyPair) { }

	// RVA: 0x21DA428 Offset: 0x21DA428 VA: 0x21DA428
	public string get_Filename() { }

	// RVA: 0x21DB148 Offset: 0x21DB148 VA: 0x21DB148
	public string get_KeyValue() { }

	// RVA: 0x21DB150 Offset: 0x21DB150 VA: 0x21DB150
	public void set_KeyValue(string value) { }

	// RVA: 0x21DB174 Offset: 0x21DB174 VA: 0x21DB174
	public CspParameters get_Parameters() { }

	// RVA: 0x21DB17C Offset: 0x21DB17C VA: 0x21DB17C
	public bool Load() { }

	// RVA: 0x21DB3CC Offset: 0x21DB3CC VA: 0x21DB3CC
	public void Save() { }

	// RVA: 0x21DB8A4 Offset: 0x21DB8A4 VA: 0x21DB8A4
	public void Remove() { }

	// RVA: 0x21DAC20 Offset: 0x21DAC20 VA: 0x21DAC20
	private static string get_UserPath() { }

	// RVA: 0x21DA6FC Offset: 0x21DA6FC VA: 0x21DA6FC
	private static string get_MachinePath() { }

	// RVA: 0x21DB9EC Offset: 0x21DB9EC VA: 0x21DB9EC
	internal static bool _CanSecure(string root) { }

	// RVA: 0x21DB9F0 Offset: 0x21DB9F0 VA: 0x21DB9F0
	internal static bool _ProtectUser(string path) { }

	// RVA: 0x21DB9F4 Offset: 0x21DB9F4 VA: 0x21DB9F4
	internal static bool _ProtectMachine(string path) { }

	// RVA: 0x21DB9F8 Offset: 0x21DB9F8 VA: 0x21DB9F8
	internal static bool _IsUserProtected(string path) { }

	// RVA: 0x21DB9FC Offset: 0x21DB9FC VA: 0x21DB9FC
	internal static bool _IsMachineProtected(string path) { }

	// RVA: 0x21DBA00 Offset: 0x21DBA00 VA: 0x21DBA00
	private static bool CanSecure(string path) { }

	// RVA: 0x21DB80C Offset: 0x21DB80C VA: 0x21DB80C
	private static bool ProtectUser(string path) { }

	// RVA: 0x21DB774 Offset: 0x21DB774 VA: 0x21DB774
	private static bool ProtectMachine(string path) { }

	// RVA: 0x21DB8BC Offset: 0x21DB8BC VA: 0x21DB8BC
	private static bool IsUserProtected(string path) { }

	// RVA: 0x21DB954 Offset: 0x21DB954 VA: 0x21DB954
	private static bool IsMachineProtected(string path) { }

	// RVA: 0x21DB164 Offset: 0x21DB164 VA: 0x21DB164
	private bool get_CanChange() { }

	// RVA: 0x21DBAD4 Offset: 0x21DBAD4 VA: 0x21DBAD4
	private bool get_UseDefaultKeyContainer() { }

	// RVA: 0x21DA6DC Offset: 0x21DA6DC VA: 0x21DA6DC
	private bool get_UseMachineKeyStore() { }

	// RVA: 0x21DA5B4 Offset: 0x21DA5B4 VA: 0x21DA5B4
	private string get_ContainerName() { }

	// RVA: 0x21DA380 Offset: 0x21DA380 VA: 0x21DA380
	private CspParameters Copy(CspParameters p) { }

	// RVA: 0x21DB2B8 Offset: 0x21DB2B8 VA: 0x21DB2B8
	private void FromXml(string xml) { }

	// RVA: 0x21DB5AC Offset: 0x21DB5AC VA: 0x21DB5AC
	private string ToXml() { }

	// RVA: 0x21DBAF4 Offset: 0x21DBAF4 VA: 0x21DBAF4
	private static void .cctor() { }
}

// Namespace: Mono.Security.Cryptography
