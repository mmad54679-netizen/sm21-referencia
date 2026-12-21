// namespace: System.Runtime.Remoting.Channels
// kind: class
// source: dump.cs lines 92449-92487

internal class CrossAppDomainChannel : IChannel, IChannelSender, IChannelReceiver // TypeDefIndex: 1230
{
	// Fields
	private static object s_lock; // 0x0

	// Properties
	public virtual string ChannelName { get; }
	public virtual int ChannelPriority { get; }
	public virtual object ChannelData { get; }

	// Methods

	// RVA: 0x19FCD70 Offset: 0x19FCD70 VA: 0x19FCD70
	internal static void RegisterCrossAppDomainChannel() { }

	// RVA: 0x19FCE84 Offset: 0x19FCE84 VA: 0x19FCE84 Slot: 9
	public virtual string get_ChannelName() { }

	// RVA: 0x19FCECC Offset: 0x19FCECC VA: 0x19FCECC Slot: 10
	public virtual int get_ChannelPriority() { }

	// RVA: 0x19FCED4 Offset: 0x19FCED4 VA: 0x19FCED4 Slot: 11
	public virtual object get_ChannelData() { }

	// RVA: 0x19FCFE4 Offset: 0x19FCFE4 VA: 0x19FCFE4 Slot: 12
	public virtual void StartListening(object data) { }

	// RVA: 0x19FCFE8 Offset: 0x19FCFE8 VA: 0x19FCFE8 Slot: 13
	public virtual IMessageSink CreateMessageSink(string url, object data, out string uri) { }

	// RVA: 0x19FCE7C Offset: 0x19FCE7C VA: 0x19FCE7C
	public void .ctor() { }

	// RVA: 0x19FD3D0 Offset: 0x19FD3D0 VA: 0x19FD3D0
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting.Channels
[MonoTODOAttribute] // RVA: 0xD91ED8 Offset: 0xD91ED8 VA: 0xD91ED8
