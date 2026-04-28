using System;
using UnityEngine;

// Token: 0x02000223 RID: 547
[AddComponentMenu("NGUI/Interaction/Saved Option")]
public class UISavedOption : MonoBehaviour
{
	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000FCD RID: 4045 RVA: 0x00044F50 File Offset: 0x00043150
	private string key
	{
		get
		{
			return (!string.IsNullOrEmpty(this.keyName)) ? this.keyName : ("NGUI State: " + base.name);
		}
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x00044F80 File Offset: 0x00043180
	private void Awake()
	{
		this.mList = base.GetComponent<UIPopupList>();
		this.mCheck = base.GetComponent<UICheckbox>();
		if (this.mList != null)
		{
			UIPopupList uipopupList = this.mList;
			uipopupList.onSelectionChange = (UIPopupList.OnSelectionChange)Delegate.Combine(uipopupList.onSelectionChange, new UIPopupList.OnSelectionChange(this.SaveSelection));
		}
		if (this.mCheck != null)
		{
			UICheckbox uicheckbox = this.mCheck;
			uicheckbox.onStateChange = (UICheckbox.OnStateChange)Delegate.Combine(uicheckbox.onStateChange, new UICheckbox.OnStateChange(this.SaveState));
		}
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x00045018 File Offset: 0x00043218
	private void OnDestroy()
	{
		if (this.mCheck != null)
		{
			UICheckbox uicheckbox = this.mCheck;
			uicheckbox.onStateChange = (UICheckbox.OnStateChange)Delegate.Remove(uicheckbox.onStateChange, new UICheckbox.OnStateChange(this.SaveState));
		}
		if (this.mList != null)
		{
			UIPopupList uipopupList = this.mList;
			uipopupList.onSelectionChange = (UIPopupList.OnSelectionChange)Delegate.Remove(uipopupList.onSelectionChange, new UIPopupList.OnSelectionChange(this.SaveSelection));
		}
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x00045098 File Offset: 0x00043298
	private void OnEnable()
	{
		if (this.mList != null)
		{
			string @string = PlayerPrefs.GetString(this.key);
			if (!string.IsNullOrEmpty(@string))
			{
				this.mList.selection = @string;
			}
			return;
		}
		if (this.mCheck != null)
		{
			this.mCheck.isChecked = PlayerPrefs.GetInt(this.key, 1) != 0;
		}
		else
		{
			string string2 = PlayerPrefs.GetString(this.key);
			UICheckbox[] componentsInChildren = base.GetComponentsInChildren<UICheckbox>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				UICheckbox uicheckbox = componentsInChildren[i];
				uicheckbox.isChecked = uicheckbox.name == string2;
				i++;
			}
		}
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x00045154 File Offset: 0x00043354
	private void OnDisable()
	{
		if (this.mCheck == null && this.mList == null)
		{
			UICheckbox[] componentsInChildren = base.GetComponentsInChildren<UICheckbox>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				UICheckbox uicheckbox = componentsInChildren[i];
				if (uicheckbox.isChecked)
				{
					this.SaveSelection(uicheckbox.name);
					break;
				}
				i++;
			}
		}
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x000451C0 File Offset: 0x000433C0
	private void SaveSelection(string selection)
	{
		PlayerPrefs.SetString(this.key, selection);
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x000451D0 File Offset: 0x000433D0
	private void SaveState(bool state)
	{
		PlayerPrefs.SetInt(this.key, (!state) ? 0 : 1);
	}

	// Token: 0x0400098C RID: 2444
	public string keyName;

	// Token: 0x0400098D RID: 2445
	private UIPopupList mList;

	// Token: 0x0400098E RID: 2446
	private UICheckbox mCheck;
}
