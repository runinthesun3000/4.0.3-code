using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002E0 RID: 736
public class SplashUI : MonoBehaviour
{
	// Token: 0x060015E4 RID: 5604 RVA: 0x00094B1C File Offset: 0x00092D1C
	private void Awake()
	{
		this._continueBtn = Util.GetObjectExactMatch(base.gameObject, "Continue_btn");
		this._loginBtn = Util.GetObjectExactMatch(base.gameObject, "Login_btn");
		this._bgTexture = Util.GetObjectExactMatch(base.gameObject, "Logo_Fast").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_splashscreen/" + this.GetScreenBGName(), this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		this._tapLabel = Util.GetObjectExactMatch(base.gameObject, "Label_Tap");
		UILabel component = this._tapLabel.GetComponent<UILabel>();
		component.text = "ID_UI_TAP_TO_CONTINUE";
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			this._allowContinue = false;
		}
		else
		{
			this._allowContinue = true;
		}
		if (!Hub.Instance.LoginManager.IsGuestAccount)
		{
			NGUITools.SetActive(this._loginBtn, false);
		}
		this._continuePressed = false;
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x00094C10 File Offset: 0x00092E10
	private void OnCarLoaded()
	{
		this._allowContinue = true;
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x00094C1C File Offset: 0x00092E1C
	private void Update()
	{
		if (ScreenManager.Instance.GetActivePopup() != base.gameObject)
		{
			return;
		}
		if (this._continuePressed)
		{
			if (this._allowContinue)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
				ScreenManager.Instance.CloseScreen();
			}
			else if (this._tapLabel != null)
			{
				UILabel component = this._tapLabel.GetComponent<UILabel>();
				if (component != null)
				{
					component.text = "ID_UI_PLEASE_WAIT";
				}
			}
		}
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x00094CB8 File Offset: 0x00092EB8
	private void OnContinue()
	{
		this._continuePressed = true;
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x00094CC4 File Offset: 0x00092EC4
	private void OnLoggedIn()
	{
		Setup.Instance.introDone = true;
		if (ScreenManager.Instance.PopupOpen)
		{
			ScreenManager.Instance.ClosePopup("SplashUI");
		}
		Setup.Instance.CarLoadComplete();
		Setup.Instance.LoadMainScene();
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x00094D10 File Offset: 0x00092F10
	private void OnLoginClicked()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Existing;
		Setup.Instance.LoadMainSceneOnLogin = false;
		Hub.Instance.LoginManager.UpgradeWithGuestBtn();
		GameObject popup = ScreenManager.Instance.GetPopup("LoginExistingUI");
		if (popup != null)
		{
			popup.GetComponent<LoginExistingUI>().PlayAsGuestCallback = SafeAction.Wrap(this, delegate
			{
				ScreenManager.Instance.ClosePopup("SplashUI");
			});
		}
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x00094D94 File Offset: 0x00092F94
	private void OnBackClicked()
	{
		ScreenManager.Instance.OpenPopup("BackConfirmationUI", true);
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x00094DA8 File Offset: 0x00092FA8
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._bgTexture.mainTexture = texture;
			this._bgTexture.MakePixelPerfect();
			this._bgTexture.GetComponent<TextureFade>().SetTexture(this._bgTexture);
		}
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x00094DF0 File Offset: 0x00092FF0
	private string GetScreenBGName()
	{
		switch (global::EB.Version.GetCountry())
		{
		case Country.Argentina:
		case Country.Bolivia:
		case Country.Chile:
		case Country.Colombia:
		case Country.CostaRica:
		case Country.DominicanRepublic:
		case Country.Ecuador:
		case Country.ElSalvador:
		case Country.Guatemala:
		case Country.Honduras:
		case Country.Mexico:
		case Country.Nicaragua:
		case Country.Panama:
		case Country.Paraguay:
		case Country.Peru:
		case Country.Uruguay:
		case Country.Venezuela:
			return "SplashLogo_SP_LATAM";
		case Country.Brazil:
			return "SplashLogo_BRZ";
		case Country.China:
			return "SplashLogo_SIM_CHN";
		case Country.France:
			return "SplashLogo_FR";
		case Country.Germany:
			return "SplashLogo_GER";
		case Country.HongKong:
			return "SplashLogo_HK";
		case Country.Italy:
			return "SplashLogo_ITY";
		case Country.Japon:
			return "SplashLogo_JAP";
		case Country.Korea:
			return "SplashLogo_KOR";
		case Country.Portugal:
			return "SplashLogo_POR";
		case Country.Russia:
			return "SplashLogo_RUS";
		case Country.Spain:
			return "SplashLogo_SP_SPAIN";
		case Country.Taiwan:
			return "SplashLogo_TRAD_CHN";
		case Country.Turkey:
			return "SplashLogo_TR";
		}
		return "SplashLogo_ENG";
	}

	// Token: 0x04001615 RID: 5653
	private UITexture _bgTexture;

	// Token: 0x04001616 RID: 5654
	private GameObject _tapLabel;

	// Token: 0x04001617 RID: 5655
	private GameObject _continueBtn;

	// Token: 0x04001618 RID: 5656
	private GameObject _loginBtn;

	// Token: 0x04001619 RID: 5657
	private bool _allowContinue;

	// Token: 0x0400161A RID: 5658
	private bool _continuePressed;
}
