using System;
using System.Collections.Generic;

[Serializable]
public class FacebookAcceptedInvites
{
	public int acceptedInvite;

	public int userID;

	public string requestID;

	public List<string> facebookID;

	public int numOfAcceptedInvites;

	public FacebookAcceptedInvites()
	{
		throw null;
	}
}
