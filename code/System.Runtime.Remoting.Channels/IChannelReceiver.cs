// namespace: System.Runtime.Remoting.Channels
// kind: interface
// source: dump.cs lines 92596-92611

public interface IChannelReceiver : IChannel // TypeDefIndex: 1237
{
	// Properties
	public abstract object ChannelData { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract object get_ChannelData();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void StartListening(object data);
}

// Namespace: System.Runtime.Remoting.Channels
[ComVisibleAttribute] // RVA: 0xD91F88 Offset: 0xD91F88 VA: 0xD91F88
