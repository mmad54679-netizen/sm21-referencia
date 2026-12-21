using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class HelpSupportTicketView : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__9_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CDrawTicket_003Eb__9_0()
		{
			throw null;
		}
	}

	private GameObject supportTicketConversation;

	private GameObject supportTicketCustomerMsg;

	private GameObject supportTicketStaffMsg;

	private GameObject supportTicketMessageBox;

	private Button supportTicketMessageBtn;

	private long cacheSupportTicketDate;

	private const int SUPPORT_TICKET_REPLY_MIN_CHARS = 4;

	private const int SUPPORT_TICKET_STATUS_CLOSED = 3;

	public void init()
	{
		throw null;
	}

	public void DrawTicket(TicketData ticketData)
	{
		throw null;
	}

	public void AddSupportTicketMessage(string msgId, SupportMessage supportMessage)
	{
		throw null;
	}

	public void SendReply()
	{
		throw null;
	}

	public void SendMessageCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void ClearScreen()
	{
		throw null;
	}

	public HelpSupportTicketView()
	{
		throw null;
	}

	private void _003Cinit_003Eb__8_0()
	{
		throw null;
	}
}
