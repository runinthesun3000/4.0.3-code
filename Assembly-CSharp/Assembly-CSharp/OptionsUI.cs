using System;
using System.Collections;
using System.Collections.Specialized;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B6 RID: 694
public class OptionsUI : MonoBehaviour
{
	// Token: 0x060013DA RID: 5082 RVA: 0x0007F6B8 File Offset: 0x0007D8B8
	private void Awake()
	{
		this.cr = Util.FindComponent<CameraRotation>(Camera.mainCamera.gameObject);
		this.cr.DisableInput();
		this._title = Util.GetObjectExactMatch(base.gameObject, "Title");
		this._topBox = Util.GetObjectExactMatch(base.gameObject, "TopBox");
		this._gameBox = Util.GetObjectExactMatch(base.gameObject, "GamesBox");
		this._forumBox = Util.GetObjectExactMatch(base.gameObject, "ForumBox");
		this._supportBox = Util.GetObjectExactMatch(base.gameObject, "SupportBox");
		this._controls = Util.GetObjectExactMatch(base.gameObject, "ButtonControls");
		this._topBarUI = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.NONE)
		{
			NGUITools.SetActive(this._controls, false);
		}
		this._accountButtons = Util.GetObjectExactMatch(base.gameObject, "AccountButtons");
		this._login = Util.GetObjectExactMatch(this._accountButtons, "ButtonLogin");
		this._logout = Util.GetObjectExactMatch(this._accountButtons, "ButtonLogout");
		this._create = Util.GetObjectExactMatch(base.gameObject, "ButtonCreate");
		this._Legal = Util.GetObjectExactMatch(base.gameObject, "ButtonLegal");
		this._Privacy = Util.GetObjectExactMatch(base.gameObject, "ButtonPrivacy");
		this._fbLogin = Util.GetObjectExactMatch(base.gameObject, "ButtonFBLogout");
		this._anchorFbLoginCreate = Util.GetObjectExactMatch(base.gameObject, "Anchor_FbLoginCreate");
		this._anchorLoginOnly = Util.GetObjectExactMatch(base.gameObject, "Anchor_LoginOnly");
		this._anchorLoginCreate = Util.GetObjectExactMatch(base.gameObject, "Anchor_LoginCreate");
		this._anchorFbLogin = Util.GetObjectExactMatch(base.gameObject, "Anchor_FbLogin");
		this._unitToggle = Util.GetObjectExactMatch(base.gameObject, "ToggleIcon");
		this._locatorMetric = Util.GetObjectExactMatch(base.gameObject, "LocatorMetric");
		this._locatorImperial = Util.GetObjectExactMatch(base.gameObject, "LocatorImperial");
		this._unitToggle.transform.localPosition = ((!Options.UseImperial) ? this._locatorMetric.transform.localPosition : this._locatorImperial.transform.localPosition);
		this._animBG = global::UnityEngine.Object.Instantiate(Resources.Load("UI/ClosingBG")) as GameObject;
		this._animBG.transform.parent = base.gameObject.transform;
		this._animBG.transform.localScale = Vector3.one;
		this._animBG.transform.localPosition = Vector3.zero;
		this.Refresh();
		this._originalPositions.Add(this._title, this._title.transform.localPosition);
		this._originalPositions.Add(this._topBox, this._topBox.transform.localPosition);
		this._originalPositions.Add(this._gameBox, this._gameBox.transform.localPosition);
		this._originalPositions.Add(this._forumBox, this._forumBox.transform.localPosition);
		this._originalPositions.Add(this._supportBox, this._supportBox.transform.localPosition);
		this._originalPositions.Add(this._Legal, this._Legal.transform.localPosition);
		this._originalPositions.Add(this._Privacy, this._Privacy.transform.localPosition);
		this._originalPositions.Add(this._fbLogin, this._fbLogin.transform.localPosition);
		this._originalPositions.Add(this._accountButtons, this._accountButtons.transform.localPosition);
		this._originalPositions.Add(this._create, this._create.transform.localPosition);
		if (EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE)
		{
			this._originalPositions.Add(this._controls, this._controls.transform.localPosition);
		}
		foreach (object obj in this._originalPositions.Keys)
		{
			GameObject gameObject = (GameObject)obj;
			gameObject.transform.localPosition = new Vector3(0f, 5000f, 0f);
		}
		this._playerId = Hub.Instance.LoginManager.LocalUserId;
		this._flagDoubleIcon1 = Util.GetObjectExactMatch(base.gameObject, "FlagDoubleIcon1").GetComponent<UITexture>();
		this._flagDoubleIcon2 = Util.GetObjectExactMatch(base.gameObject, "FlagDoubleIcon2").GetComponent<UITexture>();
		this._flagSingleIcon = Util.GetObjectExactMatch(base.gameObject, "FlagSingleIcon").GetComponent<UITexture>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._gameBox, "Collider");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, false);
		}
		NGUITools.SetActive(this._flagSingleIcon.transform.parent.parent.gameObject, false);
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x0007FC4C File Offset: 0x0007DE4C
	private void Start()
	{
		this._musicSlider = Util.FindComponent<UISlider>(Util.GetObjectExactMatch(base.gameObject, "MusicSlider"));
		this._sfxSlider = Util.FindComponent<UISlider>(Util.GetObjectExactMatch(base.gameObject, "SFXSlider"));
		this._musicSlider.sliderValue = AudioControl.MusicLevel;
		this._sfxSlider.sliderValue = AudioControl.SFXLevel;
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x0007FCBC File Offset: 0x0007DEBC
	private IEnumerator AnimateIn()
	{
		ClosingBG closingBG = this._animBG.GetComponent<ClosingBG>();
		while (!closingBG.AnimationFinished)
		{
			yield return new WaitForFixedUpdate();
		}
		float duration = 0.4f;
		float curDelay = 0f;
		float delaySpacer = duration * 0.2f;
		foreach (object obj2 in this._originalPositions.Keys)
		{
			GameObject obj = (GameObject)obj2;
			Vector3 origPos = (Vector3)this._originalPositions[obj];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, origPos + new Vector3(3000f, 0f, 0f), origPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x0007FCD8 File Offset: 0x0007DED8
	private IEnumerator AnimateInButtons()
	{
		float duration = 0.4f;
		float curDelay = 0f;
		float delaySpacer = duration * 0.2f;
		foreach (object obj2 in this._buttonPositions.Keys)
		{
			GameObject obj = (GameObject)obj2;
			Vector3 origPos = (Vector3)this._buttonPositions[obj];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, origPos + new Vector3(3000f, 0f, 0f), origPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, null);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x0007FCF4 File Offset: 0x0007DEF4
	private void OnTextureLoaded(Texture2D texture)
	{
		UITexture uitexture = ((Profile.Instance.Language != Language.English) ? this._flagSingleIcon : this._flagDoubleIcon1);
		if (texture != null)
		{
			uitexture.mainTexture = texture;
			uitexture.MakePixelPerfect();
			uitexture.GetComponent<TextureFade>().SetTexture(uitexture);
		}
	}

	// Token: 0x060013DF RID: 5087 RVA: 0x0007FD48 File Offset: 0x0007DF48
	private void OnSecondaryTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._flagDoubleIcon2.mainTexture = texture;
			this._flagDoubleIcon2.MakePixelPerfect();
			this._flagDoubleIcon2.GetComponent<TextureFade>().SetTexture(this._flagDoubleIcon2);
		}
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x0007FD90 File Offset: 0x0007DF90
	private void OnOpenScreen()
	{
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x0007FD94 File Offset: 0x0007DF94
	private void OnLoggedIn()
	{
		this.Refresh();
		this.AnimateInButtons();
	}

	// Token: 0x060013E2 RID: 5090 RVA: 0x0007FDA4 File Offset: 0x0007DFA4
	private void OnLoggedOut()
	{
		this.Refresh();
		this.AnimateInButtons();
		if (this._topBarUI != null)
		{
			this._topBarUI.DisableBanners();
		}
	}

	// Token: 0x060013E3 RID: 5091 RVA: 0x0007FDD0 File Offset: 0x0007DFD0
	private void Refresh()
	{
		bool flag = Hub.Instance.State == HubState.Connected;
		global::EB.Debug.Log("loggedIn: " + flag, new object[0]);
		bool flag2 = flag;
		User localUser = Hub.Instance.LoginManager.LocalUser;
		if (flag)
		{
			string text = "ID_UI_OPTIONS_GUEST";
			flag2 = localUser.HasEmail;
			if (localUser.HasEmail)
			{
				text = localUser.Email;
				NGUITools.SetActive(this._create, false);
				NGUITools.SetActive(this._login, false);
				NGUITools.SetActive(this._logout, true);
			}
			else
			{
				NGUITools.SetActive(this._create, true);
				NGUITools.SetActive(this._login, true);
				NGUITools.SetActive(this._logout, false);
			}
			UIUtils.SetLabelContents(base.gameObject, "KabamId", text);
		}
		else
		{
			NGUITools.SetActive(this._create, true);
			NGUITools.SetActive(this._login, true);
			NGUITools.SetActive(this._logout, false);
		}
		if (!Hub.Instance.FacebookManager.IsLoggedIn && flag && localUser.HasEmail)
		{
			NGUITools.SetActive(this._fbLogin, true);
			if (flag2)
			{
				global::EB.Debug.Log("FbLogout", new object[0]);
				GameObject objectExactMatch = Util.GetObjectExactMatch(this._anchorFbLogin, "Anchor_Fb");
				this._fbLogin.transform.position = objectExactMatch.transform.position;
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._anchorFbLogin, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch2.transform.position;
			}
			else
			{
				global::EB.Debug.Log("FbLoginCreate", new object[0]);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch3.transform.position;
				GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_Fb");
				this._fbLogin.transform.position = objectExactMatch4.transform.position;
				GameObject objectExactMatch5 = Util.GetObjectExactMatch(this._anchorFbLoginCreate, "Anchor_Create");
				this._create.transform.position = objectExactMatch5.transform.position;
			}
		}
		else
		{
			NGUITools.SetActive(this._fbLogin, false);
			if (flag2)
			{
				global::EB.Debug.Log("LoginOnly", new object[0]);
				this._accountButtons.transform.position = this._anchorLoginOnly.transform.position;
			}
			else
			{
				global::EB.Debug.Log("LoginCreate", new object[0]);
				GameObject objectExactMatch6 = Util.GetObjectExactMatch(this._anchorLoginCreate, "Anchor_AccountButtons");
				this._accountButtons.transform.position = objectExactMatch6.transform.position;
				GameObject objectExactMatch7 = Util.GetObjectExactMatch(this._anchorLoginCreate, "Anchor_Create");
				this._create.transform.position = objectExactMatch7.transform.position;
			}
		}
		this._buttonPositions.Clear();
		this._buttonPositions.Add(this._fbLogin, this._fbLogin.transform.localPosition);
		this._buttonPositions.Add(this._accountButtons, this._fbLogin.transform.localPosition);
		this._buttonPositions.Add(this._create, this._fbLogin.transform.localPosition);
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x0008013C File Offset: 0x0007E33C
	private void OnChangeLanguage()
	{
		ScreenManager.Instance.OpenScreen("SelectLanguageUI", false);
	}

	// Token: 0x060013E5 RID: 5093 RVA: 0x00080150 File Offset: 0x0007E350
	private void OnLogin()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Existing;
		Hub.Instance.LoginManager.Upgrade();
	}

	// Token: 0x060013E6 RID: 5094 RVA: 0x00080180 File Offset: 0x0007E380
	private void OnCreate()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Create;
		Hub.Instance.LoginManager.Upgrade();
	}

	// Token: 0x060013E7 RID: 5095 RVA: 0x000801B0 File Offset: 0x0007E3B0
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

	// Token: 0x060013E8 RID: 5096 RVA: 0x000801F4 File Offset: 0x0007E3F4
	private void OnBackClicked()
	{
		this.cr.EnableInput();
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", false);
		if (Hub.Instance.LoginManager.LoginState != LoginState.LoggedIn)
		{
			Setup.Instance.LoadMainSceneOnLogin = true;
			Setup.Instance.Login(false);
		}
		else
		{
			ScreenManager.Instance.CloseScreen();
		}
	}

	// Token: 0x060013E9 RID: 5097 RVA: 0x00080260 File Offset: 0x0007E460
	private void OnLogout()
	{
		Setup.Instance.Logout();
	}

	// Token: 0x060013EA RID: 5098 RVA: 0x0008026C File Offset: 0x0007E46C
	private void OnMusicSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._musicSlider.gameObject, "NoSoundIcon");
		if (this._musicSlider.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		float musicLevel = AudioControl.MusicLevel;
		AudioControl.MusicLevel = this._musicSlider.sliderValue;
		if (musicLevel == 0f && AudioControl.MusicLevel > 0f)
		{
			AudioControl.EnableJukebox(true);
		}
	}

	// Token: 0x060013EB RID: 5099 RVA: 0x000802F8 File Offset: 0x0007E4F8
	private void OnSFXSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._sfxSlider.gameObject, "NoSoundIcon");
		if (this._sfxSlider.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.SFXLevel = this._sfxSlider.sliderValue;
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x00080360 File Offset: 0x0007E560
	private void OnSupport()
	{
		Hub.Instance.GetManager<LoginManagerKabam>().GetSupportUrl(delegate(string err, string url)
		{
			Application.OpenURL(url);
		});
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x0008039C File Offset: 0x0007E59C
	private void OnComingSoon()
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x000803AC File Offset: 0x0007E5AC
	private void OnLegal()
	{
		ScreenManager.Instance.OpenScreen("LegalTextUI", true);
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x000803C0 File Offset: 0x0007E5C0
	private void OnPrivacy()
	{
		string url_PRIVACY = Tuning.Instance.URL_PRIVACY;
		Application.OpenURL(url_PRIVACY);
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x000803E0 File Offset: 0x0007E5E0
	private void OnMoreGames()
	{
		MobileXPromoPlugin.ViewMoreGames();
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x000803E8 File Offset: 0x0007E5E8
	private void OnForum()
	{
		string text = Tuning.Instance.ForumUrl;
		switch (Localizer.Current)
		{
		case Language.French:
			text = "http://community.kabam.com/forums/forumdisplay.php?944";
			break;
		case Language.Italian:
			text = "http://community.kabam.com/forums/forumdisplay.php?945";
			break;
		case Language.German:
			text = "http://community.kabam.com/forums/forumdisplay.php?986";
			break;
		case Language.Spanish:
			text = "http://community.kabam.com/forums/forumdisplay.php?946";
			break;
		case Language.Russian:
			text = "http://community.kabam.com/forums/forumdisplay.php?948";
			break;
		case Language.Korean:
			text = "http://community.kabam.com/forums/forumdisplay.php?949";
			break;
		}
		global::EB.Debug.Log("OnForum url = " + text, new object[0]);
		if (string.IsNullOrEmpty(text))
		{
			global::EB.Debug.LogError("url for " + Localizer.Current + " is null or empty!!!!", new object[0]);
			text = Tuning.Instance.ForumUrl;
		}
		Application.OpenURL(text);
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x000804CC File Offset: 0x0007E6CC
	private void OnToggleUnit()
	{
		Options.UseImperial = !Options.UseImperial;
		AnimatePosition.Do(this._unitToggle, EZAnimation.ANIM_MODE.To, (!Options.UseImperial) ? this._locatorMetric.transform.localPosition : this._locatorImperial.transform.localPosition, new EZAnimation.Interpolator(EZAnimation.sinusIn), Tuning.Instance.ToggleDuration, Tuning.Instance.ToggleDelay, null, null);
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x00080544 File Offset: 0x0007E744
	private void OnLoginFacebook(GameObject caller)
	{
		Hub.Instance.LoginManager.LoginFacebook();
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x00080558 File Offset: 0x0007E758
	private void OnFBLogout()
	{
		Hub.Instance.FacebookManager.Disconnect(true);
		this.Refresh();
		this.AnimateInButtons();
	}

	// Token: 0x040013CD RID: 5069
	public UIFontBase smallerFontSelector;

	// Token: 0x040013CE RID: 5070
	private GameObject _animBG;

	// Token: 0x040013CF RID: 5071
	private GameObject _title;

	// Token: 0x040013D0 RID: 5072
	private GameObject _topBox;

	// Token: 0x040013D1 RID: 5073
	private GameObject _gameBox;

	// Token: 0x040013D2 RID: 5074
	private GameObject _forumBox;

	// Token: 0x040013D3 RID: 5075
	private GameObject _supportBox;

	// Token: 0x040013D4 RID: 5076
	private GameObject _controls;

	// Token: 0x040013D5 RID: 5077
	private GameObject _accountButtons;

	// Token: 0x040013D6 RID: 5078
	private GameObject _login;

	// Token: 0x040013D7 RID: 5079
	private GameObject _logout;

	// Token: 0x040013D8 RID: 5080
	private GameObject _create;

	// Token: 0x040013D9 RID: 5081
	private GameObject _Legal;

	// Token: 0x040013DA RID: 5082
	private GameObject _Privacy;

	// Token: 0x040013DB RID: 5083
	private GameObject _fbLogin;

	// Token: 0x040013DC RID: 5084
	private TopBarUI _topBarUI;

	// Token: 0x040013DD RID: 5085
	private UITexture _flagDoubleIcon1;

	// Token: 0x040013DE RID: 5086
	private UITexture _flagDoubleIcon2;

	// Token: 0x040013DF RID: 5087
	private UITexture _flagSingleIcon;

	// Token: 0x040013E0 RID: 5088
	private CameraRotation cr;

	// Token: 0x040013E1 RID: 5089
	private UISlider _musicSlider;

	// Token: 0x040013E2 RID: 5090
	private UISlider _sfxSlider;

	// Token: 0x040013E3 RID: 5091
	private GameObject _unitToggle;

	// Token: 0x040013E4 RID: 5092
	private GameObject _locatorMetric;

	// Token: 0x040013E5 RID: 5093
	private GameObject _locatorImperial;

	// Token: 0x040013E6 RID: 5094
	private OrderedDictionary _originalPositions = new OrderedDictionary();

	// Token: 0x040013E7 RID: 5095
	private OrderedDictionary _buttonPositions = new OrderedDictionary();

	// Token: 0x040013E8 RID: 5096
	private Id _playerId;

	// Token: 0x040013E9 RID: 5097
	private GameObject _anchorFbLoginCreate;

	// Token: 0x040013EA RID: 5098
	private GameObject _anchorLoginOnly;

	// Token: 0x040013EB RID: 5099
	private GameObject _anchorLoginCreate;

	// Token: 0x040013EC RID: 5100
	private GameObject _anchorFbLogin;
}
