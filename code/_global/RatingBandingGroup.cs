// namespace: (global)
// kind: class
// source: dump.cs lines 504064-504096

public class RatingBandingGroup : List<RatingBanding> // TypeDefIndex: 9779
{
	// Fields
	public const short NUM_RATING_BANDINGS = 6;

	// Methods

	// RVA: 0x2BD49E0 Offset: 0x2BD49E0 VA: 0x2BD49E0
	public void .ctor() { }

	// RVA: 0x2BD4B58 Offset: 0x2BD4B58 VA: 0x2BD4B58
	public void Reset() { }

	// RVA: 0x2BD4C40 Offset: 0x2BD4C40 VA: 0x2BD4C40
	public void addPlayer(int playerId) { }

	// RVA: 0x2BD4D84 Offset: 0x2BD4D84 VA: 0x2BD4D84
	public void removePlayer(int playerId) { }

	// RVA: 0x2BD4E7C Offset: 0x2BD4E7C VA: 0x2BD4E7C
	public static string RatingBandToString(eRatingBanding ratingBand) { }

	// RVA: 0x2BD4D38 Offset: 0x2BD4D38 VA: 0x2BD4D38
	public static int getPlayerRatingBandingId(int rating) { }

	// RVA: 0x2BD4EE0 Offset: 0x2BD4EE0 VA: 0x2BD4EE0
	public static int MinAverageRating(int playerId) { }

	// RVA: 0x2BD4F80 Offset: 0x2BD4F80 VA: 0x2BD4F80
	public RatingBandingGroup Differences(RatingBandingGroup originalBandingGroup) { }
}

// Namespace: 
