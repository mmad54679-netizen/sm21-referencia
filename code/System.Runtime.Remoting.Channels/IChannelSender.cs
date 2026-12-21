// namespace: System.Runtime.Remoting.Channels
// kind: interface
// source: dump.cs lines 92612-92621

public interface IChannelSender : IChannel // TypeDefIndex: 1238
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI);
}

// Namespace: System.Runtime.Remoting.Channels
[ComVisibleAttribute] // RVA: 0xD91F9C Offset: 0xD91F9C VA: 0xD91F9C
