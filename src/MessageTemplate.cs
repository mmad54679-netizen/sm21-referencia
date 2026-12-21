using System;
using System.Collections.Generic;

[Serializable]
public class MessageTemplate
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<TextStringDictionary, TextStringDictionary> _003C_003E9__11_0;

		public static Func<TextStringDictionary, TextStringDictionary> _003C_003E9__11_1;

		public static Func<ButtonInfo, ButtonInfo> _003C_003E9__11_2;

		public static Func<MessageResponse, MessageResponse> _003C_003E9__11_3;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal TextStringDictionary _003CDeepCopy_003Eb__11_0(TextStringDictionary m)
		{
			throw null;
		}

		internal TextStringDictionary _003CDeepCopy_003Eb__11_1(TextStringDictionary m)
		{
			throw null;
		}

		internal ButtonInfo _003CDeepCopy_003Eb__11_2(ButtonInfo m)
		{
			throw null;
		}

		internal MessageResponse _003CDeepCopy_003Eb__11_3(MessageResponse m)
		{
			throw null;
		}
	}

	public string TemplateID;

	public int Type;

	public MessageSubType SubType;

	public List<TextStringDictionary> TitleStrings;

	public List<TextStringDictionary> TextStrings;

	public bool HasResponses;

	public List<MessageResponse> Responses;

	public bool HasSponsor;

	public int SponsorID;

	public List<ButtonInfo> ButtonTypes;

	public int StringToUse;

	public MessageTemplate DeepCopy()
	{
		throw null;
	}

	public MessageTemplate()
	{
		throw null;
	}
}
