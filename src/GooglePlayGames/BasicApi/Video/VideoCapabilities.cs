using System;

namespace GooglePlayGames.BasicApi.Video;

public class VideoCapabilities
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<bool, string> _003C_003E9__14_0;

		public static Func<bool, string> _003C_003E9__14_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CToString_003Eb__14_0(bool p)
		{
			throw null;
		}

		internal string _003CToString_003Eb__14_1(bool p)
		{
			throw null;
		}
	}

	private bool mIsCameraSupported;

	private bool mIsMicSupported;

	private bool mIsWriteStorageSupported;

	private bool[] mCaptureModesSupported;

	private bool[] mQualityLevelsSupported;

	public bool IsCameraSupported
	{
		get
		{
			throw null;
		}
	}

	public bool IsMicSupported
	{
		get
		{
			throw null;
		}
	}

	public bool IsWriteStorageSupported
	{
		get
		{
			throw null;
		}
	}

	internal VideoCapabilities(bool isCameraSupported, bool isMicSupported, bool isWriteStorageSupported, bool[] captureModesSupported, bool[] qualityLevelsSupported)
	{
		throw null;
	}

	public bool SupportsCaptureMode(VideoCaptureMode captureMode)
	{
		throw null;
	}

	public bool SupportsQualityLevel(VideoQualityLevel qualityLevel)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}
}
