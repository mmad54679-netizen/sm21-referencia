using System;
using System.Collections.Generic;

[Serializable]
public class Turn
{
	public DateTime Date;

	public List<Fixture> Fixture;

	public int NumFixtures
	{
		get
		{
			throw null;
		}
	}

	public Turn()
	{
		throw null;
	}
}
