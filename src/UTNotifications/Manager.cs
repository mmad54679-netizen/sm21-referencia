using System;
using System.Collections.Generic;
using UnityEngine;

namespace UTNotifications;

public abstract class Manager : MonoBehaviour
{
	public delegate void OnInitializedHandler();

	public delegate void OnSendRegistrationIdHandler(string providerName, string registrationId);

	public delegate void OnPushRegistrationFailedHandler(string error);

	public delegate void OnNotificationClickedHandler(ReceivedNotification notification);

	public delegate void OnNotificationsReceivedHandler(IList<ReceivedNotification> receivedNotifications);

	private sealed class _003C_003Ec__DisplayClass68_0
	{
		public List<ReceivedNotification> list;

		public _003C_003Ec__DisplayClass68_0()
		{
			throw null;
		}

		internal bool _003CCleanupReceivedScheduledNotification_003Eb__0(ScheduledNotification it)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass68_1
	{
		public ScheduledNotification it;

		public _003C_003Ec__DisplayClass68_1()
		{
			throw null;
		}

		internal bool _003CCleanupReceivedScheduledNotification_003Eb__1(ReceivedNotification received)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass70_0
	{
		public int id;

		public _003C_003Ec__DisplayClass70_0()
		{
			throw null;
		}

		internal bool _003CUnregisterScheduledNotification_003Eb__0(ScheduledNotification it)
		{
			throw null;
		}
	}

	private static readonly string SCHEDULED_NOTIFICATIONS_PREFS_KEY;

	private static Manager m_instance;

	private static bool m_destroyed;

	private bool m_initialized;

	private readonly List<ScheduledNotification> m_scheduledNotifications;

	public static Manager Instance
	{
		get
		{
			throw null;
		}
	}

	public bool Initialized
	{
		get
		{
			throw null;
		}
		protected set
		{
			throw null;
		}
	}

	public ICollection<ScheduledNotification> ScheduledNotifications
	{
		get
		{
			throw null;
		}
	}

	public event OnInitializedHandler OnInitialized
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public event OnSendRegistrationIdHandler OnSendRegistrationId
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public event OnPushRegistrationFailedHandler OnPushRegistrationFailed
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public event OnNotificationClickedHandler OnNotificationClicked
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public event OnNotificationsReceivedHandler OnNotificationsReceived
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public bool Initialize(bool willHandleReceivedNotifications, int startId = 0, bool incrementalId = false)
	{
		throw null;
	}

	public void PostLocalNotification(string title, string text, int id, IDictionary<string, string> userData = null, string notificationProfile = null, int badgeNumber = -1, ICollection<Button> buttons = null)
	{
		throw null;
	}

	public void PostLocalNotification(LocalNotification notification)
	{
		throw null;
	}

	public void ScheduleNotification(int triggerInSeconds, string title, string text, int id, IDictionary<string, string> userData = null, string notificationProfile = null, int badgeNumber = -1, ICollection<Button> buttons = null)
	{
		throw null;
	}

	public void ScheduleNotification(DateTime triggerDateTime, string title, string text, int id, IDictionary<string, string> userData = null, string notificationProfile = null, int badgeNumber = -1, ICollection<Button> buttons = null)
	{
		throw null;
	}

	public void ScheduleNotification(ScheduledNotification notification)
	{
		throw null;
	}

	public void ScheduleNotificationRepeating(int firstTriggerInSeconds, int intervalSeconds, string title, string text, int id, IDictionary<string, string> userData = null, string notificationProfile = null, int badgeNumber = -1, ICollection<Button> buttons = null)
	{
		throw null;
	}

	public void ScheduleNotificationRepeating(DateTime firstTriggerDateTime, int intervalSeconds, string title, string text, int id, IDictionary<string, string> userData = null, string notificationProfile = null, int badgeNumber = -1, ICollection<Button> buttons = null)
	{
		throw null;
	}

	public abstract bool NotificationsEnabled();

	public abstract bool NotificationsAllowed();

	public abstract void SetNotificationsEnabled(bool enabled);

	public abstract bool PushNotificationsEnabled();

	public abstract bool SetPushNotificationsEnabled(bool enable);

	public void CancelNotification(int id)
	{
		throw null;
	}

	public abstract void HideNotification(int id);

	public void CancelAllNotifications()
	{
		throw null;
	}

	public abstract void HideAllNotifications();

	public abstract int GetBadge();

	public abstract void SetBadge(int bandgeNumber);

	public abstract void SubscribeToTopic(string topic);

	public abstract void UnsubscribeFromTopic(string topic);

	protected abstract bool InitializeImpl(bool willHandleReceivedNotifications, int startId, bool incrementalId);

	protected abstract void PostLocalNotificationImpl(LocalNotification notification);

	protected abstract void ScheduleNotificationImpl(ScheduledNotification notification);

	protected abstract void ScheduleNotificationRepeatingImpl(ScheduledRepeatingNotification notification);

	protected abstract void CancelNotificationImpl(int id);

	protected abstract void CancelAllNotificationsImpl();

	protected abstract bool CleanupObsoleteScheduledNotifications(List<ScheduledNotification> scheduledNotifications);

	protected bool OnSendRegistrationIdHasSubscribers()
	{
		throw null;
	}

	protected void _OnSendRegistrationId(string providerName, string registrationId)
	{
		throw null;
	}

	protected bool OnPushRegistrationHasSubscribers()
	{
		throw null;
	}

	protected void _OnPushRegistrationFailed(string error)
	{
		throw null;
	}

	protected bool OnNotificationClickedHasSubscribers()
	{
		throw null;
	}

	protected void _OnNotificationClicked(ReceivedNotification notification)
	{
		throw null;
	}

	protected bool OnNotificationsReceivedHasSubscribers()
	{
		throw null;
	}

	protected void _OnNotificationsReceived(IList<ReceivedNotification> receivedNotifications)
	{
		throw null;
	}

	protected virtual void OnDestroy()
	{
		throw null;
	}

	protected void NotSupported(string feature = null)
	{
		throw null;
	}

	protected bool CheckInitialized()
	{
		throw null;
	}

	private static void InstanceRequired()
	{
		throw null;
	}

	private void CleanupObsoleteScheduledNotifications()
	{
		throw null;
	}

	private void CleanupReceivedScheduledNotification(List<ReceivedNotification> list)
	{
		throw null;
	}

	private void RegisterScheduledNotification(ScheduledNotification notification)
	{
		throw null;
	}

	private void UnregisterScheduledNotification(int id)
	{
		throw null;
	}

	private void UnregisterAllScheduledNotifications()
	{
		throw null;
	}

	private void SaveScheduledNotifications()
	{
		throw null;
	}

	private void LoadScheduledNotifications()
	{
		throw null;
	}

	protected Manager()
	{
		throw null;
	}

	static Manager()
	{
		throw null;
	}
}
