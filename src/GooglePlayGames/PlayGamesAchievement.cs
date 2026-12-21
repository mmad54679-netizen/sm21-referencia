using System;
using GooglePlayGames.BasicApi;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames;

internal class PlayGamesAchievement : IAchievement, IAchievementDescription
{
	private readonly ReportProgress mProgressCallback;

	private string mId;

	private bool mIsIncremental;

	private int mCurrentSteps;

	private int mTotalSteps;

	private double mPercentComplete;

	private bool mCompleted;

	private bool mHidden;

	private DateTime mLastModifiedTime;

	private string mTitle;

	private string mRevealedImageUrl;

	private string mUnlockedImageUrl;

	private UnityWebRequest mImageFetcher;

	private Texture2D mImage;

	private string mDescription;

	private ulong mPoints;

	public string id
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool isIncremental
	{
		get
		{
			throw null;
		}
	}

	public int currentSteps
	{
		get
		{
			throw null;
		}
	}

	public int totalSteps
	{
		get
		{
			throw null;
		}
	}

	public double percentCompleted
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool completed
	{
		get
		{
			throw null;
		}
	}

	public bool hidden
	{
		get
		{
			throw null;
		}
	}

	public DateTime lastReportedDate
	{
		get
		{
			throw null;
		}
	}

	public string title
	{
		get
		{
			throw null;
		}
	}

	public Texture2D image
	{
		get
		{
			throw null;
		}
	}

	public string achievedDescription
	{
		get
		{
			throw null;
		}
	}

	public string unachievedDescription
	{
		get
		{
			throw null;
		}
	}

	public int points
	{
		get
		{
			throw null;
		}
	}

	internal PlayGamesAchievement()
	{
		throw null;
	}

	internal PlayGamesAchievement(ReportProgress progressCallback)
	{
		throw null;
	}

	internal PlayGamesAchievement(Achievement ach)
	{
		throw null;
	}

	public void ReportProgress(Action<bool> callback)
	{
		throw null;
	}

	private Texture2D LoadImage()
	{
		throw null;
	}
}
