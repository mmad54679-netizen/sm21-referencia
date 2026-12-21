// namespace: Firebase.Messaging
// kind: class
// source: dump.cs lines 365456-365508

public sealed class FirebaseMessaging // TypeDefIndex: 6439
{
	// Fields
	private static EventHandler<MessageReceivedEventArgs> MessageReceivedInternal; // 0x0
	private static EventHandler<TokenReceivedEventArgs> TokenReceivedInternal; // 0x8
	private static FirebaseMessaging.Listener listener; // 0x10

	// Methods

	// RVA: 0x2B8B24C Offset: 0x2B8B24C VA: 0x2B8B24C
	private static void .cctor() { }

	// RVA: 0x2B8B3AC Offset: 0x2B8B3AC VA: 0x2B8B3AC
	internal static void add_MessageReceivedInternal(EventHandler<MessageReceivedEventArgs> value) { }

	// RVA: 0x2B8B4A4 Offset: 0x2B8B4A4 VA: 0x2B8B4A4
	internal static void remove_MessageReceivedInternal(EventHandler<MessageReceivedEventArgs> value) { }

	// RVA: 0x2B8B59C Offset: 0x2B8B59C VA: 0x2B8B59C
	internal static void add_TokenReceivedInternal(EventHandler<TokenReceivedEventArgs> value) { }

	// RVA: 0x2B8B694 Offset: 0x2B8B694 VA: 0x2B8B694
	internal static void remove_TokenReceivedInternal(EventHandler<TokenReceivedEventArgs> value) { }

	// RVA: 0x2B8B78C Offset: 0x2B8B78C VA: 0x2B8B78C
	internal static void CreateOrDestroyListener() { }

	// RVA: 0x2B8BB08 Offset: 0x2B8BB08 VA: 0x2B8BB08
	public static void add_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	// RVA: 0x2B8BC00 Offset: 0x2B8BC00 VA: 0x2B8BC00
	public static void remove_MessageReceived(EventHandler<MessageReceivedEventArgs> value) { }

	// RVA: 0x2B8BCF8 Offset: 0x2B8BCF8 VA: 0x2B8BCF8
	public static void add_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

	// RVA: 0x2B8BDF0 Offset: 0x2B8BDF0 VA: 0x2B8BDF0
	public static void remove_TokenReceived(EventHandler<TokenReceivedEventArgs> value) { }

	// RVA: 0x2B8BEE8 Offset: 0x2B8BEE8 VA: 0x2B8BEE8
	private static void SetListenerCallbacks(FirebaseMessaging.Listener.MessageReceivedDelegate messageCallback, FirebaseMessaging.Listener.TokenReceivedDelegate tokenCallback) { }

	// RVA: 0x2B8B9E8 Offset: 0x2B8B9E8 VA: 0x2B8B9E8
	private static void SetListenerCallbacksEnabled(bool message_callback_enabled, bool token_callback_enabled) { }

	// RVA: 0x2B8BA84 Offset: 0x2B8BA84 VA: 0x2B8BA84
	private static void SendPendingEvents() { }

	// RVA: 0x2B8A8BC Offset: 0x2B8A8BC VA: 0x2B8A8BC
	internal static IntPtr MessageCopyNotification(IntPtr message) { }
}

// Namespace: 
