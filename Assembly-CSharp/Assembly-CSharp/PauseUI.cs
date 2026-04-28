using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002BA RID: 698
public class PauseUI : MonoBehaviour
{
	// Token: 0x0600140E RID: 5134 RVA: 0x00081154 File Offset: 0x0007F354
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonControls");
		NGUITools.SetActive(objectExactMatch, EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE);
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x00081188 File Offset: 0x0007F388
	private void Start()
	{
		GameHud gameHud = Util.FindComponent<GameHud>(Util.GetObjectExactMatch(base.transform.parent.gameObject, "HudUI"));
		if (!gameHud._hasCompletedIntroAnim)
		{
			Util.GetObjectExactMatch(base.gameObject, "fader").transform.localPosition = new Vector3(0f, 0f, 0f);
		}
		this.musicSlider = Util.GetObjectExactMatch(base.gameObject, "MusicSlider");
		this.ms = Util.FindComponent<UISlider>(this.musicSlider);
		this.SFXSlider = Util.GetObjectExactMatch(base.gameObject, "SFXSlider");
		this.ss = Util.FindComponent<UISlider>(this.SFXSlider);
		this.ms.sliderValue = AudioControl.MusicLevel;
		this.ss.sliderValue = AudioControl.SFXLevel;
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPauseMenuOpened", typeof(SequenceEvent_GameEvent));
		AudioControl.Mute(true);
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId);
		this.ToggleRestartButton(raceMode != RaceDB.RACE_MODE.RACE_WARS && raceMode != RaceDB.RACE_MODE.DAILY && raceMode != RaceDB.RACE_MODE.ONLINE && Profile.Instance.LastCompletedTutorialId >= 17);
		if (Profile.Instance.LastCompletedTutorialId < 17)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DisableForTutorials");
			objectExactMatch.GetComponent<UIPanel>().alpha = Tuning.Instance.ButtonDisableAlpha;
			BoxCollider[] componentsInChildren = objectExactMatch.GetComponentsInChildren<BoxCollider>();
			foreach (BoxCollider boxCollider in componentsInChildren)
			{
				boxCollider.enabled = false;
			}
		}
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x00081324 File Offset: 0x0007F524
	private void OnResume()
	{
		if (this.button == null)
		{
			GameObject[] objects = Util.GetObjects(base.transform.parent.gameObject, "PauseButton");
			foreach (GameObject gameObject in objects)
			{
				this.button = gameObject;
				PauseButton pauseButton = Util.FindComponent<PauseButton>(this.button);
				if (pauseButton.isPaused)
				{
					pauseButton.ButtonHit();
					return;
				}
			}
		}
		else
		{
			global::EB.Debug.LogWarning("button is not null! not doing anything here!!!", new object[0]);
		}
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x000813B4 File Offset: 0x0007F5B4
	private void OnPicture()
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x000813C4 File Offset: 0x0007F5C4
	private void ToggleRestartButton(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "RestartButton");
		if (enable)
		{
			objectExactMatch.GetComponent<UIPanel>().alpha = 1f;
		}
		else
		{
			objectExactMatch.GetComponent<UIPanel>().alpha = Tuning.Instance.ButtonDisableAlpha;
		}
		BoxCollider[] componentsInChildren = objectExactMatch.GetComponentsInChildren<BoxCollider>();
		foreach (BoxCollider boxCollider in componentsInChildren)
		{
			boxCollider.enabled = enable;
		}
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x00081440 File Offset: 0x0007F640
	private void OnBackClicked()
	{
		this.OnResume();
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x00081448 File Offset: 0x0007F648
	private void OnQuit()
	{
		DirectorInformation.Paused = false;
		ScreenManager.Instance.OpenPopup("QuitConfirmationUI", false);
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x00081464 File Offset: 0x0007F664
	private void OnRestart()
	{
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			this.DoRestart();
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_PAUSE_CONFIRM_RESTART_TITLE", "ID_UI_PAUSE_CONFIRM_RESTART_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.DoRestart();
				}
			});
		}
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x000814BC File Offset: 0x0007F6BC
	private void DoRestart()
	{
		if (Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId))
		{
			this.StopDirectorCamera();
			DirectorInformation.Paused = false;
			ScreenManager.Instance.CloseScreen("HudUI");
			Setup.Instance.Restart();
		}
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x00081508 File Offset: 0x0007F708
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

	// Token: 0x06001418 RID: 5144 RVA: 0x00081548 File Offset: 0x0007F748
	private void OnMusicSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.musicSlider, "NoSoundIcon");
		if (this.ms.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.MusicLevel = this.ms.sliderValue;
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x000815AC File Offset: 0x0007F7AC
	private void OnSFXSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.SFXSlider, "NoSoundIcon");
		if (this.ss.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.SFXLevel = this.ss.sliderValue;
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x00081610 File Offset: 0x0007F810
	private void OnControlsClicked()
	{
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			ScreenManager.Instance.OpenPopup("KeyboardControlsUI", true);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("ControlsUI", true);
		}
	}

	// Token: 0x040013F8 RID: 5112
	private GameObject musicSlider;

	// Token: 0x040013F9 RID: 5113
	private UISlider ms;

	// Token: 0x040013FA RID: 5114
	private GameObject SFXSlider;

	// Token: 0x040013FB RID: 5115
	private UISlider ss;

	// Token: 0x040013FC RID: 5116
	private GameObject button;
}
