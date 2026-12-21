// namespace: GooglePlayGames.BasicApi.Nearby
// kind: interface
// source: dump.cs lines 570187-570198

public interface IMessageListener // TypeDefIndex: 11509
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnRemoteEndpointDisconnected(string remoteEndpointId);
}

// Namespace: GooglePlayGames.BasicApi.Nearby
