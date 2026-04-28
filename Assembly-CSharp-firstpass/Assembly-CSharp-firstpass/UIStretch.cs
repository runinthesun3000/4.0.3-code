using System;
using UnityEngine;

// Token: 0x02000272 RID: 626
[AddComponentMenu("NGUI/UI/Stretch")]
[ExecuteInEditMode]
public class UIStretch : MonoBehaviour
{
	// Token: 0x06001270 RID: 4720 RVA: 0x00057F8C File Offset: 0x0005618C
	private void Awake()
	{
		this.mAnim = base.animation;
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x00057F9C File Offset: 0x0005619C
	private void Start()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x00057FE4 File Offset: 0x000561E4
	private void Update()
	{
		if (this.mAnim != null && this.mAnim.isPlaying)
		{
			return;
		}
		if (this.style != UIStretch.Style.None)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			Rect rect = default(Rect);
			if (this.panelContainer != null)
			{
				if (this.panelContainer.clipping == UIDrawCall.Clipping.None)
				{
					rect.xMin = (float)(-(float)Screen.width) * 0.5f;
					rect.yMin = (float)(-(float)Screen.height) * 0.5f;
					rect.xMax = -rect.xMin;
					rect.yMax = -rect.yMin;
				}
				else
				{
					Vector4 clipRange = this.panelContainer.clipRange;
					rect.x = clipRange.x - clipRange.z * 0.5f;
					rect.y = clipRange.y - clipRange.w * 0.5f;
					rect.width = clipRange.z;
					rect.height = clipRange.w;
				}
			}
			else if (this.widgetContainer != null)
			{
				Transform cachedTransform = this.widgetContainer.cachedTransform;
				Vector3 localScale = cachedTransform.localScale;
				Vector3 localPosition = cachedTransform.localPosition;
				Vector3 vector = this.widgetContainer.relativeSize;
				Vector3 vector2 = this.widgetContainer.pivotOffset;
				vector2.y -= 1f;
				vector2.x *= this.widgetContainer.relativeSize.x * localScale.x;
				vector2.y *= this.widgetContainer.relativeSize.y * localScale.y;
				rect.x = localPosition.x + vector2.x;
				rect.y = localPosition.y + vector2.y;
				rect.width = vector.x * localScale.x;
				rect.height = vector.y * localScale.y;
			}
			else
			{
				if (!(this.uiCamera != null))
				{
					return;
				}
				rect = this.uiCamera.pixelRect;
			}
			float num = rect.width;
			float num2 = rect.height;
			float num3 = ((!(this.mRoot != null)) ? 1f : this.mRoot.pixelSizeAdjustment);
			if (num3 != 1f && num2 > 1f)
			{
				float num4 = (float)this.mRoot.activeHeight / num2;
				num *= num4;
				num2 *= num4;
			}
			Vector3 localScale2 = this.mTrans.localScale;
			if (this.style == UIStretch.Style.BasedOnHeight)
			{
				localScale2.x = this.relativeSize.x * num2;
				localScale2.y = this.relativeSize.y * num2;
			}
			else
			{
				if (this.style == UIStretch.Style.Both || this.style == UIStretch.Style.Horizontal)
				{
					localScale2.x = this.relativeSize.x * num;
				}
				if (this.style == UIStretch.Style.Both || this.style == UIStretch.Style.Vertical)
				{
					localScale2.y = this.relativeSize.y * num2;
				}
			}
			if (this.mTrans.localScale != localScale2)
			{
				this.mTrans.localScale = localScale2;
			}
		}
	}

	// Token: 0x04000BD2 RID: 3026
	public Camera uiCamera;

	// Token: 0x04000BD3 RID: 3027
	public UIWidget widgetContainer;

	// Token: 0x04000BD4 RID: 3028
	public UIPanel panelContainer;

	// Token: 0x04000BD5 RID: 3029
	public UIStretch.Style style;

	// Token: 0x04000BD6 RID: 3030
	public Vector2 relativeSize = Vector2.one;

	// Token: 0x04000BD7 RID: 3031
	private Transform mTrans;

	// Token: 0x04000BD8 RID: 3032
	private UIRoot mRoot;

	// Token: 0x04000BD9 RID: 3033
	private Animation mAnim;

	// Token: 0x02000273 RID: 627
	public enum Style
	{
		// Token: 0x04000BDB RID: 3035
		None,
		// Token: 0x04000BDC RID: 3036
		Horizontal,
		// Token: 0x04000BDD RID: 3037
		Vertical,
		// Token: 0x04000BDE RID: 3038
		Both,
		// Token: 0x04000BDF RID: 3039
		BasedOnHeight
	}
}
