using System.Collections.Generic;

namespace UTNotifications;

public class LocalNotification : Notification
{
	public LocalNotification(string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons)
	{
		throw null;
	}

	public LocalNotification(string title, string text, int id)
	{
		throw null;
	}

	public LocalNotification(JSONNode json)
	{
		throw null;
	}

	public new LocalNotification SetUserData(IDictionary<string, string> userData)
	{
		throw null;
	}

	public new LocalNotification SetNotificationProfile(string notificationProfile)
	{
		throw null;
	}

	public new LocalNotification SetBadgeNumber(int badgeNumber)
	{
		throw null;
	}

	public new LocalNotification SetButtons(ICollection<Button> buttons)
	{
		throw null;
	}
}
