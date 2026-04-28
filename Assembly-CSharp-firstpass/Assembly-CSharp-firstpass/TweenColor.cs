using System;
using UnityEngine;

// Token: 0x0200024A RID: 586
[AddComponentMenu("NGUI/Tween/Color")]
public class TweenColor : UITweener
{
	// Token: 0x1700026E RID: 622
	// (get) Token: 0x0600111B RID: 4379 RVA: 0x0004C84C File Offset: 0x0004AA4C
	// (set) Token: 0x0600111C RID: 4380 RVA: 0x0004C8B8 File Offset: 0x0004AAB8
	public Color color
	{
		get
		{
			if (this.mWidget != null)
			{
				return this.mWidget.color;
			}
			if (this.mLight != null)
			{
				return this.mLight.color;
			}
			if (this.mMat != null)
			{
				return this.mMat.color;
			}
			return Color.black;
		}
		set
		{
			if (this.mWidget != null)
			{
				this.mWidget.color = value;
			}
			if (this.mMat != null)
			{
				this.mMat.color = value;
			}
			if (this.mLight != null)
			{
				this.mLight.color = value;
				this.mLight.enabled = value.r + value.g + value.b > 0.01f;
			}
		}
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x0004C948 File Offset: 0x0004AB48
	private void Awake()
	{
		this.mWidget = base.GetComponentInChildren<UIWidget>();
		Renderer renderer = base.renderer;
		if (renderer != null)
		{
			this.mMat = renderer.material;
		}
		this.mLight = base.light;
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x0004C98C File Offset: 0x0004AB8C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.color = Color.Lerp(this.from, this.to, factor);
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x0004C9A8 File Offset: 0x0004ABA8
	public static TweenColor Begin(GameObject go, float duration, Color color)
	{
		TweenColor tweenColor = UITweener.Begin<TweenColor>(go, duration);
		tweenColor.from = tweenColor.color;
		tweenColor.to = color;
		if (duration <= 0f)
		{
			tweenColor.Sample(1f, true);
			tweenColor.enabled = false;
		}
		return tweenColor;
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x0004C9F0 File Offset: 0x0004ABF0
	public static void End(GameObject go)
	{
		TweenColor component = go.GetComponent<TweenColor>();
		if (component != null)
		{
			component.color = component.to;
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x04000A89 RID: 2697
	public Color from = Color.white;

	// Token: 0x04000A8A RID: 2698
	public Color to = Color.white;

	// Token: 0x04000A8B RID: 2699
	private Transform mTrans;

	// Token: 0x04000A8C RID: 2700
	private UIWidget mWidget;

	// Token: 0x04000A8D RID: 2701
	private Material mMat;

	// Token: 0x04000A8E RID: 2702
	private Light mLight;
}
