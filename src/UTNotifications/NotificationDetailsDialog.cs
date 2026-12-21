using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UTNotifications;

public class NotificationDetailsDialog : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public int id;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal bool _003CHide_003Eb__0(ReceivedNotification it)
		{
			throw null;
		}
	}

	public Text DialogTitle;

	public Text ID;

	public Text Title;

	public Text Text;

	public Text Profile;

	public Text UserData;

	public Text Badge;

	private readonly List<ReceivedNotification> received;

	private ReceivedNotification clicked;

	public ReceivedNotification Current
	{
		get
		{
			throw null;
		}
	}

	public void OnReceived(ReceivedNotification received)
	{
		throw null;
	}

	public void OnClicked(ReceivedNotification clicked)
	{
		throw null;
	}

	public void Hide()
	{
		throw null;
	}

	public void Hide(int id)
	{
		throw null;
	}

	public void Cancel()
	{
		throw null;
	}

	public void CancelAll()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void UpdateContents()
	{
		throw null;
	}

	private string UserDataString(IDictionary<string, string> userData)
	{
		throw null;
	}

	public NotificationDetailsDialog()
	{
		throw null;
	}
}
