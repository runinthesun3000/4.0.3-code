using System;
using EB;
using UnityEngine;

// Token: 0x02000202 RID: 514
[AddComponentMenu("NGUI/Interaction/Button Color")]
public class UIButtonColor : MonoBehaviour
{
	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06000F13 RID: 3859 RVA: 0x0003F9C8 File Offset: 0x0003DBC8
	// (set) Token: 0x06000F14 RID: 3860 RVA: 0x0003F9D0 File Offset: 0x0003DBD0
	public Color defaultColor
	{
		get
		{
			return this.mColor;
		}
		set
		{
			this.mColor = value;
		}
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x0003F9DC File Offset: 0x0003DBDC
	private void Start()
	{
		this.Init();
		this.mStarted = true;
		this.OnEnable();
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x0003F9F4 File Offset: 0x0003DBF4
	protected virtual void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x0003FA20 File Offset: 0x0003DC20
	private void OnDisable()
	{
		if (this.tweenTarget != null)
		{
			TweenColor component = this.tweenTarget.GetComponent<TweenColor>();
			if (component != null)
			{
				component.color = this.mColor;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x0003FA6C File Offset: 0x0003DC6C
	protected void Init()
	{
		if (this.tweenTarget == null)
		{
			this.tweenTarget = base.gameObject;
		}
		UIWidget component = this.tweenTarget.GetComponent<UIWidget>();
		if (component != null)
		{
			this.mColor = component.color;
		}
		else
		{
			Renderer renderer = this.tweenTarget.renderer;
			if (renderer != null)
			{
				this.mColor = renderer.material.color;
			}
			else
			{
				Light light = this.tweenTarget.light;
				if (light != null)
				{
					this.mColor = light.color;
				}
				else
				{
					global::EB.Debug.LogWarning(NGUITools.GetHierarchy(base.gameObject) + " has nothing for UIButtonColor to color", new object[] { this });
					base.enabled = false;
				}
			}
		}
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x0003FB44 File Offset: 0x0003DD44
	protected virtual void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			TweenColor.Begin(this.tweenTarget, this.duration, (!isPressed) ? ((!UICamera.IsHighlighted(base.gameObject)) ? this.mColor : this.hover) : this.pressed);
		}
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x0003FBA0 File Offset: 0x0003DDA0
	protected virtual void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			TweenColor.Begin(this.tweenTarget, this.duration, (!isOver) ? this.mColor : this.hover);
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x04000894 RID: 2196
	public GameObject tweenTarget;

	// Token: 0x04000895 RID: 2197
	public Color hover = new Color(0.6f, 1f, 0.2f, 1f);

	// Token: 0x04000896 RID: 2198
	public Color pressed = Color.grey;

	// Token: 0x04000897 RID: 2199
	public float duration = 0.2f;

	// Token: 0x04000898 RID: 2200
	protected Color mColor;

	// Token: 0x04000899 RID: 2201
	protected bool mStarted;

	// Token: 0x0400089A RID: 2202
	protected bool mHighlighted;
}
