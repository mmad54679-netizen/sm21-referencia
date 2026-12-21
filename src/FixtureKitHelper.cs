using UnityEngine;

public class FixtureKitHelper
{
	public Color homeColour1;

	public Color homeColour2;

	public Color homeKeeper;

	public Color awayColour1;

	public Color awayColour2;

	public Color awayKeeper;

	public ClubKitStyle homeKitStyle;

	public ClubKitStyle awayKitStyle;

	public bool isAwayUsingHomeKit;

	private Color refShirtColour;

	private Color refTrim;

	private static readonly Color homeKeeperShirtYellow;

	private static readonly Color homeKeeperShirtBlue;

	private static readonly Color homeKeeperShirtPink;

	private static readonly Color awayKeeperShirtGreen;

	private static readonly Color awayKeeperShirtOrange;

	private static readonly Color awayKeeperShirtPurple;

	public void SetFixtureKits(string homefirstKitColour1, string homefirstKitColour2, string awayFirstKitColour1, string awayFirstKitColour2, string awaySecondKitColour1, string awaySecondKitColour2, bool skipComparison = false)
	{
		throw null;
	}

	public void SetKitStyle(ClubKitStyle homeStyle, ClubKitStyle awayHomeStyle, ClubKitStyle awayStyle)
	{
		throw null;
	}

	public static float HexColorDelta(string hex1, string hex2)
	{
		throw null;
	}

	public static float ColorDelta(Color c0, Color c1)
	{
		throw null;
	}

	public static string ColorToHex(Color color)
	{
		throw null;
	}

	public static Color FindHighestContrastColor(Color homeColor, Color awayColor, Color[] colors)
	{
		throw null;
	}

	public static Color GetHomeKeeperColor(Color homeColor1, Color awayColor1)
	{
		throw null;
	}

	public static Color GetAwayKeeperColor(Color homeColor1, Color awayColor1)
	{
		throw null;
	}

	public static Color GetBlackOrWhite(Color kitColor1)
	{
		throw null;
	}

	public Color[] GetColourUsingPlayerType(SeController.PitchPlayerType type, short clubID = 0)
	{
		throw null;
	}

	public Texture2D GetKitPatternTexture(SeController.PitchPlayerType type, short clubID)
	{
		throw null;
	}

	public static ClubKitStyle GetHomeKitPattern(ClubKitStyle originalStyle, short clubID)
	{
		throw null;
	}

	public static ClubKitStyle GetAwayKitPattern(short clubID)
	{
		throw null;
	}

	public static Color GetHomePatternColour(Color originalColour, short clubID)
	{
		throw null;
	}

	public static Color GetAwayPatternColour(Color originalColour, short clubID)
	{
		throw null;
	}

	public static Color GetHomeSockColour(Color originalColour, short clubID)
	{
		throw null;
	}

	public static Color GetAwaySockColour(Color originalColour, short clubID)
	{
		throw null;
	}

	public FixtureKitHelper()
	{
		throw null;
	}

	static FixtureKitHelper()
	{
		throw null;
	}
}
