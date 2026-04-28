using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000254 RID: 596
public class CameraUI : MonoBehaviour
{
	// Token: 0x06000FDE RID: 4062 RVA: 0x0005F5C4 File Offset: 0x0005D7C4
	private void Start()
	{
		if (!Tuning.Instance.EnableFacebookPhotoShare)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
			if (!Hub.Instance.FacebookManager.IsLoggedIn)
			{
				objectExactMatch.collider.enabled = false;
				UIWidget[] componentsInChildren = objectExactMatch.GetComponentsInChildren<UIWidget>();
				foreach (UIWidget uiwidget in componentsInChildren)
				{
					uiwidget.alpha = 0.2f;
				}
			}
		}
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x0005F644 File Offset: 0x0005D844
	private void OnBackClicked()
	{
		if (UICameraController.Instance.CameraTransitionProgress >= 1f)
		{
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x0005F680 File Offset: 0x0005D880
	private void OnShare()
	{
		if (!this._busy)
		{
			this._busy = true;
			this.DoShare();
		}
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x0005F69C File Offset: 0x0005D89C
	private void DoShare()
	{
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			string[] array = new string[] { "publish_actions" };
			Hub.Instance.FacebookManager.SDK.CheckPermissions(array, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (success)
				{
					Camera camera = GameObject.Find("Main Camera").camera;
					if (camera != null)
					{
						GameObject gameObject2 = new GameObject("Share camera", new Type[] { typeof(Camera) });
						gameObject2.camera.CopyFrom(camera);
						Texture2D texture2D = global::TextureUtils.TakeScreenshot(gameObject2.camera, 512, 384);
						global::UnityEngine.Object.Destroy(gameObject2);
						base.StartCoroutine(PhotoManager.Instance.GenerateCompositeImage(texture2D, delegate(Texture2D tex)
						{
							PhotoManager.Instance.StorePhoto("sharing", tex);
							ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
							this._busy = false;
						}));
					}
				}
				else
				{
					GameObject gameObject3 = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
					if (gameObject3 != null)
					{
						ConfirmationUI component2 = gameObject3.GetComponent<ConfirmationUI>();
						if (component2 != null)
						{
							component2.SetParametersFB("ID_UI_FB_PERMISSION_TITLE", "ID_UI_FB_PERMISSION_WARNING_SHORT", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", null);
						}
					}
					this._busy = false;
				}
			}));
		}
		else
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("ConfirmationUI", true);
			if (gameObject != null)
			{
				ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
				if (component != null)
				{
					component.SetParametersFB("ID_UI_LOGIN_FACEBOOK_TITLE", "ID_UI_LOGIN_FACEBOOK_WARNING_LONG", PopupScript.POPUP_TYPE.OK_CANCEL, "ID_UI_COMMON_OK", "ID_UI_COMMON_CANCEL", null);
				}
			}
			this._busy = false;
		}
	}

	// Token: 0x04001004 RID: 4100
	private bool _busy;
}
