using System;
using System.Collections.Generic;

namespace UTNotifications;

public class ScheduledNotification : LocalNotification
{
	public readonly DateTime triggerDateTime;

	public virtual bool IsRepeating
	{
		get
		{
			throw null;
		}
	}

	public ScheduledNotification(DateTime triggerDateTime, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons)
	{
		throw null;
	}

	public ScheduledNotification(DateTime triggerDateTime, string title, string text, int id)
	{
		throw null;
	}

	public ScheduledNotification(JSONNode json)
	{
		throw null;
	}

	public override JSONClass ToJson()
	{
		throw null;
	}

	public new ScheduledNotification SetUserData(IDictionary<string, string> userData)
	{
		throw null;
	}

	public new ScheduledNotification SetNotificationProfile(string notificationProfile)
	{
		throw null;
	}

	public new ScheduledNotification SetBadgeNumber(int badgeNumber)
	{
		throw null;
	}

	public new ScheduledNotification SetButtons(ICollection<Button> buttons)
	{
		throw null;
	}
}
