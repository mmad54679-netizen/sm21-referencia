using System.Collections.Generic;

namespace UTNotifications;

public abstract class Notification
{
	public const int BADGE_NOT_SPECIFIED = -1;

	public readonly string title;

	public readonly string text;

	public readonly int id;

	private IDictionary<string, string> _003CuserData_003Ek__BackingField;

	private string _003CnotificationProfile_003Ek__BackingField;

	private int _003CbadgeNumber_003Ek__BackingField;

	private ICollection<Button> _003Cbuttons_003Ek__BackingField;

	public IDictionary<string, string> userData
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public string notificationProfile
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public int badgeNumber
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public ICollection<Button> buttons
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public Notification(string title, string text, int id)
	{
		throw null;
	}

	public Notification(string title, string text, int id, IDictionary<string, string> userData, string notificationProfile, int badgeNumber, ICollection<Button> buttons)
	{
		throw null;
	}

	public Notification(JSONNode json)
	{
		throw null;
	}

	public virtual JSONClass ToJson()
	{
		throw null;
	}

	public static Notification FromJson(JSONNode json)
	{
		throw null;
	}

	public Notification SetUserData(IDictionary<string, string> userData)
	{
		throw null;
	}

	public Notification SetNotificationProfile(string notificationProfile)
	{
		throw null;
	}

	public Notification SetBadgeNumber(int badgeNumber)
	{
		throw null;
	}

	public Notification SetButtons(ICollection<Button> buttons)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}
}
