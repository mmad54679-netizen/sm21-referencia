// namespace: Firebase.DynamicLinks
// kind: class
// source: dump.cs lines 365144-365168

internal class FirebaseDynamicLinksPINVOKE // TypeDefIndex: 6427
{
	// Fields
	protected static FirebaseDynamicLinksPINVOKE.SWIGExceptionHelper swigExceptionHelper; // 0x0
	protected static FirebaseDynamicLinksPINVOKE.SWIGStringHelper swigStringHelper; // 0x8

	// Methods

	// RVA: 0x2B9E8B8 Offset: 0x2B9E8B8 VA: 0x2B9E8B8
	private static void .cctor() { }

	// RVA: 0x2B9DE2C Offset: 0x2B9DE2C VA: 0x2B9DE2C
	public static extern void SetListenerCallbacks(FirebaseDynamicLinks.Listener.DynamicLinkReceivedDelegate jarg1) { }

	// RVA: 0x2B9DF44 Offset: 0x2B9DF44 VA: 0x2B9DF44
	public static extern string DynamicLinkGetUrl(IntPtr jarg1) { }

	// RVA: 0x2B9E070 Offset: 0x2B9E070 VA: 0x2B9E070
	public static extern int DynamicLinkGetMatchStrength(IntPtr jarg1) { }

	// RVA: 0x2B9E174 Offset: 0x2B9E174 VA: 0x2B9E174
	public static extern void Fetch() { }
}

// Namespace: 
