using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000305 RID: 773
public class ButtonScript : MonoBehaviour
{
	// Token: 0x14000002 RID: 2
	// (add) Token: 0x0600176B RID: 5995 RVA: 0x000A0F90 File Offset: 0x0009F190
	// (remove) Token: 0x0600176C RID: 5996 RVA: 0x000A0FB4 File Offset: 0x0009F1B4
	public event ButtonScript.buttonEventHandler onButtonClick
	{
		add
		{
			if (this._onButtonClick.IndexOf(value) < 0)
			{
				this._onButtonClick.Add(value);
			}
		}
		remove
		{
			this._onButtonClick.Remove(value);
		}
	}

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x0600176D RID: 5997 RVA: 0x000A0FC4 File Offset: 0x0009F1C4
	// (remove) Token: 0x0600176E RID: 5998 RVA: 0x000A0FE8 File Offset: 0x0009F1E8
	public event ButtonScript.buttonPressHandler onButtonPress
	{
		add
		{
			if (this._onButtonPress.IndexOf(value) < 0)
			{
				this._onButtonPress.Add(value);
			}
		}
		remove
		{
			this._onButtonPress.Remove(value);
		}
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x000A0FF8 File Offset: 0x0009F1F8
	private void Awake()
	{
		this._isEnabled = true;
		this.background = Util.GetObjectExactMatch(base.gameObject, "Background");
		if (this.background != null && this.background.GetComponent<UISlicedSprite>())
		{
			this.enabledColor = this.background.GetComponent<UISlicedSprite>().color;
		}
		this.outline = Util.GetObjectExactMatch(base.gameObject, "Outline");
		if (this.outline != null)
		{
			this.originalOutlinePosition = this.outline.transform.localPosition;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Label");
		if (objectExactMatch != null)
		{
			this.label = objectExactMatch.GetComponent<UILabel>();
			this.originalLabelPosition = this.label.transform.localPosition;
			this.originalLabelScale = this.label.transform.localScale;
			this.SetText(this.label.text);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Glow");
		if (objectExactMatch2 != null)
		{
			this.glow = objectExactMatch2.GetComponent<UISlicedSprite>();
		}
		if (this.glow != null)
		{
			this.glow.alpha = 0f;
		}
		this.icon = Util.GetObjectExactMatch(base.gameObject, "Icon");
		if (!string.IsNullOrEmpty(this.FXPrefab))
		{
			this.glare = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("NewUI/" + this.FXPrefab, typeof(GameObject)));
			this.glare.transform.parent = base.gameObject.transform;
			this.glare.transform.localPosition = new Vector3(0f, 0f, this.background.transform.localPosition.z - 2f);
			this.glare.transform.localRotation = Quaternion.identity;
			this.glare.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	// Token: 0x06001770 RID: 6000 RVA: 0x000A1234 File Offset: 0x0009F434
	public void SetEnabled(bool isEnabled)
	{
		this._isEnabled = isEnabled;
		Color color = ((!isEnabled) ? this.disabledColor : this.enabledColor);
		if (this.background != null)
		{
			this.background.GetComponent<UISlicedSprite>().color = color;
			this.background.GetComponent<UISprite>().alpha = 1f;
		}
		if (this.glow != null)
		{
			this.glow.color = color;
			this.glow.alpha = 0f;
		}
		if (this.label != null)
		{
			this.label.color = ((!isEnabled) ? this.disabledLabelColor : this.enabledLabelColor);
		}
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x000A12F8 File Offset: 0x0009F4F8
	public void SetText(string s)
	{
		if (this.label != null)
		{
			UIUtils.AssignTextAndResize(this.label, s, this.originalLabelScale);
		}
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x000A1320 File Offset: 0x0009F520
	private void OnDestroy()
	{
		global::UnityEngine.Object.Destroy(this.glare);
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x000A1330 File Offset: 0x0009F530
	private void Start()
	{
		if (this.background != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.background);
			uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener2 = UIEventListener.Get(this.background);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		else if (this.icon != null)
		{
			UIEventListener uieventListener3 = UIEventListener.Get(this.icon);
			uieventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener3.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener4 = UIEventListener.Get(this.icon);
			uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		else
		{
			global::EB.Debug.LogError("Unable to add UIEventListener to ButtonScript " + base.name, new object[] { this });
		}
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x000A1438 File Offset: 0x0009F638
	private void ButtonPress(GameObject go, bool isPressed)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (isPressed)
		{
			num = this.xFlipOnClick;
			num2 = this.yFlipOnClick;
			num3 = -1f;
			num4 = 1f;
			this.glowActive = true;
			if (this.background != null && this._isEnabled && this.enableColorSwapOnClick)
			{
				UISlicedSprite component = this.background.GetComponent<UISlicedSprite>();
				if (component)
				{
					this.cachedUnClickColor = component.color;
					this.background.GetComponent<UISlicedSprite>().color = this.clickColor;
				}
			}
		}
		else
		{
			this.glowActive = false;
			if (this.background != null && this._isEnabled && this.enableColorSwapOnClick)
			{
				UISlicedSprite component2 = this.background.GetComponent<UISlicedSprite>();
				if (component2)
				{
					component2.color = this.cachedUnClickColor;
				}
			}
		}
		Quaternion quaternion = Quaternion.Euler(new Vector3(num, num2, 0f));
		if (this.background != null)
		{
			this.background.transform.localRotation = quaternion;
		}
		if (this.label != null)
		{
			this.label.gameObject.transform.localPosition = this.originalLabelPosition + new Vector3(num3, num4, 0f);
		}
		if (this.outline != null)
		{
			this.outline.gameObject.transform.localPosition = this.originalOutlinePosition + new Vector3(num3, num4, 0f);
		}
		if (this.icon != null)
		{
			this.icon.gameObject.transform.localPosition = this.originalIconPosition + new Vector3(num3, num4, 0f);
		}
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this._onButtonPress)
		{
			arrayList.Add(obj);
		}
		foreach (object obj2 in arrayList)
		{
			ButtonScript.buttonPressHandler buttonPressHandler = (ButtonScript.buttonPressHandler)obj2;
			buttonPressHandler(base.gameObject, isPressed);
		}
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x000A1708 File Offset: 0x0009F908
	private void ButtonClick(GameObject go)
	{
		AudioEmitter component = base.GetComponent<AudioEmitter>();
		if (component != null)
		{
			component.Play();
		}
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this._onButtonClick)
		{
			arrayList.Add(obj);
		}
		foreach (object obj2 in arrayList)
		{
			ButtonScript.buttonEventHandler buttonEventHandler = (ButtonScript.buttonEventHandler)obj2;
			buttonEventHandler(base.gameObject);
		}
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x000A1800 File Offset: 0x0009FA00
	private void Update()
	{
		if (this.glowActive)
		{
			this.glowAlpha += global::UnityEngine.Time.deltaTime * this.glowSpeed;
		}
		else
		{
			this.glowAlpha -= global::UnityEngine.Time.deltaTime * this.glowSpeed;
		}
		this.glowAlpha = Mathf.Clamp(this.glowAlpha, 0f, 1f);
		if (this.glow != null)
		{
			this.glow.alpha = this.glowAlpha;
		}
	}

	// Token: 0x040017E4 RID: 6116
	private GameObject background;

	// Token: 0x040017E5 RID: 6117
	private GameObject outline;

	// Token: 0x040017E6 RID: 6118
	private UILabel label;

	// Token: 0x040017E7 RID: 6119
	private UISlicedSprite glow;

	// Token: 0x040017E8 RID: 6120
	private GameObject icon;

	// Token: 0x040017E9 RID: 6121
	public string FXPrefab;

	// Token: 0x040017EA RID: 6122
	private Color enabledColor = new Color(0f, 0.996078432f, 0.854901969f);

	// Token: 0x040017EB RID: 6123
	private Color disabledColor = new Color(0.784313738f, 0.784313738f, 0.784313738f);

	// Token: 0x040017EC RID: 6124
	private Color enabledLabelColor = new Color(1f, 1f, 1f);

	// Token: 0x040017ED RID: 6125
	private Color disabledLabelColor = new Color(0.784313738f, 0.784313738f, 0.784313738f);

	// Token: 0x040017EE RID: 6126
	private ArrayList _onButtonClick = new ArrayList();

	// Token: 0x040017EF RID: 6127
	private ArrayList _onButtonPress = new ArrayList();

	// Token: 0x040017F0 RID: 6128
	private Vector3 originalLabelPosition;

	// Token: 0x040017F1 RID: 6129
	private Vector3 originalLabelScale;

	// Token: 0x040017F2 RID: 6130
	private Vector3 originalOutlinePosition;

	// Token: 0x040017F3 RID: 6131
	private Vector3 originalIconPosition;

	// Token: 0x040017F4 RID: 6132
	private GameObject glare;

	// Token: 0x040017F5 RID: 6133
	private float glowAlpha;

	// Token: 0x040017F6 RID: 6134
	private float glowSpeed = 4f;

	// Token: 0x040017F7 RID: 6135
	private bool glowActive;

	// Token: 0x040017F8 RID: 6136
	private bool assigned;

	// Token: 0x040017F9 RID: 6137
	public float xFlipOnClick = 180f;

	// Token: 0x040017FA RID: 6138
	public float yFlipOnClick = 180f;

	// Token: 0x040017FB RID: 6139
	public Color clickColor = new Color(1f, 1f, 1f);

	// Token: 0x040017FC RID: 6140
	private Color cachedUnClickColor;

	// Token: 0x040017FD RID: 6141
	public bool enableColorSwapOnClick;

	// Token: 0x040017FE RID: 6142
	private bool _isEnabled;

	// Token: 0x02000336 RID: 822
	// (Invoke) Token: 0x060018C4 RID: 6340
	public delegate void buttonEventHandler(GameObject go);

	// Token: 0x02000337 RID: 823
	// (Invoke) Token: 0x060018C8 RID: 6344
	public delegate void buttonPressHandler(GameObject go, bool isPressed);
}
