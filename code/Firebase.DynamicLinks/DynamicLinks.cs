// namespace: Firebase.DynamicLinks
// kind: class
// source: dump.cs lines 365421-365451

public sealed class DynamicLinks // TypeDefIndex: 6437
{
	// Fields
	private static FirebaseApp app; // 0x0
	private static EventHandler<ReceivedDynamicLinkEventArgs> DynamicLinkReceivedInternal; // 0x8

	// Methods

	// RVA: 0x2B9D314 Offset: 0x2B9D314 VA: 0x2B9D314
	private static void .cctor() { }

	// RVA: 0x2B9D38C Offset: 0x2B9D38C VA: 0x2B9D38C
	public static void add_DynamicLinkReceived(EventHandler<ReceivedDynamicLinkEventArgs> value) { }

	// RVA: 0x2B9D680 Offset: 0x2B9D680 VA: 0x2B9D680
	public static void remove_DynamicLinkReceived(EventHandler<ReceivedDynamicLinkEventArgs> value) { }

	// RVA: 0x2B9D484 Offset: 0x2B9D484 VA: 0x2B9D484
	internal static void add_DynamicLinkReceivedInternal(EventHandler<ReceivedDynamicLinkEventArgs> value) { }

	// RVA: 0x2B9D778 Offset: 0x2B9D778 VA: 0x2B9D778
	internal static void remove_DynamicLinkReceivedInternal(EventHandler<ReceivedDynamicLinkEventArgs> value) { }

	// RVA: 0x2B9D870 Offset: 0x2B9D870 VA: 0x2B9D870
	internal static void NotifyDynamicLinkReceived(ReceivedDynamicLink dynamicLink) { }

	// RVA: 0x2B9D57C Offset: 0x2B9D57C VA: 0x2B9D57C
	private static void CreateOrDestroyListener() { }
}

// Namespace: 
