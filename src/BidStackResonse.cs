using System;
using System.Collections.Generic;

[Serializable]
public class BidStackResonse
{
	public int status;

	public string message;

	public string session_id;

	public List<BidStackData> data;

	public BidStackResonse()
	{
		throw null;
	}
}
