using System;
using UnityEngine;

// Token: 0x02000266 RID: 614
[AddComponentMenu("NGUI/UI/Input (Saved)")]
public class UIInputSaved : UIInput
{
	// Token: 0x060011DF RID: 4575 RVA: 0x00053A28 File Offset: 0x00051C28
	private void Awake()
	{
		this.onSubmit = new UIInput.OnSubmit(this.SaveToPlayerPrefs);
		if (!string.IsNullOrEmpty(this.playerPrefsField) && PlayerPrefs.HasKey(this.playerPrefsField))
		{
			base.text = PlayerPrefs.GetString(this.playerPrefsField);
		}
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x00053A78 File Offset: 0x00051C78
	private void SaveToPlayerPrefs(string val)
	{
		if (!string.IsNullOrEmpty(this.playerPrefsField))
		{
			PlayerPrefs.SetString(this.playerPrefsField, val);
		}
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x00053A98 File Offset: 0x00051C98
	private void OnApplicationQuit()
	{
		this.SaveToPlayerPrefs(base.text);
	}

	// Token: 0x04000B69 RID: 2921
	public string playerPrefsField;
}
