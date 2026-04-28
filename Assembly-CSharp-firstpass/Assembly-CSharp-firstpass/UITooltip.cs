using System;
using UnityEngine;

// Token: 0x02000279 RID: 633
[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour
{
	// Token: 0x06001290 RID: 4752 RVA: 0x00059170 File Offset: 0x00057370
	private void Awake()
	{
		UITooltip.mInstance = this;
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x00059178 File Offset: 0x00057378
	private void OnDestroy()
	{
		UITooltip.mInstance = null;
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x00059180 File Offset: 0x00057380
	private void Start()
	{
		this.mTrans = base.transform;
		this.mWidgets = base.GetComponentsInChildren<UIWidget>();
		this.mPos = this.mTrans.localPosition;
		this.mSize = this.mTrans.localScale;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.SetAlpha(0f);
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x000591FC File Offset: 0x000573FC
	private void Update()
	{
		if (this.mCurrent != this.mTarget)
		{
			this.mCurrent = Mathf.Lerp(this.mCurrent, this.mTarget, Time.deltaTime * this.appearSpeed);
			if (Mathf.Abs(this.mCurrent - this.mTarget) < 0.001f)
			{
				this.mCurrent = this.mTarget;
			}
			this.SetAlpha(this.mCurrent * this.mCurrent);
			if (this.scalingTransitions)
			{
				Vector3 vector = this.mSize * 0.25f;
				vector.y = -vector.y;
				Vector3 vector2 = Vector3.one * (1.5f - this.mCurrent * 0.5f);
				Vector3 vector3 = Vector3.Lerp(this.mPos - vector, this.mPos, this.mCurrent);
				this.mTrans.localPosition = vector3;
				this.mTrans.localScale = vector2;
			}
		}
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x000592F8 File Offset: 0x000574F8
	private void SetAlpha(float val)
	{
		int i = 0;
		int num = this.mWidgets.Length;
		while (i < num)
		{
			UIWidget uiwidget = this.mWidgets[i];
			Color color = uiwidget.color;
			color.a = val;
			uiwidget.color = color;
			i++;
		}
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x00059340 File Offset: 0x00057540
	private void SetText(string tooltipText)
	{
		if (this.text != null && !string.IsNullOrEmpty(tooltipText))
		{
			this.mTarget = 1f;
			if (this.text != null)
			{
				this.text.text = tooltipText;
			}
			this.mPos = Input.mousePosition;
			if (this.background != null)
			{
				Transform transform = this.background.transform;
				Transform transform2 = this.text.transform;
				Vector3 localPosition = transform2.localPosition;
				Vector3 localScale = transform2.localScale;
				this.mSize = this.text.relativeSize;
				this.mSize.x = this.mSize.x * localScale.x;
				this.mSize.y = this.mSize.y * localScale.y;
				this.mSize.x = this.mSize.x + (this.background.border.x + this.background.border.z + (localPosition.x - this.background.border.x) * 2f);
				this.mSize.y = this.mSize.y + (this.background.border.y + this.background.border.w + (-localPosition.y - this.background.border.y) * 2f);
				this.mSize.z = 1f;
				transform.localScale = this.mSize;
			}
			if (this.uiCamera != null)
			{
				this.mPos.x = Mathf.Clamp01(this.mPos.x / (float)Screen.width);
				this.mPos.y = Mathf.Clamp01(this.mPos.y / (float)Screen.height);
				float num = this.uiCamera.orthographicSize / this.mTrans.parent.lossyScale.y;
				float num2 = (float)Screen.height * 0.5f / num;
				Vector2 vector = new Vector2(num2 * this.mSize.x / (float)Screen.width, num2 * this.mSize.y / (float)Screen.height);
				this.mPos.x = Mathf.Min(this.mPos.x, 1f - vector.x);
				this.mPos.y = Mathf.Max(this.mPos.y, vector.y);
				this.mTrans.position = this.uiCamera.ViewportToWorldPoint(this.mPos);
				this.mPos = this.mTrans.localPosition;
				this.mPos.x = Mathf.Round(this.mPos.x);
				this.mPos.y = Mathf.Round(this.mPos.y);
				this.mTrans.localPosition = this.mPos;
			}
			else
			{
				if (this.mPos.x + this.mSize.x > (float)Screen.width)
				{
					this.mPos.x = (float)Screen.width - this.mSize.x;
				}
				if (this.mPos.y - this.mSize.y < 0f)
				{
					this.mPos.y = this.mSize.y;
				}
				this.mPos.x = this.mPos.x - (float)Screen.width * 0.5f;
				this.mPos.y = this.mPos.y - (float)Screen.height * 0.5f;
			}
		}
		else
		{
			this.mTarget = 0f;
		}
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x00059738 File Offset: 0x00057938
	public static void ShowText(string tooltipText)
	{
		if (UITooltip.mInstance != null)
		{
			UITooltip.mInstance.SetText(tooltipText);
		}
	}

	// Token: 0x04000BF6 RID: 3062
	private static UITooltip mInstance;

	// Token: 0x04000BF7 RID: 3063
	public Camera uiCamera;

	// Token: 0x04000BF8 RID: 3064
	public UILabel text;

	// Token: 0x04000BF9 RID: 3065
	public UISlicedSprite background;

	// Token: 0x04000BFA RID: 3066
	public float appearSpeed = 10f;

	// Token: 0x04000BFB RID: 3067
	public bool scalingTransitions = true;

	// Token: 0x04000BFC RID: 3068
	private Transform mTrans;

	// Token: 0x04000BFD RID: 3069
	private float mTarget;

	// Token: 0x04000BFE RID: 3070
	private float mCurrent;

	// Token: 0x04000BFF RID: 3071
	private Vector3 mPos;

	// Token: 0x04000C00 RID: 3072
	private Vector3 mSize;

	// Token: 0x04000C01 RID: 3073
	private UIWidget[] mWidgets;
}
