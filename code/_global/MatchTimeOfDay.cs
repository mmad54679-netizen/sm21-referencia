// namespace: (global)
// kind: class
// source: dump.cs lines 447394-447448

public class MatchTimeOfDay : MonoBehaviour // TypeDefIndex: 8554
{
	// Fields
	private const float MAX_X = 30;
	private const float MAX_Y = 30;
	private Random rng; // 0x18
	private float sunIntensity; // 0x20
	private bool shadowsOn; // 0x24
	private ParticleSystem weatherParticles; // 0x28
	private SeController controller; // 0x30
	private float chanceOfRain; // 0x38
	private float chanceOfSnow; // 0x3C
	private float chanceOfClouds; // 0x40
	private const int JAN = 1;
	private const int FEB = 2;
	private const int MAR = 3;
	private const int APR = 4;
	private const int MAY = 5;
	private const int JUN = 6;
	private const int JUL = 7;
	private const int AUG = 8;
	private const int SEP = 9;
	private const int OCT = 10;
	private const int NOV = 11;
	private const int DEC = 12;
	private float chanceOfHeavyRain; // 0x44
	private float chanceOfHeavySnow; // 0x48
	private const bool ALLOW_NIGHT_MATCHES = True;
	public bool weatherEnabled; // 0x4C
	private const bool ALWAYS_NIGHT_MATCHES = False;
	private float[] snowChances; // 0x50
	private float[] rainChances; // 0x58
	private float[] overcastChances; // 0x60
	private float[] heavySnowChances; // 0x68
	private float[] heavyRainChances; // 0x70

	// Methods

	// RVA: 0x135B78C Offset: 0x135B78C VA: 0x135B78C
	public void RandomiseTimeOfDay(short homeID) { }

	// RVA: 0x135BF5C Offset: 0x135BF5C VA: 0x135BF5C
	public void SetWeatherEffectSpeed(float speed) { }

	// RVA: 0x135BC8C Offset: 0x135BC8C VA: 0x135BC8C
	private int[] GetCountrySeasonalTimes(short homeClubID) { }

	// RVA: 0x135BECC Offset: 0x135BECC VA: 0x135BECC
	public static bool IsNightMatch() { }

	// RVA: 0x135C040 Offset: 0x135C040 VA: 0x135C040
	public void .ctor() { }
}

// Namespace: 
