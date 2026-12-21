using System;
using System.Collections.Generic;
using System.Linq;

public class IronSourceSegment
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<string, string>, string> _003C_003E9__10_0;

		public static Func<IGrouping<string, KeyValuePair<string, string>>, string> _003C_003E9__10_1;

		public static Func<IGrouping<string, KeyValuePair<string, string>>, string> _003C_003E9__10_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CgetSegmentAsDict_003Eb__10_0(KeyValuePair<string, string> d)
		{
			throw null;
		}

		internal string _003CgetSegmentAsDict_003Eb__10_1(IGrouping<string, KeyValuePair<string, string>> d)
		{
			throw null;
		}

		internal string _003CgetSegmentAsDict_003Eb__10_2(IGrouping<string, KeyValuePair<string, string>> d)
		{
			throw null;
		}
	}

	public int age;

	public string gender;

	public int level;

	public int isPaying;

	public long userCreationDate;

	public double iapt;

	public string segmentName;

	public Dictionary<string, string> customs;

	public IronSourceSegment()
	{
		throw null;
	}

	public void setCustom(string key, string value)
	{
		throw null;
	}

	public Dictionary<string, string> getSegmentAsDict()
	{
		throw null;
	}
}
