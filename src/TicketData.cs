using System;
using System.Collections.Generic;

[Serializable]
public class TicketData
{
	public List<SupportMessage> Comments;

	public CustomerDeviceData CustomerDeviceData;

	public long Date;

	public string TicketID;

	public string CustomerUid;

	public double PurchaseTotal;

	public string SaveFile;

	public int Status;

	public TicketData()
	{
		throw null;
	}
}
