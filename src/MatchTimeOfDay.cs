using System;
using UnityEngine;

public class MatchTimeOfDay : MonoBehaviour
{
	private const float MAX_X = 30f;

	private const float MAX_Y = 30f;

	private System.Random rng;

	private float sunIntensity;

	private bool shadowsOn;

	private ParticleSystem weatherParticles;

	private SeController controller;

	private float chanceOfRain;

	private float chanceOfSnow;

	private float chanceOfClouds;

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

	private float chanceOfHeavyRain;

	private float chanceOfHeavySnow;

	private const bool ALLOW_NIGHT_MATCHES = true;

	public bool weatherEnabled;

	private const bool ALWAYS_NIGHT_MATCHES = false;

	private float[] snowChances;

	private float[] rainChances;

	private float[] overcastChances;

	private float[] heavySnowChances;

	private float[] heavyRainChances;

	public void RandomiseTimeOfDay(short homeID)
	{
		throw null;
	}

	public void SetWeatherEffectSpeed(float speed)
	{
		throw null;
	}

	private int[] GetCountrySeasonalTimes(short homeClubID)
	{
		throw null;
	}

	public static bool IsNightMatch()
	{
		throw null;
	}

	public MatchTimeOfDay()
	{
		throw null;
	}
}
