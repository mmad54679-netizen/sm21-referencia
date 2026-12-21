// namespace: (global)
// kind: class
// source: dump.cs lines 522216-522255

public static class FirebaseEventLogger // TypeDefIndex: 10211
{
	// Fields
	public static readonly string SCREEN_VIEW_EVENT; // 0x0
	public static readonly string SCREEN_NAME_PARAM; // 0x8

	// Methods

	// RVA: 0x15AB754 Offset: 0x15AB754 VA: 0x15AB754
	public static string GetMatchPlayedString() { }

	// RVA: 0x15AB7E0 Offset: 0x15AB7E0 VA: 0x15AB7E0
	public static string GetClubString() { }

	// RVA: 0x15AB864 Offset: 0x15AB864 VA: 0x15AB864
	public static void LogInGamePurchaseEvent(string itemName, int creditsSpent) { }

	// RVA: 0x15ABB88 Offset: 0x15ABB88 VA: 0x15ABB88
	public static void LogEvent(string eventName, Dictionary<string, string> parameters) { }

	// RVA: 0x15ABDF4 Offset: 0x15ABDF4 VA: 0x15ABDF4
	public static void LogEvent(string eventName, string paramName, string paramVal) { }

	// RVA: 0x15ABF2C Offset: 0x15ABF2C VA: 0x15ABF2C
	public static void LogEvent(string eventName) { }

	// RVA: 0x15AC000 Offset: 0x15AC000 VA: 0x15AC000
	public static void LogScreenChange(int screenId) { }

	// RVA: 0x15AC120 Offset: 0x15AC120 VA: 0x15AC120
	private static string GetScreenEventName(int screenId) { }

	// RVA: 0x15AC3E8 Offset: 0x15AC3E8 VA: 0x15AC3E8
	public static string GetScreenName(int screenId) { }

	// RVA: 0x15AC44C Offset: 0x15AC44C VA: 0x15AC44C
	private static void .cctor() { }
}

// Namespace: 
