using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace UTNotifications;

public class UTNotificationsSample : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public bool finished;

		public UTNotificationsSample _003C_003E4__this;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CNotifyAll_003Eb__0(string successText)
		{
			throw null;
		}

		internal void _003CNotifyAll_003Eb__1(string errorText, string error)
		{
			throw null;
		}
	}

	private sealed class _003CNotifyAll_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UTNotificationsSample _003C_003E4__this;

		public string title;

		public string text;

		public int id;

		public int badgeNumber;

		public string notificationProfile;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private int _003Cdots_003E5__2;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CNotifyAll_003Ed__10(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public bool finished;

		public UTNotificationsSample _003C_003E4__this;

		public _003C_003Ec__DisplayClass24_0()
		{
			throw null;
		}

		internal void _003CSendRegistrationId_003Eb__0(string successText)
		{
			throw null;
		}

		internal void _003CSendRegistrationId_003Eb__1(string errorText, string error)
		{
			throw null;
		}
	}

	private sealed class _003CSendRegistrationId_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UTNotificationsSample _003C_003E4__this;

		public string userId;

		public string providerName;

		public string registrationId;

		private _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

		private int _003Cdots_003E5__2;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CSendRegistrationId_003Ed__24(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003CHttpRequest_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WWWForm wwwForm;

		public string uri;

		public UnityAction<string, string> onError;

		public UnityAction<string> onSuccess;

		private UnityWebRequest _003CwebRequest_003E5__2;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CHttpRequest_003Ed__25(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			throw null;
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__31_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CStart_003Eb__31_0()
		{
			throw null;
		}
	}

	public ValidatedInputField DemoServerURLInputField;

	public Text NotifyAllText;

	public Text InitializeText;

	public Toggle NotificationsEnabledToggle;

	public CreateNotificationDialog CreateNotificationDialog;

	public NotificationDetailsDialog NotificationDetailsDialog;

	private static UTNotificationsSample instance;

	private static readonly string CleartextHint;

	private string notifyAllTextOriginal;

	private string initializeTextOriginal;

	public static UTNotificationsSample Instance
	{
		get
		{
			throw null;
		}
	}

	public void Initialize()
	{
		throw null;
	}

	public void NotifyAll()
	{
		throw null;
	}

	public IEnumerator NotifyAll(string title, string text, int id, string notificationProfile, int badgeNumber)
	{
		throw null;
	}

	public void CreateLocalNotification()
	{
		throw null;
	}

	public void ScheduleLocalNotification()
	{
		throw null;
	}

	public void ScheduleRepeatingLocalNotification()
	{
		throw null;
	}

	public void Hide(int id)
	{
		throw null;
	}

	public void Cancel(int id)
	{
		throw null;
	}

	public void CancelAll()
	{
		throw null;
	}

	public void IncrementBadge()
	{
		throw null;
	}

	public void OnNotificationsEnabledToggleValueChanged(bool value)
	{
		throw null;
	}

	protected Dictionary<string, string> UserData(bool hasImage)
	{
		throw null;
	}

	protected List<Button> Buttons(bool hasButtons)
	{
		throw null;
	}

	protected void OnInitialized()
	{
		throw null;
	}

	protected void SendRegistrationId(string providerName, string registrationId)
	{
		throw null;
	}

	protected void OnPushRegistrationFailed(string error)
	{
		throw null;
	}

	protected IEnumerator SendRegistrationId(string userId, string providerName, string registrationId)
	{
		throw null;
	}

	private static IEnumerator HttpRequest(string uri, WWWForm wwwForm, UnityAction<string> onSuccess, UnityAction<string, string> onError)
	{
		throw null;
	}

	private string EscapeURL(string stringToUrlEscape)
	{
		throw null;
	}

	private static bool CheckAndroidCleartextAllowed(string hostname)
	{
		throw null;
	}

	protected void OnNotificationClicked(ReceivedNotification notification)
	{
		throw null;
	}

	protected void OnNotificationsReceived(IList<ReceivedNotification> receivedNotifications)
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	public UTNotificationsSample()
	{
		throw null;
	}

	static UTNotificationsSample()
	{
		throw null;
	}

	private void _003CNotifyAll_003Eb__9_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons)
	{
		throw null;
	}

	private void _003CCreateLocalNotification_003Eb__11_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons)
	{
		throw null;
	}

	private void _003CScheduleLocalNotification_003Eb__12_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons)
	{
		throw null;
	}

	private void _003CScheduleRepeatingLocalNotification_003Eb__13_0(string title, string text, int id, string notificationProfile, int badge, bool hasImage, bool hasButtons)
	{
		throw null;
	}
}
