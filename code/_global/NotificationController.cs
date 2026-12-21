// namespace: (global)
// kind: class
// source: dump.cs lines 522934-522981

public static class NotificationController // TypeDefIndex: 10221
{
	// Fields
	private static Manager instance; // 0x0
	public const int TYPE_FREE_PACK_4_HOURS = 1;
	public const int TYPE_FREE_PACK_12_HOURS = 2;
	public const int TYPE_FREE_PACK_24_HOURS = 3;
	public const int TYPE_NEXT_MATCH_12_HOURS = 101;
	public const int TYPE_NEXT_MATCH_24_HOURS = 102;
	public const int TYPE_NEXT_MATCH_48_HOURS = 103;
	public const int TYPE_NEXT_MATCH_72_HOURS = 104;
	public const int TYPE_MATCH_FRIENDLY = 201;
	public const int TYPE_MATCH_FIRST_SEASON = 202;
	public const int TYPE_TRANSFER_WINDOW_OPEN = 301;
	public const int TYPE_TRANSFER_WINDOW_CLOSING = 302;
	public const int TYPE_TRANSFER_WINDOW_APPROACHING = 302;
	public const int TYPE_NEW_OFFER_12 = 401;
	public const int TYPE_NEW_OFFER_18 = 402;
	public const int TYPE_NEW_OFFER_21 = 403;
	public const int TYPE_NEW_OFFER_23 = 404;
	public const int TYPE_SUPER_OFFER = 405;
	public const int TYPE_SOCIAL = 406;

	// Methods

	// RVA: 0x129EED0 Offset: 0x129EED0 VA: 0x129EED0
	public static void InitialiseNotificationsPlugin() { }

	// RVA: 0x129EF70 Offset: 0x129EF70 VA: 0x129EF70
	private static void ScheduleNotificationsForFirstTime() { }

	// RVA: 0x129F2DC Offset: 0x129F2DC VA: 0x129F2DC
	public static void ScheduleNotification(int time, string subject, string message, int type) { }

	// RVA: 0x129F100 Offset: 0x129F100 VA: 0x129F100
	public static void ScheduleFreePack() { }

	// RVA: 0x129F380 Offset: 0x129F380 VA: 0x129F380
	public static void CancelScheduledNotifications() { }

	// RVA: 0x129F478 Offset: 0x129F478 VA: 0x129F478
	public static void CancelScheduledNotificationsByType(int type) { }

	// RVA: 0x129F520 Offset: 0x129F520 VA: 0x129F520
	public static void ScheduleNextMatchReminders(string yourClub, string opponentClub) { }
}

// Namespace: 
