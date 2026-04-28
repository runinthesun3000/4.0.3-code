using System;
using UnityEngine;

// Token: 0x0200023E RID: 574
[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	// Token: 0x060010B8 RID: 4280 RVA: 0x0004AD68 File Offset: 0x00048F68
	private void OnSubmit()
	{
		if (this.onSubmit != null)
		{
			this.onSubmit(base.gameObject);
		}
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0004AD88 File Offset: 0x00048F88
	private void OnClick()
	{
		if (this.onClick != null)
		{
			this.onClick(base.gameObject);
		}
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x0004ADA8 File Offset: 0x00048FA8
	private void OnDoubleClick()
	{
		if (this.onDoubleClick != null)
		{
			this.onDoubleClick(base.gameObject);
		}
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x0004ADC8 File Offset: 0x00048FC8
	private void OnHover(bool isOver)
	{
		if (this.onHover != null)
		{
			this.onHover(base.gameObject, isOver);
		}
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x0004ADE8 File Offset: 0x00048FE8
	private void OnPress(bool isPressed)
	{
		if (this.onPress != null)
		{
			this.onPress(base.gameObject, isPressed);
		}
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x0004AE08 File Offset: 0x00049008
	private void OnSelect(bool selected)
	{
		if (this.onSelect != null)
		{
			this.onSelect(base.gameObject, selected);
		}
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x0004AE28 File Offset: 0x00049028
	private void OnScroll(float delta)
	{
		if (this.onScroll != null)
		{
			this.onScroll(base.gameObject, delta);
		}
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x0004AE48 File Offset: 0x00049048
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag != null)
		{
			this.onDrag(base.gameObject, delta);
		}
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x0004AE68 File Offset: 0x00049068
	private void OnDrop(GameObject go)
	{
		if (this.onDrop != null)
		{
			this.onDrop(base.gameObject, go);
		}
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x0004AE88 File Offset: 0x00049088
	private void OnInput(string text)
	{
		if (this.onInput != null)
		{
			this.onInput(base.gameObject, text);
		}
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x0004AEA8 File Offset: 0x000490A8
	private void OnKey(KeyCode key)
	{
		if (this.onKey != null)
		{
			this.onKey(base.gameObject, key);
		}
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x0004AEC8 File Offset: 0x000490C8
	public static UIEventListener Get(GameObject go)
	{
		UIEventListener uieventListener = go.GetComponent<UIEventListener>();
		if (uieventListener == null)
		{
			uieventListener = go.AddComponent<UIEventListener>();
		}
		return uieventListener;
	}

	// Token: 0x04000A33 RID: 2611
	public object parameter;

	// Token: 0x04000A34 RID: 2612
	public UIEventListener.VoidDelegate onSubmit;

	// Token: 0x04000A35 RID: 2613
	public UIEventListener.VoidDelegate onClick;

	// Token: 0x04000A36 RID: 2614
	public UIEventListener.VoidDelegate onDoubleClick;

	// Token: 0x04000A37 RID: 2615
	public UIEventListener.BoolDelegate onHover;

	// Token: 0x04000A38 RID: 2616
	public UIEventListener.BoolDelegate onPress;

	// Token: 0x04000A39 RID: 2617
	public UIEventListener.BoolDelegate onSelect;

	// Token: 0x04000A3A RID: 2618
	public UIEventListener.FloatDelegate onScroll;

	// Token: 0x04000A3B RID: 2619
	public UIEventListener.VectorDelegate onDrag;

	// Token: 0x04000A3C RID: 2620
	public UIEventListener.ObjectDelegate onDrop;

	// Token: 0x04000A3D RID: 2621
	public UIEventListener.StringDelegate onInput;

	// Token: 0x04000A3E RID: 2622
	public UIEventListener.KeyCodeDelegate onKey;

	// Token: 0x0200030F RID: 783
	// (Invoke) Token: 0x0600161A RID: 5658
	public delegate void VoidDelegate(GameObject go);

	// Token: 0x02000310 RID: 784
	// (Invoke) Token: 0x0600161E RID: 5662
	public delegate void BoolDelegate(GameObject go, bool state);

	// Token: 0x02000311 RID: 785
	// (Invoke) Token: 0x06001622 RID: 5666
	public delegate void FloatDelegate(GameObject go, float delta);

	// Token: 0x02000312 RID: 786
	// (Invoke) Token: 0x06001626 RID: 5670
	public delegate void VectorDelegate(GameObject go, Vector2 delta);

	// Token: 0x02000313 RID: 787
	// (Invoke) Token: 0x0600162A RID: 5674
	public delegate void StringDelegate(GameObject go, string text);

	// Token: 0x02000314 RID: 788
	// (Invoke) Token: 0x0600162E RID: 5678
	public delegate void ObjectDelegate(GameObject go, GameObject draggedObject);

	// Token: 0x02000315 RID: 789
	// (Invoke) Token: 0x06001632 RID: 5682
	public delegate void KeyCodeDelegate(GameObject go, KeyCode key);
}
