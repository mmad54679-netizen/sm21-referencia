using System.Collections.Generic;

namespace UTNotifications;

public class PushNotification : Notification
{
	public readonly PushNotificationsProvider provider;

	public PushNotification(PushNotificationsProvider provider, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons)
	{
		throw null;
	}

	public PushNotification(PushNotificationsProvider provider, string title, string text, int id)
	{
		throw null;
	}

	public PushNotification(JSONNode json)
	{
		throw null;
	}

	public override JSONClass ToJson()
	{
		throw null;
	}

	public new PushNotification SetUserData(IDictionary<string, string> userData)
	{
		throw null;
	}

	public new PushNotification SetNotificationProfile(string notificationProfile)
	{
		throw null;
	}

	public new PushNotification SetBadgeNumber(int badgeNumber)
	{
		throw null;
	}

	public new PushNotification SetButtons(ICollection<Button> buttons)
	{
		throw null;
	}
}
