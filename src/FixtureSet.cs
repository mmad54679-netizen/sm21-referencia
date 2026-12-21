using System;
using System.Collections.Generic;

[Serializable]
public class FixtureSet
{
	public DateTime Date;

	public List<Fixture> Fixtures;

	public bool ContainsGameFor(short clubid)
	{
		throw null;
	}

	public FixtureSet()
	{
		throw null;
	}
}
