public class Sponsor
{
	public enum PaymentType
	{
		WEEKLY,
		MONTHLY,
		ANNUAL
	}

	public int ID;

	public int PerSeasonAmount;

	public int Seasons;

	public PaymentType PaymentMethod;

	public Sponsor()
	{
		throw null;
	}

	public void GenerateSponsor(int id)
	{
		throw null;
	}

	public int GetPerSeasonAmount()
	{
		throw null;
	}

	private int GenerateSeasonAmount(int Seasons)
	{
		throw null;
	}
}
