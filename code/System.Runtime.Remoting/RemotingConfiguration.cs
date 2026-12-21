// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 90835-90913

public static class RemotingConfiguration // TypeDefIndex: 1178
{
	// Fields
	private static string applicationID; // 0x0
	private static string applicationName; // 0x8
	private static string processGuid; // 0x10
	private static bool defaultConfigRead; // 0x18
	private static bool defaultDelayedConfigRead; // 0x19
	private static string _errorMode; // 0x20
	private static Hashtable wellKnownClientEntries; // 0x28
	private static Hashtable activatedClientEntries; // 0x30
	private static Hashtable wellKnownServiceEntries; // 0x38
	private static Hashtable activatedServiceEntries; // 0x40
	private static Hashtable channelTemplates; // 0x48
	private static Hashtable clientProviderTemplates; // 0x50
	private static Hashtable serverProviderTemplates; // 0x58

	// Properties
	public static string ApplicationName { get; set; }
	public static string ProcessId { get; }

	// Methods

	// RVA: 0x1EE46E4 Offset: 0x1EE46E4 VA: 0x1EE46E4
	public static string get_ApplicationName() { }

	// RVA: 0x1EE474C Offset: 0x1EE474C VA: 0x1EE474C
	public static void set_ApplicationName(string value) { }

	// RVA: 0x1EE47B8 Offset: 0x1EE47B8 VA: 0x1EE47B8
	public static string get_ProcessId() { }

	// RVA: 0x1EE4880 Offset: 0x1EE4880 VA: 0x1EE4880
	internal static void LoadDefaultDelayedChannels() { }

	// RVA: 0x1EE4B74 Offset: 0x1EE4B74 VA: 0x1EE4B74
	public static ActivatedClientTypeEntry IsRemotelyActivatedClientType(Type svrType) { }

	// RVA: 0x1EE4CD4 Offset: 0x1EE4CD4 VA: 0x1EE4CD4
	public static WellKnownClientTypeEntry IsWellKnownClientType(Type svrType) { }

	// RVA: 0x1EE4E34 Offset: 0x1EE4E34 VA: 0x1EE4E34
	public static void RegisterActivatedClientType(ActivatedClientTypeEntry entry) { }

	// RVA: 0x1EE5090 Offset: 0x1EE5090 VA: 0x1EE5090
	public static void RegisterActivatedServiceType(ActivatedServiceTypeEntry entry) { }

	// RVA: 0x1EE51B4 Offset: 0x1EE51B4 VA: 0x1EE51B4
	public static void RegisterWellKnownClientType(WellKnownClientTypeEntry entry) { }

	// RVA: 0x1EE5410 Offset: 0x1EE5410 VA: 0x1EE5410
	public static void RegisterWellKnownServiceType(WellKnownServiceTypeEntry entry) { }

	// RVA: 0x1EE5678 Offset: 0x1EE5678 VA: 0x1EE5678
	internal static void RegisterChannelTemplate(ChannelData channel) { }

	// RVA: 0x1EE5704 Offset: 0x1EE5704 VA: 0x1EE5704
	internal static void RegisterClientProviderTemplate(ProviderData prov) { }

	// RVA: 0x1EE5790 Offset: 0x1EE5790 VA: 0x1EE5790
	internal static void RegisterServerProviderTemplate(ProviderData prov) { }

	// RVA: 0x1EE581C Offset: 0x1EE581C VA: 0x1EE581C
	internal static void RegisterChannels(ArrayList channels, bool onlyDelayed) { }

	// RVA: 0x1EE6430 Offset: 0x1EE6430 VA: 0x1EE6430
	internal static void RegisterTypes(ArrayList types) { }

	// RVA: 0x1EE68BC Offset: 0x1EE68BC VA: 0x1EE68BC
	public static bool CustomErrorsEnabled(bool isLocalRequest) { }

	// RVA: 0x1EE6988 Offset: 0x1EE6988 VA: 0x1EE6988
	internal static void SetCustomErrorsMode(string mode) { }

	// RVA: 0x1EE6AE0 Offset: 0x1EE6AE0 VA: 0x1EE6AE0
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting
