using UTNotifications;

public static class NotificationController
{
	private static UTNotifications.Manager instance;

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

	public static void InitialiseNotificationsPlugin()
	{
		throw null;
	}

	private static void ScheduleNotificationsForFirstTime()
	{
		throw null;
	}

	public static void ScheduleNotification(int time, string subject, string message, int type)
	{
		throw null;
	}

	public static void ScheduleFreePack()
	{
		throw null;
	}

	public static void CancelScheduledNotifications()
	{
		throw null;
	}

	public static void CancelScheduledNotificationsByType(int type)
	{
		throw null;
	}

	public static void ScheduleNextMatchReminders(string yourClub, string opponentClub)
	{
		throw null;
	}
}
