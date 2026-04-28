using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002C3 RID: 707
public class QuitConfirmationUI : MonoBehaviour
{
	// Token: 0x0600149E RID: 5278 RVA: 0x00086874 File Offset: 0x00084A74
	private void Start()
	{
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x00086878 File Offset: 0x00084A78
	private void OnYes()
	{
		if (!this._closing)
		{
			this._closing = true;
			this.StopDirectorCamera();
			DebugSettings.DemoRaceType = DebugSettings.DEBUG_SETTING_NONE;
			global::UnityEngine.Time.timeScale = 1f;
			Profile.Instance.AddRaceLost(Profile.Instance.CurrentRaceId);
			Profile.Instance.JustFinishedRaceId = Profile.Instance.CurrentRaceId;
			ScreenManager.Instance.ClosePopup();
			Setup.Instance.LoadMainScene();
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
			{
				RaceWarsManager.Instance.ReportResult(false);
			}
			else
			{
				RaceReportingManager.Instance.ReportRaceComplete(Profile.Instance.CurrentRaceId, false, true, SafeAction.Wrap<string, Hashtable>(this, delegate(string error, Hashtable data)
				{
				}));
			}
		}
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x0008694C File Offset: 0x00084B4C
	private void OnCancel()
	{
		if (!this._closing)
		{
			this._closing = true;
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x0008696C File Offset: 0x00084B6C
	private void StopDirectorCamera()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null)
		{
			Camera camera = gameObject.camera;
			if (camera != null)
			{
				camera.enabled = false;
			}
		}
	}

	// Token: 0x04001471 RID: 5233
	private bool _closing;
}
