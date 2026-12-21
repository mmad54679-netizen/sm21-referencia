// namespace: System.Runtime.Remoting.Channels
// kind: class
// source: dump.cs lines 92367-92423

public sealed class ChannelServices // TypeDefIndex: 1228
{
	// Fields
	private static ArrayList registeredChannels; // 0x0
	private static ArrayList delayedClientChannels; // 0x8
	private static CrossContextChannel _crossContextSink; // 0x10
	internal static string CrossContextUrl; // 0x18
	private static IList oldStartModeTypes; // 0x20

	// Properties
	internal static CrossContextChannel CrossContextChannel { get; }

	// Methods

	// RVA: 0x19FA198 Offset: 0x19FA198 VA: 0x19FA198
	internal static CrossContextChannel get_CrossContextChannel() { }

	// RVA: 0x19FA200 Offset: 0x19FA200 VA: 0x19FA200
	internal static IMessageSink CreateClientChannelSinkChain(string url, object remoteChannelData, out string objectUri) { }

	// RVA: 0x19FA9F4 Offset: 0x19FA9F4 VA: 0x19FA9F4
	internal static IMessageSink CreateClientChannelSinkChain(IChannelSender sender, string url, object[] channelDataArray, out string objectUri) { }

	[ObsoleteAttribute] // RVA: 0xD9AAB0 Offset: 0xD9AAB0 VA: 0xD9AAB0
	// RVA: 0x19FAC20 Offset: 0x19FAC20 VA: 0x19FAC20
	public static void RegisterChannel(IChannel chnl) { }

	// RVA: 0x19FAC88 Offset: 0x19FAC88 VA: 0x19FAC88
	public static void RegisterChannel(IChannel chnl, bool ensureSecurity) { }

	// RVA: 0x19FB4C4 Offset: 0x19FB4C4 VA: 0x19FB4C4
	internal static void RegisterChannelConfig(ChannelData channel) { }

	// RVA: 0x19FC014 Offset: 0x19FC014 VA: 0x19FC014
	private static object CreateProvider(ProviderData prov) { }

	// RVA: 0x19FC338 Offset: 0x19FC338 VA: 0x19FC338
	public static IMessage SyncDispatchMessage(IMessage msg) { }

	// RVA: 0x19FC410 Offset: 0x19FC410 VA: 0x19FC410
	private static ReturnMessage CheckIncomingMessage(IMessage msg) { }

	// RVA: 0x19FC69C Offset: 0x19FC69C VA: 0x19FC69C
	internal static IMessage CheckReturnMessage(IMessage callMsg, IMessage retMsg) { }

	// RVA: 0x19FCBE8 Offset: 0x19FCBE8 VA: 0x19FCBE8
	private static bool IsLocalCall(IMessage callMsg) { }

	// RVA: 0x19F99B0 Offset: 0x19F99B0 VA: 0x19F99B0
	internal static object[] GetCurrentChannelInfo() { }

	// RVA: 0x19FCBF0 Offset: 0x19FCBF0 VA: 0x19FCBF0
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting.Channels
[Serializable]
