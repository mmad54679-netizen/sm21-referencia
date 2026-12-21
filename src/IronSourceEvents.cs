using System;
using System.Collections.Generic;
using UnityEngine;

public class IronSourceEvents : MonoBehaviour
{
	private const string ERROR_CODE = "error_code";

	private const string ERROR_DESCRIPTION = "error_description";

	private const string INSTANCE_ID_KEY = "instanceId";

	private const string PLACEMENT_KEY = "placement";

	private static event Action<IronSourceError> _onRewardedVideoAdShowFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourceError> onRewardedVideoAdShowFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onRewardedVideoAdOpenedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onRewardedVideoAdOpenedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onRewardedVideoAdClosedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onRewardedVideoAdClosedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onRewardedVideoAdStartedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onRewardedVideoAdStartedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onRewardedVideoAdEndedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onRewardedVideoAdEndedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourcePlacement> _onRewardedVideoAdRewardedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourcePlacement> onRewardedVideoAdRewardedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourcePlacement> _onRewardedVideoAdClickedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourcePlacement> onRewardedVideoAdClickedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<bool> _onRewardedVideoAvailabilityChangedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<bool> onRewardedVideoAvailabilityChangedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onRewardedVideoAdLoadedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onRewardedVideoAdLoadedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string, IronSourceError> _onRewardedVideoAdLoadFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string, IronSourceError> onRewardedVideoAdLoadFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onRewardedVideoAdOpenedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onRewardedVideoAdOpenedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onRewardedVideoAdClosedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onRewardedVideoAdClosedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onRewardedVideoAdRewardedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onRewardedVideoAdRewardedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string, IronSourceError> _onRewardedVideoAdShowFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string, IronSourceError> onRewardedVideoAdShowFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onRewardedVideoAdClickedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onRewardedVideoAdClickedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onInterstitialAdReadyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onInterstitialAdReadyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourceError> _onInterstitialAdLoadFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourceError> onInterstitialAdLoadFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onInterstitialAdOpenedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onInterstitialAdOpenedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onInterstitialAdClosedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onInterstitialAdClosedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onInterstitialAdShowSucceededEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onInterstitialAdShowSucceededEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourceError> _onInterstitialAdShowFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourceError> onInterstitialAdShowFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onInterstitialAdClickedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onInterstitialAdClickedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onInterstitialAdReadyDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onInterstitialAdReadyDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string, IronSourceError> _onInterstitialAdLoadFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string, IronSourceError> onInterstitialAdLoadFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onInterstitialAdOpenedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onInterstitialAdOpenedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onInterstitialAdClosedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onInterstitialAdClosedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string, IronSourceError> _onInterstitialAdShowFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string, IronSourceError> onInterstitialAdShowFailedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onInterstitialAdClickedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onInterstitialAdClickedDemandOnlyEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onOfferwallOpenedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onOfferwallOpenedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourceError> _onOfferwallShowFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourceError> onOfferwallShowFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onOfferwallClosedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onOfferwallClosedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourceError> _onGetOfferwallCreditsFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourceError> onGetOfferwallCreditsFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<Dictionary<string, object>> _onOfferwallAdCreditedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<Dictionary<string, object>> onOfferwallAdCreditedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<bool> _onOfferwallAvailableEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<bool> onOfferwallAvailableEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onBannerAdLoadedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onBannerAdLoadedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourceError> _onBannerAdLoadFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourceError> onBannerAdLoadFailedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onBannerAdClickedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onBannerAdClickedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onBannerAdScreenPresentedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onBannerAdScreenPresentedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onBannerAdScreenDismissedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onBannerAdScreenDismissedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action _onBannerAdLeftApplicationEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action onBannerAdLeftApplicationEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onSegmentReceivedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onSegmentReceivedEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<IronSourceImpressionData> _onImpressionSuccessEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<IronSourceImpressionData> onImpressionSuccessEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string, IronSourceError> _onConsentViewDidFailToLoadWithErrorEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string, IronSourceError> onConsentViewDidFailToLoadWithErrorEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string, IronSourceError> _onConsentViewDidFailToShowWithErrorEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string, IronSourceError> onConsentViewDidFailToShowWithErrorEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onConsentViewDidAcceptEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onConsentViewDidAcceptEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onConsentViewDidDismissEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onConsentViewDidDismissEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onConsentViewDidLoadSuccessEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onConsentViewDidLoadSuccessEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private static event Action<string> _onConsentViewDidShowSuccessEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static event Action<string> onConsentViewDidShowSuccessEvent
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	public void onRewardedVideoAdShowFailed(string description)
	{
		throw null;
	}

	public void onRewardedVideoAdOpened(string empty)
	{
		throw null;
	}

	public void onRewardedVideoAdClosed(string empty)
	{
		throw null;
	}

	public void onRewardedVideoAdStarted(string empty)
	{
		throw null;
	}

	public void onRewardedVideoAdEnded(string empty)
	{
		throw null;
	}

	public void onRewardedVideoAdRewarded(string description)
	{
		throw null;
	}

	public void onRewardedVideoAdClicked(string description)
	{
		throw null;
	}

	public void onRewardedVideoAvailabilityChanged(string stringAvailable)
	{
		throw null;
	}

	public void onRewardedVideoAdLoadedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onRewardedVideoAdLoadFailedDemandOnly(string args)
	{
		throw null;
	}

	public void onRewardedVideoAdOpenedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onRewardedVideoAdClosedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onRewardedVideoAdRewardedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onRewardedVideoAdShowFailedDemandOnly(string args)
	{
		throw null;
	}

	public void onRewardedVideoAdClickedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onInterstitialAdReady()
	{
		throw null;
	}

	public void onInterstitialAdLoadFailed(string description)
	{
		throw null;
	}

	public void onInterstitialAdOpened(string empty)
	{
		throw null;
	}

	public void onInterstitialAdClosed(string empty)
	{
		throw null;
	}

	public void onInterstitialAdShowSucceeded(string empty)
	{
		throw null;
	}

	public void onInterstitialAdShowFailed(string description)
	{
		throw null;
	}

	public void onInterstitialAdClicked(string empty)
	{
		throw null;
	}

	public void onInterstitialAdReadyDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onInterstitialAdLoadFailedDemandOnly(string args)
	{
		throw null;
	}

	public void onInterstitialAdOpenedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onInterstitialAdClosedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onInterstitialAdShowFailedDemandOnly(string args)
	{
		throw null;
	}

	public void onInterstitialAdClickedDemandOnly(string instanceId)
	{
		throw null;
	}

	public void onOfferwallOpened(string empty)
	{
		throw null;
	}

	public void onOfferwallShowFailed(string description)
	{
		throw null;
	}

	public void onOfferwallClosed(string empty)
	{
		throw null;
	}

	public void onGetOfferwallCreditsFailed(string description)
	{
		throw null;
	}

	public void onOfferwallAdCredited(string json)
	{
		throw null;
	}

	public void onOfferwallAvailable(string stringAvailable)
	{
		throw null;
	}

	public void onBannerAdLoaded()
	{
		throw null;
	}

	public void onBannerAdLoadFailed(string description)
	{
		throw null;
	}

	public void onBannerAdClicked()
	{
		throw null;
	}

	public void onBannerAdScreenPresented()
	{
		throw null;
	}

	public void onBannerAdScreenDismissed()
	{
		throw null;
	}

	public void onBannerAdLeftApplication()
	{
		throw null;
	}

	public void onSegmentReceived(string segmentName)
	{
		throw null;
	}

	public void onImpressionSuccess(string args)
	{
		throw null;
	}

	public void onConsentViewDidFailToLoadWithError(string args)
	{
		throw null;
	}

	public void onConsentViewDidFailToShowWithError(string args)
	{
		throw null;
	}

	public void onConsentViewDidAccept(string consentViewType)
	{
		throw null;
	}

	public void onConsentViewDidDismiss(string consentViewType)
	{
		throw null;
	}

	public void onConsentViewDidLoadSuccess(string consentViewType)
	{
		throw null;
	}

	public void onConsentViewDidShowSuccess(string consentViewType)
	{
		throw null;
	}

	private IronSourceError getErrorFromErrorObject(object descriptionObject)
	{
		throw null;
	}

	private IronSourcePlacement getPlacementFromObject(object placementObject)
	{
		throw null;
	}

	public IronSourceEvents()
	{
		throw null;
	}
}
