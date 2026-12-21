using System;
using System.Collections.Generic;
using UnityEngine;

namespace UTNotifications;

public class Settings : ScriptableObject
{
	[Serializable]
	public struct NotificationProfile
	{
		public string profileName;

		public string iosSound;

		public string androidChannelName;

		public string androidChannelDescription;

		public string androidIcon;

		public string androidLargeIcon;

		public string androidIcon5Plus;

		public bool colorSpecified;

		public Color androidColor;

		public string androidSound;

		public bool androidHighPriority;
	}

	public enum ShowNotifications
	{
		WHEN_CLOSED_OR_IN_BACKGROUND,
		WHEN_CLOSED,
		ALWAYS
	}

	public enum NotificationsGroupingMode
	{
		NONE,
		BY_NOTIFICATION_PROFILES,
		FROM_USER_DATA,
		ALL_IN_A_SINGLE_GROUP
	}

	public enum ScheduleTimerType
	{
		RTC_WAKEUP,
		RTC,
		ELAPSED_REALTIME_WAKEUP,
		ELAPSED_REALTIME
	}

	public enum GooglePlayUpdatingIfRequiredMode
	{
		DISABLED,
		ONCE,
		EVERY_INITIALIZE
	}

	private class UpdateMessage
	{
		public readonly string version;

		public readonly string text;

		public UpdateMessage(string version, string text)
		{
			throw null;
		}
	}

	public const string Version = "1.8.1";

	public const string DEFAULT_PROFILE_NAME = "default";

	public const string DEFAULT_PROFILE_NAME_INTERNAL = "__default_profile";

	private List<NotificationProfile> m_notificationProfiles;

	private string m_pushPayloadTitleFieldName;

	private string m_pushPayloadTextFieldName;

	private string m_pushPayloadIdFieldName;

	private string m_pushPayloadUserDataParentFieldName;

	private string m_pushPayloadNotificationProfileFieldName;

	private string m_pushPayloadBadgeFieldName;

	private string m_pushPayloadButtonsParentName;

	private string m_googlePlayServicesLibVersion;

	private static readonly string m_googlePlayServicesLibVersionMin;

	private string m_androidSupportLibVersion;

	private static readonly string m_androidSupportLibVersionMin;

	private string m_shortcutBadgerVersion;

	private static readonly string m_shortcutBadgerVersionMin;

	private ShowNotifications m_androidShowNotificationsMode;

	private bool m_android4CompatibilityMode;

	private bool m_androidRestoreScheduledNotificationsAfterReboot;

	private NotificationsGroupingMode m_androidNotificationsGrouping;

	private ScheduleTimerType m_androidScheduleTimerType;

	private bool m_androidShowLatestNotificationOnly;

	private bool m_androidScheduleExact;

	private bool m_pushNotificationsEnabledIOS;

	private bool m_pushNotificationsEnabledFirebase;

	private bool m_pushNotificationsEnabledAmazon;

	private bool m_pushNotificationsEnabledWindows;

	private GooglePlayUpdatingIfRequiredMode m_allowUpdatingGooglePlayIfRequired;

	private string m_assetVersionSaved;

	private bool m_windowsDontShowWhenRunning;

	private const string m_assetName = "UTNotificationsSettings";

	private const string m_settingsMenuItem = "Edit/Project Settings... -> UTNotifications";

	private static Settings m_instance;

	public static Settings Instance
	{
		get
		{
			throw null;
		}
	}

	public List<NotificationProfile> NotificationProfiles
	{
		get
		{
			throw null;
		}
	}

	public string PushPayloadTitleFieldName
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string PushPayloadTextFieldName
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string PushPayloadIdFieldName
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string PushPayloadUserDataParentFieldName
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string PushPayloadNotificationProfileFieldName
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string PushPayloadBadgeFieldName
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string PushPayloadButtonsParentName
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string GooglePlayServicesLibVersionMin
	{
		get
		{
			throw null;
		}
	}

	public string GooglePlayServicesLibVersion
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string AndroidSupportLibVersionMin
	{
		get
		{
			throw null;
		}
	}

	public string AndroidSupportLibVersion
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string ShortcutBadgerVersionMin
	{
		get
		{
			throw null;
		}
	}

	public string ShortcutBadgerVersion
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool PushNotificationsEnabledIOS
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool PushNotificationsEnabledFirebase
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool PushNotificationsEnabledAmazon
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool PushNotificationsEnabledWindows
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public ShowNotifications AndroidShowNotificationsMode
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool AndroidRestoreScheduledNotificationsAfterReboot
	{
		get
		{
			throw null;
		}
	}

	public NotificationsGroupingMode AndroidNotificationsGrouping
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public ScheduleTimerType AndroidScheduleTimerType
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public GooglePlayUpdatingIfRequiredMode AllowUpdatingGooglePlayIfRequired
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool AndroidShowLatestNotificationOnly
	{
		get
		{
			throw null;
		}
	}

	public bool AndroidScheduleExact
	{
		get
		{
			throw null;
		}
	}

	public bool WindowsDontShowWhenRunning
	{
		get
		{
			throw null;
		}
	}

	public Settings()
	{
		throw null;
	}

	static Settings()
	{
		throw null;
	}
}
