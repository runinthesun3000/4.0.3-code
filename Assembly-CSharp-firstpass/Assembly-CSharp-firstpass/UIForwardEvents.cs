using System;
using UnityEngine;

// Token: 0x0200021A RID: 538
[AddComponentMenu("NGUI/Interaction/Forward Events")]
public class UIForwardEvents : MonoBehaviour
{
	// Token: 0x06000F9E RID: 3998 RVA: 0x000435DC File Offset: 0x000417DC
	private void OnHover(bool isOver)
	{
		if (this.onHover && this.target != null)
		{
			this.target.SendMessage("OnHover", isOver, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x00043614 File Offset: 0x00041814
	private void OnPress(bool pressed)
	{
		if (this.onPress && this.target != null)
		{
			this.target.SendMessage("OnPress", pressed, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x0004364C File Offset: 0x0004184C
	private void OnClick()
	{
		if (this.onClick && this.target != null)
		{
			this.target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x0004367C File Offset: 0x0004187C
	private void OnDoubleClick()
	{
		if (this.onDoubleClick && this.target != null)
		{
			this.target.SendMessage("OnDoubleClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x000436AC File Offset: 0x000418AC
	private void OnSelect(bool selected)
	{
		if (this.onSelect && this.target != null)
		{
			this.target.SendMessage("OnSelect", selected, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x000436E4 File Offset: 0x000418E4
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag && this.target != null)
		{
			this.target.SendMessage("OnDrag", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA4 RID: 4004 RVA: 0x0004371C File Offset: 0x0004191C
	private void OnDrop(GameObject go)
	{
		if (this.onDrop && this.target != null)
		{
			this.target.SendMessage("OnDrop", go, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x00043758 File Offset: 0x00041958
	private void OnInput(string text)
	{
		if (this.onInput && this.target != null)
		{
			this.target.SendMessage("OnInput", text, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x00043794 File Offset: 0x00041994
	private void OnSubmit()
	{
		if (this.onSubmit && this.target != null)
		{
			this.target.SendMessage("OnSubmit", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x000437C4 File Offset: 0x000419C4
	private void OnScroll(float delta)
	{
		if (this.onScroll && this.target != null)
		{
			this.target.SendMessage("OnScroll", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000944 RID: 2372
	public GameObject target;

	// Token: 0x04000945 RID: 2373
	public bool onHover;

	// Token: 0x04000946 RID: 2374
	public bool onPress;

	// Token: 0x04000947 RID: 2375
	public bool onClick;

	// Token: 0x04000948 RID: 2376
	public bool onDoubleClick;

	// Token: 0x04000949 RID: 2377
	public bool onSelect;

	// Token: 0x0400094A RID: 2378
	public bool onDrag;

	// Token: 0x0400094B RID: 2379
	public bool onDrop;

	// Token: 0x0400094C RID: 2380
	public bool onInput;

	// Token: 0x0400094D RID: 2381
	public bool onSubmit;

	// Token: 0x0400094E RID: 2382
	public bool onScroll;
}
