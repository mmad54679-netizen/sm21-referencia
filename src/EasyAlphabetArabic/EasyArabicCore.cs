using System.Collections.Generic;
using UnityEngine.UI;

namespace EasyAlphabetArabic;

public static class EasyArabicCore
{
	private enum numCase
	{
		LATIN,
		ARABIC,
		PERSIAN
	}

	private static numCase NumCase;

	private static Dictionary<string, string> startEndTags;

	public static string CorrectString(string text, int numsFormat = 0)
	{
		throw null;
	}

	public static string CorrectWithLineWrapping(string text, Text textComponent, int numsFormat = 0)
	{
		throw null;
	}

	public static string CorrectTextMeshPro(string text, int numsFormat = 0)
	{
		throw null;
	}

	public static bool IsRTL(string txt)
	{
		throw null;
	}

	private static List<string> ExtractStrings(string inputStr)
	{
		throw null;
	}

	private static string CorrectText(List<string> inputStrings, bool TMPro = false)
	{
		throw null;
	}

	private static string CorrectBetweenTags(string text, bool TMPro = false)
	{
		throw null;
	}

	private static bool StartsWithTag(string s)
	{
		throw null;
	}

	private static bool EndsWithTag(string s)
	{
		throw null;
	}

	private static string ReverseArabic(string str)
	{
		throw null;
	}

	static EasyArabicCore()
	{
		throw null;
	}
}
