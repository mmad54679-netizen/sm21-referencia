using UnityEngine;
using UnityEngine.Events;

namespace UTNotifications;

public class MoreButton : MonoBehaviour
{
	public struct PopupMenuItem
	{
		public readonly string label;

		public readonly UnityAction action;

		public PopupMenuItem(string label, UnityAction action)
		{
			throw null;
		}
	}

	public GameObject PopupPrefab;

	public PopupMenuItem[] MenuItems;

	private GameObject popup;

	public static MoreButton FindInstance()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void OnClick()
	{
		throw null;
	}

	public MoreButton()
	{
		throw null;
	}
}
