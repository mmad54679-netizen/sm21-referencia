using System;
using System.Collections.Generic;

[Serializable]
public class FacebookInviteData
{
	public Dictionary<string, object> fromString;

	public Dictionary<string, object> toString;

	public string fromFacebookID;

	public string toFacebookID;

	public string fromFacebookName;

	public string objectID;

	public int numOfFacebookInvites;

	public int acceptedInvite;

	public FacebookInviteData()
	{
		throw null;
	}
}
