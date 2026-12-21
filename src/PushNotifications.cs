using System;
using System.Collections;
using System.Collections.Generic;
using UTNotifications;
using UnityEngine.Networking;

public class PushNotifications
{
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public PushNotifications _003C_003E4__this;

		public Dictionary<string, object> postData;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal void _003CSendRegistrationIdToServer_003Eb__0(string advertisingID, bool trackingEnabled, string error)
		{
			throw null;
		}
	}

	private sealed class _003CSendRegistrationIdToServer_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PushNotifications _003C_003E4__this;

		private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

		public string providerName;

		public string registrationId;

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

		public _003CSendRegistrationIdToServer_003Ed__8(int _003C_003E1__state)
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

	private sealed class _003CSendPsuhNotificationToServer_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int type;

		public int customerid;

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

		public _003CSendPsuhNotificationToServer_003Ed__11(int _003C_003E1__state)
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

	private DateTime lastReceived;

	private List<ReceivedNotification> m_receivedNotifications;

	private string AdvertisingID;

	public void Startup()
	{
		throw null;
	}

	protected void HideNotification(int id)
	{
		throw null;
	}

	protected void OnNotificationsReceived(IList<ReceivedNotification> receivedNotifications)
	{
		throw null;
	}

	private void HandleReceivedNotification(ReceivedNotification notification)
	{
		throw null;
	}

	protected void SendRegistrationId(string providerName, string registrationId)
	{
		throw null;
	}

	protected IEnumerator SendRegistrationIdToServer(string providerName, string registrationId)
	{
		throw null;
	}

	public void StartSendRegistrationCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void SendPsuhNotificationToQue(int type, int customerid)
	{
		throw null;
	}

	protected IEnumerator SendPsuhNotificationToServer(int type, int customerid)
	{
		throw null;
	}

	public void StartSendPushCallback(UnityWebRequest response)
	{
		throw null;
	}

	public PushNotifications()
	{
		throw null;
	}
}
