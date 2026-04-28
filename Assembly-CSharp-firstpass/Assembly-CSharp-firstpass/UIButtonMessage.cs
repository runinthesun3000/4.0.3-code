using System;
using UnityEngine;

// Token: 0x02000205 RID: 517
[AddComponentMenu("NGUI/Interaction/Button Message")]
public class UIButtonMessage : MonoBehaviour
{
	// Token: 0x06000F22 RID: 3874 RVA: 0x0003FF1C File Offset: 0x0003E11C
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x06000F23 RID: 3875 RVA: 0x0003FF28 File Offset: 0x0003E128
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x0003FF54 File Offset: 0x0003E154
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if ((isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOut))
			{
				this.Send();
			}
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x06000F25 RID: 3877 RVA: 0x0003FFA0 File Offset: 0x0003E1A0
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonMessage.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonMessage.Trigger.OnRelease)))
		{
			this.Send();
		}
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x0003FFD8 File Offset: 0x0003E1D8
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnClick)
		{
			this.Send();
		}
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x0003FFF8 File Offset: 0x0003E1F8
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnDoubleClick)
		{
			this.Send();
		}
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x00040018 File Offset: 0x0003E218
	private void Send()
	{
		if (string.IsNullOrEmpty(this.functionName))
		{
			return;
		}
		if (this.target == null)
		{
			this.target = base.gameObject;
		}
		if (this.includeChildren)
		{
			Transform[] componentsInChildren = this.target.GetComponentsInChildren<Transform>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				Transform transform = componentsInChildren[i];
				transform.gameObject.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
				i++;
			}
		}
		else
		{
			this.target.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x040008A2 RID: 2210
	public GameObject target;

	// Token: 0x040008A3 RID: 2211
	public string functionName;

	// Token: 0x040008A4 RID: 2212
	public UIButtonMessage.Trigger trigger;

	// Token: 0x040008A5 RID: 2213
	public bool includeChildren;

	// Token: 0x040008A6 RID: 2214
	private bool mStarted;

	// Token: 0x040008A7 RID: 2215
	private bool mHighlighted;

	// Token: 0x02000206 RID: 518
	public enum Trigger
	{
		// Token: 0x040008A9 RID: 2217
		OnClick,
		// Token: 0x040008AA RID: 2218
		OnMouseOver,
		// Token: 0x040008AB RID: 2219
		OnMouseOut,
		// Token: 0x040008AC RID: 2220
		OnPress,
		// Token: 0x040008AD RID: 2221
		OnRelease,
		// Token: 0x040008AE RID: 2222
		OnDoubleClick
	}
}
