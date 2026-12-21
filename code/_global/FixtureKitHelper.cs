// namespace: (global)
// kind: class
// source: dump.cs lines 477947-478029

public class FixtureKitHelper // TypeDefIndex: 9335
{
	// Fields
	public Color homeColour1; // 0x10
	public Color homeColour2; // 0x20
	public Color homeKeeper; // 0x30
	public Color awayColour1; // 0x40
	public Color awayColour2; // 0x50
	public Color awayKeeper; // 0x60
	public ClubKitStyle homeKitStyle; // 0x70
	public ClubKitStyle awayKitStyle; // 0x74
	public bool isAwayUsingHomeKit; // 0x78
	private Color refShirtColour; // 0x7C
	private Color refTrim; // 0x8C
	private static readonly Color homeKeeperShirtYellow; // 0x0
	private static readonly Color homeKeeperShirtBlue; // 0x10
	private static readonly Color homeKeeperShirtPink; // 0x20
	private static readonly Color awayKeeperShirtGreen; // 0x30
	private static readonly Color awayKeeperShirtOrange; // 0x40
	private static readonly Color awayKeeperShirtPurple; // 0x50

	// Methods

	// RVA: 0x17EE348 Offset: 0x17EE348 VA: 0x17EE348
	public void SetFixtureKits(string homefirstKitColour1, string homefirstKitColour2, string awayFirstKitColour1, string awayFirstKitColour2, string awaySecondKitColour1, string awaySecondKitColour2, bool skipComparison = False) { }

	// RVA: 0x17EEA4C Offset: 0x17EEA4C VA: 0x17EEA4C
	public void SetKitStyle(ClubKitStyle homeStyle, ClubKitStyle awayHomeStyle, ClubKitStyle awayStyle) { }

	// RVA: 0x17EE5D8 Offset: 0x17EE5D8 VA: 0x17EE5D8
	public static float HexColorDelta(string hex1, string hex2) { }

	// RVA: 0x17EEA60 Offset: 0x17EEA60 VA: 0x17EEA60
	public static float ColorDelta(Color c0, Color c1) { }

	// RVA: 0x17EEB30 Offset: 0x17EEB30 VA: 0x17EEB30
	public static string ColorToHex(Color color) { }

	// RVA: 0x17EEC40 Offset: 0x17EEC40 VA: 0x17EEC40
	public static Color FindHighestContrastColor(Color homeColor, Color awayColor, Color[] colors) { }

	// RVA: 0x17EE7DC Offset: 0x17EE7DC VA: 0x17EE7DC
	public static Color GetHomeKeeperColor(Color homeColor1, Color awayColor1) { }

	// RVA: 0x17EE914 Offset: 0x17EE914 VA: 0x17EE914
	public static Color GetAwayKeeperColor(Color homeColor1, Color awayColor1) { }

	// RVA: 0x17EEE58 Offset: 0x17EEE58 VA: 0x17EEE58
	public static Color GetBlackOrWhite(Color kitColor1) { }

	// RVA: 0x17EEEA4 Offset: 0x17EEEA4 VA: 0x17EEEA4
	public Color[] GetColourUsingPlayerType(SeController.PitchPlayerType type, short clubID = 0) { }

	// RVA: 0x17EFD88 Offset: 0x17EFD88 VA: 0x17EFD88
	public Texture2D GetKitPatternTexture(SeController.PitchPlayerType type, short clubID) { }

	// RVA: 0x17EFF44 Offset: 0x17EFF44 VA: 0x17EFF44
	public static ClubKitStyle GetHomeKitPattern(ClubKitStyle originalStyle, short clubID) { }

	// RVA: 0x17EFE90 Offset: 0x17EFE90 VA: 0x17EFE90
	public static ClubKitStyle GetAwayKitPattern(short clubID) { }

	// RVA: 0x17EF9C0 Offset: 0x17EF9C0 VA: 0x17EF9C0
	public static Color GetHomePatternColour(Color originalColour, short clubID) { }

	// RVA: 0x17EFBB8 Offset: 0x17EFBB8 VA: 0x17EFBB8
	public static Color GetAwayPatternColour(Color originalColour, short clubID) { }

	// RVA: 0x17EFA84 Offset: 0x17EFA84 VA: 0x17EFA84
	public static Color GetHomeSockColour(Color originalColour, short clubID) { }

	// RVA: 0x17EFC90 Offset: 0x17EFC90 VA: 0x17EFC90
	public static Color GetAwaySockColour(Color originalColour, short clubID) { }

	// RVA: 0x17F001C Offset: 0x17F001C VA: 0x17F001C
	public void .ctor() { }

	// RVA: 0x17F0024 Offset: 0x17F0024 VA: 0x17F0024
	private static void .cctor() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xE37EAC Offset: 0xE37EAC VA: 0xE37EAC
