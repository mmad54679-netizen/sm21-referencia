using System;
using System.Collections.Generic;

namespace UTNotifications;

public class ScheduledRepeatingNotification : ScheduledNotification
{
	public readonly int intervalSeconds;

	public override bool IsRepeating
	{
		get
		{
			throw null;
		}
	}

	public ScheduledRepeatingNotification(DateTime triggerDateTime, int intervalSeconds, string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons)
	{
		throw null;
	}

	public ScheduledRepeatingNotification(DateTime triggerDateTime, int intervalSeconds, string title, string text, int id)
	{
		throw null;
	}

	public ScheduledRepeatingNotification(JSONNode json)
	{
		throw null;
	}

	public override JSONClass ToJson()
	{
		throw null;
	}

	public new ScheduledRepeatingNotification SetUserData(IDictionary<string, string> userData)
	{
		throw null;
	}

	public new ScheduledRepeatingNotification SetNotificationProfile(string notificationProfile)
	{
		throw null;
	}

	public new ScheduledRepeatingNotification SetBadgeNumber(int badgeNumber)
	{
		throw null;
	}

	public new ScheduledRepeatingNotification SetButtons(ICollection<Button> buttons)
	{
		throw null;
	}
}
