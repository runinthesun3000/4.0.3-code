using System;
using UnityEngine;

// Token: 0x02000269 RID: 617
[RequireComponent(typeof(UIWidget))]
[AddComponentMenu("NGUI/UI/Localize")]
public class UILocalize : MonoBehaviour
{
	// Token: 0x06001208 RID: 4616 RVA: 0x00054AEC File Offset: 0x00052CEC
	private void OnLocalize(Localization loc)
	{
		if (this.mLanguage != loc.currentLanguage)
		{
			this.Localize();
		}
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x00054B0C File Offset: 0x00052D0C
	private void OnEnable()
	{
		if (this.mStarted && Localization.instance != null)
		{
			this.Localize();
		}
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x00054B30 File Offset: 0x00052D30
	private void Start()
	{
		this.mStarted = true;
		if (Localization.instance != null)
		{
			this.Localize();
		}
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x00054B50 File Offset: 0x00052D50
	public void Localize()
	{
		Localization instance = Localization.instance;
		UIWidget component = base.GetComponent<UIWidget>();
		UILabel uilabel = component as UILabel;
		UISprite uisprite = component as UISprite;
		if (string.IsNullOrEmpty(this.mLanguage) && string.IsNullOrEmpty(this.key) && uilabel != null)
		{
			this.key = uilabel.text;
		}
		string text = ((!string.IsNullOrEmpty(this.key)) ? instance.Get(this.key) : instance.Get(component.name));
		if (uilabel != null)
		{
			UIInput uiinput = NGUITools.FindInParents<UIInput>(uilabel.gameObject);
			if (uiinput != null && uiinput.label == uilabel)
			{
				uiinput.defaultText = text;
			}
			else
			{
				uilabel.text = text;
			}
		}
		else if (uisprite != null)
		{
			uisprite.spriteName = text;
			uisprite.MakePixelPerfect();
		}
		this.mLanguage = instance.currentLanguage;
	}

	// Token: 0x04000B88 RID: 2952
	public string key;

	// Token: 0x04000B89 RID: 2953
	private string mLanguage;

	// Token: 0x04000B8A RID: 2954
	private bool mStarted;
}
