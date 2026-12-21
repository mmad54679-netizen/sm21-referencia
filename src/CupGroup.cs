using System;
using System.Collections.Generic;

public class CupGroup
{
	public int round;

	public int numclubs;

	public List<short> clubid;

	public List<byte> clubix;

	public List<byte> gamespld;

	public List<byte> gameswon;

	public List<byte> gamesdrawn;

	public List<short> goalsfor;

	public List<short> goalsagainst;

	public List<string> form;

	public int numturns;

	public List<Turn> turn;

	public int leaguedataid;

	public int division;

	public CupGroup()
	{
		throw null;
	}

	public static void Init(CupGroup group, int compID, int groupNum, int numrounds, byte numteams, DateTime startdate)
	{
		throw null;
	}
}
