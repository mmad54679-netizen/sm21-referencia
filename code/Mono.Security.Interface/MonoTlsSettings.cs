// namespace: Mono.Security.Interface
// kind: class
// source: dump.cs lines 171981-172134

public sealed class MonoTlsSettings // TypeDefIndex: 1657
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xD9D1DC Offset: 0xD9D1DC VA: 0xD9D1DC
	private MonoRemoteCertificateValidationCallback <RemoteCertificateValidationCallback>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xD9D1EC Offset: 0xD9D1EC VA: 0xD9D1EC
	private MonoLocalCertificateSelectionCallback <ClientCertificateSelectionCallback>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xD9D1FC Offset: 0xD9D1FC VA: 0xD9D1FC
	private Nullable<DateTime> <CertificateValidationTime>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xD9D20C Offset: 0xD9D20C VA: 0xD9D20C
	private X509CertificateCollection <TrustAnchors>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xD9D21C Offset: 0xD9D21C VA: 0xD9D21C
	private object <UserSettings>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xD9D22C Offset: 0xD9D22C VA: 0xD9D22C
	private string[] <CertificateSearchPaths>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xD9D23C Offset: 0xD9D23C VA: 0xD9D23C
	private bool <SendCloseNotify>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xD9D24C Offset: 0xD9D24C VA: 0xD9D24C
	private Nullable<TlsProtocols> <EnabledProtocols>k__BackingField; // 0x4C
	[CompilerGeneratedAttribute] // RVA: 0xD9D25C Offset: 0xD9D25C VA: 0xD9D25C
	private CipherSuiteCode[] <EnabledCiphers>k__BackingField; // 0x58
	private bool cloned; // 0x60
	private bool checkCertName; // 0x61
	private bool checkCertRevocationStatus; // 0x62
	private Nullable<bool> useServicePointManagerCallback; // 0x63
	private bool skipSystemValidators; // 0x65
	private bool callbackNeedsChain; // 0x66
	private ICertificateValidator certificateValidator; // 0x68
	private static MonoTlsSettings defaultSettings; // 0x0

	// Properties
	public MonoRemoteCertificateValidationCallback RemoteCertificateValidationCallback { get; set; }
	public MonoLocalCertificateSelectionCallback ClientCertificateSelectionCallback { get; set; }
	public Nullable<bool> UseServicePointManagerCallback { get; set; }
	public bool CallbackNeedsCertificateChain { get; }
	public Nullable<DateTime> CertificateValidationTime { get; set; }
	public X509CertificateCollection TrustAnchors { get; set; }
	public object UserSettings { get; set; }
	internal string[] CertificateSearchPaths { get; set; }
	internal bool SendCloseNotify { get; set; }
	public Nullable<TlsProtocols> EnabledProtocols { get; set; }
	[CLSCompliantAttribute] // RVA: 0xD9D528 Offset: 0xD9D528 VA: 0xD9D528
	public CipherSuiteCode[] EnabledCiphers { get; set; }
	public static MonoTlsSettings DefaultSettings { get; }
	[ObsoleteAttribute] // RVA: 0xD9D53C Offset: 0xD9D53C VA: 0xD9D53C
	public ICertificateValidator CertificateValidator { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xD9D2CC Offset: 0xD9D2CC VA: 0xD9D2CC
	// RVA: 0x257004C Offset: 0x257004C VA: 0x257004C
	public MonoRemoteCertificateValidationCallback get_RemoteCertificateValidationCallback() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D2DC Offset: 0xD9D2DC VA: 0xD9D2DC
	// RVA: 0x2570054 Offset: 0x2570054 VA: 0x2570054
	public void set_RemoteCertificateValidationCallback(MonoRemoteCertificateValidationCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D2EC Offset: 0xD9D2EC VA: 0xD9D2EC
	// RVA: 0x257005C Offset: 0x257005C VA: 0x257005C
	public MonoLocalCertificateSelectionCallback get_ClientCertificateSelectionCallback() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D2FC Offset: 0xD9D2FC VA: 0xD9D2FC
	// RVA: 0x2570064 Offset: 0x2570064 VA: 0x2570064
	public void set_ClientCertificateSelectionCallback(MonoLocalCertificateSelectionCallback value) { }

	// RVA: 0x257006C Offset: 0x257006C VA: 0x257006C
	public Nullable<bool> get_UseServicePointManagerCallback() { }

	// RVA: 0x2570074 Offset: 0x2570074 VA: 0x2570074
	public void set_UseServicePointManagerCallback(Nullable<bool> value) { }

	// RVA: 0x257007C Offset: 0x257007C VA: 0x257007C
	public bool get_CallbackNeedsCertificateChain() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D30C Offset: 0xD9D30C VA: 0xD9D30C
	// RVA: 0x2570084 Offset: 0x2570084 VA: 0x2570084
	public Nullable<DateTime> get_CertificateValidationTime() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D31C Offset: 0xD9D31C VA: 0xD9D31C
	// RVA: 0x2570090 Offset: 0x2570090 VA: 0x2570090
	public void set_CertificateValidationTime(Nullable<DateTime> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D32C Offset: 0xD9D32C VA: 0xD9D32C
	// RVA: 0x2570098 Offset: 0x2570098 VA: 0x2570098
	public X509CertificateCollection get_TrustAnchors() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D33C Offset: 0xD9D33C VA: 0xD9D33C
	// RVA: 0x25700A0 Offset: 0x25700A0 VA: 0x25700A0
	public void set_TrustAnchors(X509CertificateCollection value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D34C Offset: 0xD9D34C VA: 0xD9D34C
	// RVA: 0x25700A8 Offset: 0x25700A8 VA: 0x25700A8
	public object get_UserSettings() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D35C Offset: 0xD9D35C VA: 0xD9D35C
	// RVA: 0x25700B0 Offset: 0x25700B0 VA: 0x25700B0
	public void set_UserSettings(object value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D36C Offset: 0xD9D36C VA: 0xD9D36C
	// RVA: 0x25700B8 Offset: 0x25700B8 VA: 0x25700B8
	internal string[] get_CertificateSearchPaths() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D37C Offset: 0xD9D37C VA: 0xD9D37C
	// RVA: 0x25700C0 Offset: 0x25700C0 VA: 0x25700C0
	internal void set_CertificateSearchPaths(string[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D38C Offset: 0xD9D38C VA: 0xD9D38C
	// RVA: 0x25700C8 Offset: 0x25700C8 VA: 0x25700C8
	internal bool get_SendCloseNotify() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D39C Offset: 0xD9D39C VA: 0xD9D39C
	// RVA: 0x25700D0 Offset: 0x25700D0 VA: 0x25700D0
	internal void set_SendCloseNotify(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D3AC Offset: 0xD9D3AC VA: 0xD9D3AC
	// RVA: 0x25700DC Offset: 0x25700DC VA: 0x25700DC
	public Nullable<TlsProtocols> get_EnabledProtocols() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D3BC Offset: 0xD9D3BC VA: 0xD9D3BC
	// RVA: 0x25700E4 Offset: 0x25700E4 VA: 0x25700E4
	public void set_EnabledProtocols(Nullable<TlsProtocols> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D3CC Offset: 0xD9D3CC VA: 0xD9D3CC
	// RVA: 0x25700EC Offset: 0x25700EC VA: 0x25700EC
	public CipherSuiteCode[] get_EnabledCiphers() { }

	[CompilerGeneratedAttribute] // RVA: 0xD9D3DC Offset: 0xD9D3DC VA: 0xD9D3DC
	// RVA: 0x25700F4 Offset: 0x25700F4 VA: 0x25700F4
	public void set_EnabledCiphers(CipherSuiteCode[] value) { }

	// RVA: 0x25700FC Offset: 0x25700FC VA: 0x25700FC
	public void .ctor() { }

	// RVA: 0x2570110 Offset: 0x2570110 VA: 0x2570110
	public static MonoTlsSettings get_DefaultSettings() { }

	// RVA: 0x25701A4 Offset: 0x25701A4 VA: 0x25701A4
	public static MonoTlsSettings CopyDefaultSettings() { }

	// RVA: 0x2570220 Offset: 0x2570220 VA: 0x2570220
	public ICertificateValidator get_CertificateValidator() { }

	[ObsoleteAttribute] // RVA: 0xD9D3EC Offset: 0xD9D3EC VA: 0xD9D3EC
	// RVA: 0x2570228 Offset: 0x2570228 VA: 0x2570228
	public MonoTlsSettings CloneWithValidator(ICertificateValidator validator) { }

	// RVA: 0x25701C0 Offset: 0x25701C0 VA: 0x25701C0
	public MonoTlsSettings Clone() { }

	// RVA: 0x25702B8 Offset: 0x25702B8 VA: 0x25702B8
	private void .ctor(MonoTlsSettings other) { }
}

// Namespace: Mono.Security.Interface
