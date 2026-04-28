using System;
using UnityEngine;

// Token: 0x02000264 RID: 612
[AddComponentMenu("NGUI/UI/Input (Basic)")]
public class UIInput : MonoBehaviour
{
	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x060011D0 RID: 4560 RVA: 0x00052E98 File Offset: 0x00051098
	// (set) Token: 0x060011D1 RID: 4561 RVA: 0x00052EB4 File Offset: 0x000510B4
	public string text
	{
		get
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			return this.mText;
		}
		set
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			this.mText = value;
			if (this.label != null)
			{
				if (string.IsNullOrEmpty(value))
				{
					value = this.mDefaultText;
				}
				this.label.supportEncoding = false;
				this.label.text = ((!this.selected) ? value : (value + this.caratChar));
				this.label.showLastPasswordChar = this.selected;
				this.label.color = ((!this.selected && !(value != this.mDefaultText)) ? this.mDefaultColor : this.activeColor);
			}
		}
	}

	// Token: 0x170002A3 RID: 675
	// (get) Token: 0x060011D2 RID: 4562 RVA: 0x00052F7C File Offset: 0x0005117C
	// (set) Token: 0x060011D3 RID: 4563 RVA: 0x00052F90 File Offset: 0x00051190
	public bool selected
	{
		get
		{
			return UICamera.selectedObject == base.gameObject;
		}
		set
		{
			if (!value && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			else if (value)
			{
				UICamera.selectedObject = base.gameObject;
			}
		}
	}

	// Token: 0x170002A4 RID: 676
	// (get) Token: 0x060011D4 RID: 4564 RVA: 0x00052FD4 File Offset: 0x000511D4
	// (set) Token: 0x060011D5 RID: 4565 RVA: 0x00052FDC File Offset: 0x000511DC
	public string defaultText
	{
		get
		{
			return this.mDefaultText;
		}
		set
		{
			if (this.label.text == this.mDefaultText)
			{
				this.label.text = value;
			}
			this.mDefaultText = value;
		}
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x00053018 File Offset: 0x00051218
	protected void Init()
	{
		if (this.mDoInit)
		{
			this.mDoInit = false;
			if (this.label == null)
			{
				this.label = base.GetComponentInChildren<UILabel>();
			}
			if (this.label != null)
			{
				if (this.useLabelTextAtStart)
				{
					this.mText = this.label.text;
				}
				this.mDefaultText = this.label.text;
				this.mDefaultColor = this.label.color;
				this.label.supportEncoding = false;
				this.mPivot = this.label.pivot;
				this.mPosition = this.label.cachedTransform.localPosition.x;
			}
			else
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x000530EC File Offset: 0x000512EC
	private void OnEnable()
	{
		if (UICamera.IsHighlighted(base.gameObject))
		{
			this.OnSelect(true);
		}
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x00053108 File Offset: 0x00051308
	private void OnDisable()
	{
		if (UICamera.IsHighlighted(base.gameObject))
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x00053124 File Offset: 0x00051324
	private void OnSelect(bool isSelected)
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.label != null && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (isSelected)
			{
				this.mText = ((!(this.label.text == this.mDefaultText)) ? this.label.text : string.Empty);
				this.label.color = this.activeColor;
				if (this.isPassword)
				{
					this.label.password = true;
				}
				if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
				{
					if (this.isPassword)
					{
						this.mKeyboard = TouchScreenKeyboard.Open(this.mText, TouchScreenKeyboardType.Default, false, false, true);
					}
					else
					{
						this.mKeyboard = TouchScreenKeyboard.Open(this.mText, (TouchScreenKeyboardType)this.type, this.autoCorrect);
					}
					if (this.onKeyboardDisplay != null)
					{
						this.onKeyboardDisplay(isSelected);
					}
				}
				else
				{
					Input.imeCompositionMode = IMECompositionMode.On;
					Transform cachedTransform = this.label.cachedTransform;
					Vector3 vector = this.label.pivotOffset;
					vector.y += this.label.relativeSize.y;
					vector = cachedTransform.TransformPoint(vector);
					Input.compositionCursorPos = UICamera.currentCamera.WorldToScreenPoint(vector);
				}
				this.UpdateLabel();
			}
			else
			{
				if (this.mKeyboard != null)
				{
					this.mKeyboard.active = false;
					if (this.onKeyboardDisplay != null)
					{
						this.onKeyboardDisplay(isSelected);
					}
				}
				if (string.IsNullOrEmpty(this.mText))
				{
					this.label.text = this.mDefaultText;
					this.label.color = this.mDefaultColor;
					if (this.isPassword)
					{
						this.label.password = false;
					}
				}
				else
				{
					this.label.text = this.mText;
				}
				this.label.showLastPasswordChar = false;
				Input.imeCompositionMode = IMECompositionMode.Off;
				this.RestoreLabel();
			}
		}
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x00053358 File Offset: 0x00051558
	private void Update()
	{
		if (this.mKeyboard != null)
		{
			string text = this.mKeyboard.text;
			if (this.mText != text)
			{
				this.mText = string.Empty;
				foreach (char c in text)
				{
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						this.mText += c;
					}
				}
				if (this.mText != text)
				{
					this.mKeyboard.text = this.mText;
				}
				if (this.maxChars > 0 && this.mKeyboard.text.Length > this.maxChars)
				{
					this.mKeyboard.text = this.mKeyboard.text.Substring(0, this.maxChars);
				}
				this.UpdateLabel();
			}
			if (this.mKeyboard.done)
			{
				this.mKeyboard = null;
				UIInput.current = this;
				if (this.onSubmit != null)
				{
					this.onSubmit(this.mText);
				}
				if (this.eventReceiver == null)
				{
					this.eventReceiver = base.gameObject;
				}
				this.eventReceiver.SendMessage(this.functionName, this.mText, SendMessageOptions.DontRequireReceiver);
				UIInput.current = null;
				this.selected = false;
				if (this.onKeyboardDisplay != null)
				{
					this.onKeyboardDisplay(false);
				}
			}
		}
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x000534F8 File Offset: 0x000516F8
	private void OnInput(string input)
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.selected && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return;
			}
			int i = 0;
			int length = input.Length;
			while (i < length)
			{
				char c = input[i];
				if (c == '\b')
				{
					if (this.mText.Length > 0)
					{
						this.mText = this.mText.Substring(0, this.mText.Length - 1);
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
					}
				}
				else if (c == '\r' || c == '\n')
				{
					if ((UICamera.current.submitKey0 == KeyCode.Return || UICamera.current.submitKey1 == KeyCode.Return) && (!this.label.multiLine || (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))))
					{
						UIInput.current = this;
						if (this.onSubmit != null)
						{
							this.onSubmit(this.mText);
						}
						if (this.eventReceiver == null)
						{
							this.eventReceiver = base.gameObject;
						}
						this.eventReceiver.SendMessage(this.functionName, this.mText, SendMessageOptions.DontRequireReceiver);
						UIInput.current = null;
						this.selected = false;
						return;
					}
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						if (c == '\n' || c == '\r')
						{
							if (this.label.multiLine)
							{
								this.mText += "\n";
							}
						}
						else
						{
							this.mText += c;
						}
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
					}
				}
				else if (c >= ' ')
				{
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						this.mText += c;
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
					}
				}
				i++;
			}
			this.UpdateLabel();
		}
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x0005376C File Offset: 0x0005196C
	private void UpdateLabel()
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.maxChars > 0 && this.mText.Length > this.maxChars)
		{
			this.mText = this.mText.Substring(0, this.maxChars);
		}
		if (this.label.font != null)
		{
			string text;
			if (this.isPassword && this.selected)
			{
				text = string.Empty;
				int i = 0;
				int length = this.mText.Length;
				while (i < length)
				{
					text += "*";
					i++;
				}
				text = text + Input.compositionString + this.caratChar;
			}
			else
			{
				text = ((!this.selected) ? this.mText : (this.mText + Input.compositionString + this.caratChar));
			}
			this.label.supportEncoding = false;
			if (this.label.multiLine)
			{
				text = this.label.font.WrapText(text, (float)this.label.lineWidth / this.label.cachedTransform.localScale.x, 0, false, UIFontBase.SymbolStyle.None);
			}
			else
			{
				string endOfLineThatFits = this.label.font.GetEndOfLineThatFits(text, (float)this.label.lineWidth / this.label.cachedTransform.localScale.x, false, UIFontBase.SymbolStyle.None);
				if (endOfLineThatFits != text)
				{
					text = endOfLineThatFits;
					Vector3 localPosition = this.label.cachedTransform.localPosition;
					localPosition.x = this.mPosition + (float)this.label.lineWidth;
					this.label.cachedTransform.localPosition = localPosition;
					if (this.mPivot == UIWidget.Pivot.Left)
					{
						this.label.pivot = UIWidget.Pivot.Right;
					}
					else if (this.mPivot == UIWidget.Pivot.TopLeft)
					{
						this.label.pivot = UIWidget.Pivot.TopRight;
					}
					else if (this.mPivot == UIWidget.Pivot.BottomLeft)
					{
						this.label.pivot = UIWidget.Pivot.BottomRight;
					}
				}
				else
				{
					this.RestoreLabel();
				}
			}
			this.label.text = text;
			this.label.showLastPasswordChar = this.selected;
		}
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x000539C0 File Offset: 0x00051BC0
	private void RestoreLabel()
	{
		if (this.label != null)
		{
			this.label.pivot = this.mPivot;
			Vector3 localPosition = this.label.cachedTransform.localPosition;
			localPosition.x = this.mPosition;
			this.label.cachedTransform.localPosition = localPosition;
		}
	}

	// Token: 0x04000B4B RID: 2891
	public static UIInput current;

	// Token: 0x04000B4C RID: 2892
	public UILabel label;

	// Token: 0x04000B4D RID: 2893
	public int maxChars;

	// Token: 0x04000B4E RID: 2894
	public string caratChar = "|";

	// Token: 0x04000B4F RID: 2895
	public UIInput.Validator validator;

	// Token: 0x04000B50 RID: 2896
	public UIInput.KeyboardType type;

	// Token: 0x04000B51 RID: 2897
	public bool isPassword;

	// Token: 0x04000B52 RID: 2898
	public bool autoCorrect;

	// Token: 0x04000B53 RID: 2899
	public bool useLabelTextAtStart;

	// Token: 0x04000B54 RID: 2900
	public Color activeColor = Color.white;

	// Token: 0x04000B55 RID: 2901
	public GameObject eventReceiver;

	// Token: 0x04000B56 RID: 2902
	public string functionName = "OnSubmit";

	// Token: 0x04000B57 RID: 2903
	public UIInput.OnSubmit onSubmit;

	// Token: 0x04000B58 RID: 2904
	public UIInput.OnKeyboardDisplay onKeyboardDisplay;

	// Token: 0x04000B59 RID: 2905
	private string mText = string.Empty;

	// Token: 0x04000B5A RID: 2906
	private string mDefaultText = string.Empty;

	// Token: 0x04000B5B RID: 2907
	private Color mDefaultColor = Color.white;

	// Token: 0x04000B5C RID: 2908
	private UIWidget.Pivot mPivot = UIWidget.Pivot.Left;

	// Token: 0x04000B5D RID: 2909
	private float mPosition;

	// Token: 0x04000B5E RID: 2910
	private TouchScreenKeyboard mKeyboard;

	// Token: 0x04000B5F RID: 2911
	private bool mDoInit = true;

	// Token: 0x02000265 RID: 613
	public enum KeyboardType
	{
		// Token: 0x04000B61 RID: 2913
		Default,
		// Token: 0x04000B62 RID: 2914
		ASCIICapable,
		// Token: 0x04000B63 RID: 2915
		NumbersAndPunctuation,
		// Token: 0x04000B64 RID: 2916
		URL,
		// Token: 0x04000B65 RID: 2917
		NumberPad,
		// Token: 0x04000B66 RID: 2918
		PhonePad,
		// Token: 0x04000B67 RID: 2919
		NamePhonePad,
		// Token: 0x04000B68 RID: 2920
		EmailAddress
	}

	// Token: 0x02000319 RID: 793
	// (Invoke) Token: 0x06001642 RID: 5698
	public delegate char Validator(string currentText, char nextChar);

	// Token: 0x0200031A RID: 794
	// (Invoke) Token: 0x06001646 RID: 5702
	public delegate void OnSubmit(string inputString);

	// Token: 0x0200031B RID: 795
	// (Invoke) Token: 0x0600164A RID: 5706
	public delegate void OnKeyboardDisplay(bool shown);
}
