using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002B9 RID: 697
public class PauseButton : MonoBehaviour
{
	// Token: 0x06001409 RID: 5129 RVA: 0x00080EE0 File Offset: 0x0007F0E0
	private void Update()
	{
		if (FastGamepad.Instance.Paused() && base.collider.enabled)
		{
			this.ButtonHit();
		}
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x00080F14 File Offset: 0x0007F114
	public void ButtonHit()
	{
		global::EB.Debug.Log("PAUSED HIT", new object[0]);
		this.isPaused = !this.isPaused;
		if (this.isPaused && RaceManager.Instance.LocalPlayerController.FinishTime == 0f)
		{
			this.DoPause();
		}
		else
		{
			if (RaceManager.Instance.LocalPlayerController.TotalRaceTime == 0f || this._lastTimeScale < 1f)
			{
				global::UnityEngine.Time.timeScale = 1f;
				foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Director"))
				{
					gameObject.GetComponent<Director>().Resume();
				}
				RaceManager.EnablePlayerEngine(true);
				RaceManager.EnableAIEngine(true);
				AudioControl.Mute(false);
				PauseManager.ResumeAll();
				FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
			}
			else
			{
				global::EB.Sequence.Component.Activate(null, "OnGamePlayResume", typeof(SequenceEvent_GameEvent));
			}
			ScreenManager.Instance.CloseAllPopups();
			ScreenManager.Instance.CloseScreen("PauseUI");
		}
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x00081028 File Offset: 0x0007F228
	private void OnApplicationPause(bool paused)
	{
		if (!paused && !this.isPaused && !RaceManager.Instance.RaceEnded && RaceManager.Instance.HUDManager != null)
		{
			if (RaceManager.Instance.HUDManager.CountdownStarted() && global::UnityEngine.Time.timeScale > 0f && RaceManager.Instance.LocalPlayerCarEngine.EngineOn)
			{
				this.DoPause();
			}
			else if (RaceManager.Instance.HUDManager._gameHud.Resuming)
			{
				this.DoPause();
			}
		}
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x000810C8 File Offset: 0x0007F2C8
	private void DoPause()
	{
		this.isPaused = true;
		this._lastTimeScale = global::UnityEngine.Time.timeScale;
		global::UnityEngine.Time.timeScale = 0f;
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Director"))
		{
			gameObject.GetComponent<Director>().Pause();
		}
		RaceManager.EnablePlayerEngine(false);
		RaceManager.EnableAIEngine(false);
		PauseManager.PauseAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
		ScreenManager.Instance.OpenScreen("PauseUI", true);
	}

	// Token: 0x040013F6 RID: 5110
	internal bool isPaused;

	// Token: 0x040013F7 RID: 5111
	private float _lastTimeScale = 1f;
}
