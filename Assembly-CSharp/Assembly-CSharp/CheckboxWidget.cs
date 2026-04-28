using System;
using EB;
using UnityEngine;

// Token: 0x02000306 RID: 774
public class CheckboxWidget : MonoBehaviour
{
	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x06001778 RID: 6008 RVA: 0x000A18CC File Offset: 0x0009FACC
	// (set) Token: 0x06001779 RID: 6009 RVA: 0x000A18D4 File Offset: 0x0009FAD4
	public Color OverrideCheckedLabelColor
	{
		get
		{
			return this._overrideColor;
		}
		set
		{
			this._overrideColor = value;
			this._checkboxLabel.color = this._overrideColor;
		}
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x000A18F0 File Offset: 0x0009FAF0
	private void Awake()
	{
		this._checkboxLabel = Util.GetObjectExactMatch(base.gameObject, "LabelMessage").GetComponent<UILabel>();
		this._checkbox = Util.GetObjectExactMatch(base.gameObject, "CheckBox").GetComponent<UISlicedSprite>();
		this._checkmark = Util.GetObjectExactMatch(base.gameObject, "CheckMark").GetComponent<UISprite>();
		this._overrideColor = this._checkedColor;
		this.UnCheck();
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x000A1960 File Offset: 0x0009FB60
	public void SetLabelText(string text)
	{
		this._checkboxLabel.text = text;
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x000A1970 File Offset: 0x0009FB70
	public void Check()
	{
		this._checkbox.color = this._checkedColor;
		this._checkboxLabel.color = this.OverrideCheckedLabelColor;
		NGUITools.SetActive(this._checkmark.gameObject, true);
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x000A19B0 File Offset: 0x0009FBB0
	public void UnCheck()
	{
		NGUITools.SetActive(this._checkmark.gameObject, false);
		this._checkbox.color = this._uncheckedColor;
	}

	// Token: 0x040017FF RID: 6143
	private UILabel _checkboxLabel;

	// Token: 0x04001800 RID: 6144
	private UISlicedSprite _checkbox;

	// Token: 0x04001801 RID: 6145
	private UISprite _checkmark;

	// Token: 0x04001802 RID: 6146
	private Color _checkedColor = new Color(0.11f, 0.72f, 0.03f, 1f);

	// Token: 0x04001803 RID: 6147
	private Color _uncheckedColor = Color.white;

	// Token: 0x04001804 RID: 6148
	private Color _overrideColor;
}
