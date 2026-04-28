using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000284 RID: 644
public class IntroVideoUI : MonoBehaviour
{
	// Token: 0x060011CE RID: 4558 RVA: 0x0006D3B8 File Offset: 0x0006B5B8
	public void PlayVideo()
	{
		if (Hub.Instance.State == HubState.Connected && Setup.Instance.IntroVideoStatus == IntroVideoUI.INTRO_VIDEO_STATUS.NOT_PLAYED && (ScreenManager.Instance.GetActiveScreen() == null || !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("LoadingUI")))
		{
			Setup.Instance.IntroVideoStatus = IntroVideoUI.INTRO_VIDEO_STATUS.PLAYING;
			MoviePlayer.Instance.Play("FTE_video", SafeAction.Wrap(this, delegate
			{
				Setup.Instance.IntroVideoStatus = IntroVideoUI.INTRO_VIDEO_STATUS.PLAYED;
				global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
				AudioControl.EnableJukebox(true);
			}));
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x02000285 RID: 645
	public enum INTRO_VIDEO_STATUS
	{
		// Token: 0x040011C2 RID: 4546
		NOT_PLAYED,
		// Token: 0x040011C3 RID: 4547
		PLAYING,
		// Token: 0x040011C4 RID: 4548
		PLAYED
	}
}
