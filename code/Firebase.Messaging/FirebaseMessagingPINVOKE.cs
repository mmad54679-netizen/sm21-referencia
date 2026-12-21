// namespace: Firebase.Messaging
// kind: class
// source: dump.cs lines 365612-365672

internal class FirebaseMessagingPINVOKE // TypeDefIndex: 6445
{
	// Fields
	protected static FirebaseMessagingPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static FirebaseMessagingPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x2B8CF34 Offset: 0x2B8CF34 VA: 0x2B8CF34
	private static void .cctor() { }

	// RVA: 0x2B8CFD8 Offset: 0x2B8CFD8 VA: 0x2B8CFD8
	public static extern void delete_FirebaseNotification(HandleRef jarg1) { }

	// RVA: 0x2B8D058 Offset: 0x2B8D058 VA: 0x2B8D058
	public static extern string FirebaseNotification_Title_get(HandleRef jarg1) { }

	// RVA: 0x2B8D0F0 Offset: 0x2B8D0F0 VA: 0x2B8D0F0
	public static extern string FirebaseNotification_Body_get(HandleRef jarg1) { }

	// RVA: 0x2B8D188 Offset: 0x2B8D188 VA: 0x2B8D188
	public static extern string FirebaseNotification_Sound_get(HandleRef jarg1) { }

	// RVA: 0x2B8D220 Offset: 0x2B8D220 VA: 0x2B8D220
	public static extern string FirebaseNotification_Tag_get(HandleRef jarg1) { }

	// RVA: 0x2B8A794 Offset: 0x2B8A794 VA: 0x2B8A794
	public static extern void delete_FirebaseMessage(HandleRef jarg1) { }

	// RVA: 0x2B8ABB4 Offset: 0x2B8ABB4 VA: 0x2B8ABB4
	public static extern string FirebaseMessage_From_get(HandleRef jarg1) { }

	// RVA: 0x2B8AD20 Offset: 0x2B8AD20 VA: 0x2B8AD20
	public static extern IntPtr FirebaseMessage_Data_get(HandleRef jarg1) { }

	// RVA: 0x2B8ADA0 Offset: 0x2B8ADA0 VA: 0x2B8ADA0
	public static extern IntPtr FirebaseMessage_RawDataInternal_get(HandleRef jarg1) { }

	// RVA: 0x2B8AEBC Offset: 0x2B8AEBC VA: 0x2B8AEBC
	public static extern string FirebaseMessage_MessageType_get(HandleRef jarg1) { }

	// RVA: 0x2B8AFF0 Offset: 0x2B8AFF0 VA: 0x2B8AFF0
	public static extern string FirebaseMessage_Error_get(HandleRef jarg1) { }

	// RVA: 0x2B8B124 Offset: 0x2B8B124 VA: 0x2B8B124
	public static extern string FirebaseMessage_ErrorDescription_get(HandleRef jarg1) { }

	// RVA: 0x2B8BF84 Offset: 0x2B8BF84 VA: 0x2B8BF84
	public static extern void SetListenerCallbacks(FirebaseMessaging.Listener.MessageReceivedDelegate jarg1, FirebaseMessaging.Listener.TokenReceivedDelegate jarg2) { }

	// RVA: 0x2B8C028 Offset: 0x2B8C028 VA: 0x2B8C028
	public static extern void SetListenerCallbacksEnabled(bool jarg1, bool jarg2) { }

	// RVA: 0x2B8C0B8 Offset: 0x2B8C0B8 VA: 0x2B8C0B8
	public static extern void SendPendingEvents() { }

	// RVA: 0x2B8C128 Offset: 0x2B8C128 VA: 0x2B8C128
	public static extern IntPtr MessageCopyNotification(IntPtr jarg1) { }
}

// Namespace: 
