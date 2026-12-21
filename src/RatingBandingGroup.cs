using System.Collections.Generic;

public class RatingBandingGroup : List<RatingBanding>
{
	public const short NUM_RATING_BANDINGS = 6;

	public RatingBandingGroup()
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public void addPlayer(int playerId)
	{
		throw null;
	}

	public void removePlayer(int playerId)
	{
		throw null;
	}

	public static string RatingBandToString(eRatingBanding ratingBand)
	{
		throw null;
	}

	public static int getPlayerRatingBandingId(int rating)
	{
		throw null;
	}

	public static int MinAverageRating(int playerId)
	{
		throw null;
	}

	public RatingBandingGroup Differences(RatingBandingGroup originalBandingGroup)
	{
		throw null;
	}
}
