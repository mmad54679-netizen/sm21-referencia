using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeAchievement : BaseReferenceHolder
{
	private const ulong MinusOne = ulong.MaxValue;

	internal NativeAchievement(IntPtr selfPointer)
	{
		throw null;
	}

	internal uint CurrentSteps()
	{
		throw null;
	}

	internal string Description()
	{
		throw null;
	}

	internal string Id()
	{
		throw null;
	}

	internal string Name()
	{
		throw null;
	}

	internal Types.AchievementState State()
	{
		throw null;
	}

	internal uint TotalSteps()
	{
		throw null;
	}

	internal Types.AchievementType Type()
	{
		throw null;
	}

	internal ulong LastModifiedTime()
	{
		throw null;
	}

	internal ulong getXP()
	{
		throw null;
	}

	internal string getRevealedImageUrl()
	{
		throw null;
	}

	internal string getUnlockedImageUrl()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal GooglePlayGames.BasicApi.Achievement AsAchievement()
	{
		throw null;
	}

	private UIntPtr _003CDescription_003Eb__3_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003CId_003Eb__4_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003CName_003Eb__5_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003CgetRevealedImageUrl_003Eb__11_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003CgetUnlockedImageUrl_003Eb__12_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}
}
