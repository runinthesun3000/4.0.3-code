using System;
using System.Collections;
using EB;
using EB.Sparx;
using Facebook;
using UnityEngine;

// Token: 0x020002BE RID: 702
public class PhotoShareUI : MonoBehaviour
{
	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06001464 RID: 5220 RVA: 0x00084B6C File Offset: 0x00082D6C
	// (set) Token: 0x06001465 RID: 5221 RVA: 0x00084BB0 File Offset: 0x00082DB0
	private string Caption
	{
		get
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			return (!(uiinput != null)) ? string.Empty : uiinput.text;
		}
		set
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
			UIInput uiinput = Util.FindComponent<UIInput>(objectExactMatch);
			if (uiinput != null)
			{
				uiinput.text = value;
			}
		}
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x00084BE8 File Offset: 0x00082DE8
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Texture");
		if (objectExactMatch != null)
		{
			UITexture component = objectExactMatch.GetComponent<UITexture>();
			if (component != null)
			{
				component.mainTexture = PhotoManager.Instance.GetPhoto("sharing");
			}
		}
		base.transform.localPosition = new Vector3(0f, 0f, -295f);
		if (!Hub.Instance.FacebookManager.IsLoggedIn)
		{
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
			NGUITools.SetActive(objectExactMatch2, false);
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "ButtonCancel");
			objectExactMatch3.transform.localPosition = new Vector3(0f, -170f, 0f);
		}
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x00084CB8 File Offset: 0x00082EB8
	public void OnSubmit(string inputString)
	{
		this.Caption = inputString;
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x00084CC4 File Offset: 0x00082EC4
	private void OnShare(GameObject caller)
	{
		this._doShare = true;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		if (Hub.Instance.FacebookManager.IsLoggedIn)
		{
			global::EB.Debug.Log("I have an access token already", new object[0]);
			base.StartCoroutine(this.DoShare());
		}
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x00084D20 File Offset: 0x00082F20
	private IEnumerator DoShare()
	{
		while (Hub.Instance.FacebookManager.State == SubSystemState.Connecting)
		{
			yield return new WaitForFixedUpdate();
		}
		global::UnityEngine.Debug.Log(string.Concat(new object[]
		{
			"FB AppId is ",
			FB.AppId,
			", AccessToken is ",
			FB.AccessToken,
			", expires at ",
			FB.AccessTokenExpiresAt,
			" current time is ",
			global::EB.Time.Now
		}));
		this._doShare = false;
		byte[] bytes = global::EB.TextureUtils.ToJPG(PhotoManager.Instance.GetPhoto("sharing"), 100f);
		WWWForm options = new WWWForm();
		options.AddField("message", this.Caption);
		options.AddBinaryData("image", bytes);
		Hub.Instance.FacebookManager.SDK.API("/me/photos", HttpMethod.POST, options, SafeAction.Wrap<FBResult>(this, delegate(FBResult result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result != null)
			{
				if (string.IsNullOrEmpty(result.Error))
				{
					ScreenManager.Instance.CloseScreen();
				}
				else
				{
					global::EB.Debug.LogError(result.Error, new object[0]);
					ScreenManager.Instance.ShowError(result.Error + " - " + result.Text, null);
				}
			}
			else
			{
				global::EB.Debug.LogError("FBResult is null", new object[0]);
				ScreenManager.Instance.ShowError("ID_SPARX_ERROR_FACEBOOK", null);
			}
		}));
		yield break;
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x00084D3C File Offset: 0x00082F3C
	private void OnCancel(GameObject caller)
	{
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x00084D48 File Offset: 0x00082F48
	private void OnDestroy()
	{
	}

	// Token: 0x04001451 RID: 5201
	private bool _doShare;
}
