using System.Collections.Generic;

namespace UTNotifications;

public class ManagerImpl : Manager
{
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public JSONArray scheduledIdsJson;

		public _003C_003Ec__DisplayClass17_0()
		{
			throw null;
		}

		internal bool _003CCleanupObsoleteScheduledNotifications_003Eb__0(ScheduledNotification it)
		{
			throw null;
		}
	}

	private bool m_willHandleReceivedNotifications;

	private const float m_timeBetweenCheckingForIncomingNotifications = 0.5f;

	private float m_timeToCheckForIncomingNotifications;

	protected override bool InitializeImpl(bool willHandleReceivedNotifications, int startId = 0, bool incrementalId = false)
	{
		throw null;
	}

	protected override void PostLocalNotificationImpl(LocalNotification notification)
	{
		throw null;
	}

	protected override void ScheduleNotificationImpl(ScheduledNotification notification)
	{
		throw null;
	}

	protected override void ScheduleNotificationRepeatingImpl(ScheduledRepeatingNotification notification)
	{
		throw null;
	}

	public override bool NotificationsEnabled()
	{
		throw null;
	}

	public override bool NotificationsAllowed()
	{
		throw null;
	}

	public override void SetNotificationsEnabled(bool enabled)
	{
		throw null;
	}

	public override bool PushNotificationsEnabled()
	{
		throw null;
	}

	public override bool SetPushNotificationsEnabled(bool enabled)
	{
		throw null;
	}

	protected override void CancelNotificationImpl(int id)
	{
		throw null;
	}

	public override void HideNotification(int id)
	{
		throw null;
	}

	public override void HideAllNotifications()
	{
		throw null;
	}

	protected override void CancelAllNotificationsImpl()
	{
		throw null;
	}

	public override int GetBadge()
	{
		throw null;
	}

	public override void SetBadge(int bandgeNumber)
	{
		throw null;
	}

	public override void SubscribeToTopic(string topic)
	{
		throw null;
	}

	public override void UnsubscribeFromTopic(string topic)
	{
		throw null;
	}

	protected override bool CleanupObsoleteScheduledNotifications(List<ScheduledNotification> scheduledNotifications)
	{
		throw null;
	}

	public void _OnAndroidIdReceived(string providerAndId)
	{
		throw null;
	}

	public void _OnAndroidPushRegistrationFailed(string error)
	{
		throw null;
	}

	protected void LateUpdate()
	{
		throw null;
	}

	protected void OnApplicationQuit()
	{
		throw null;
	}

	private void HandleClickedNotification(string receivedNotificationPacked)
	{
		throw null;
	}

	private void HandleReceivedNotifications(string receivedNotificationsPacked)
	{
		throw null;
	}

	private static ReceivedNotification ParseReceivedNotification(JSONNode json, bool clicked)
	{
		throw null;
	}

	private static string ProfilesSettingsJson()
	{
		throw null;
	}

	private static string ToString(object o)
	{
		throw null;
	}

	private static string ToBase64(string str)
	{
		throw null;
	}

	public ManagerImpl()
	{
		throw null;
	}
}
