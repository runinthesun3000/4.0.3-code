using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200030D RID: 781
public class FadeRenderer : MonoBehaviour
{
	// Token: 0x060017A6 RID: 6054 RVA: 0x000A3298 File Offset: 0x000A1498
	public static FadeRenderer.FadeRendererColor Do(GameObject go, Color startValue, Color endValue, float duration, float delay)
	{
		if (FadeRenderer._fadeRendererGameObject == null)
		{
			FadeRenderer._fadeRendererGameObject = new GameObject("FadeRenderer");
			FadeRenderer._fadeRendererGameObject.AddComponent<FadeRenderer>();
		}
		FadeRenderer.FadeRendererColor fadeRendererColor = new FadeRenderer.FadeRendererColor();
		fadeRendererColor.go = go;
		fadeRendererColor.startValue = startValue;
		fadeRendererColor.currentValue = startValue;
		fadeRendererColor.endValue = endValue;
		fadeRendererColor.startTime = Time.time + delay;
		fadeRendererColor.endTime = fadeRendererColor.startTime + duration;
		FadeRenderer.animationList.Add(fadeRendererColor);
		return fadeRendererColor;
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x000A331C File Offset: 0x000A151C
	public static FadeRenderer.FadeRendererColor Do(GameObject go, Color startValue, Color endValue, float duration, float delay, bool useRealTime)
	{
		if (FadeRenderer._fadeRendererGameObject == null)
		{
			FadeRenderer._fadeRendererGameObject = new GameObject("FadeRenderer");
			FadeRenderer._fadeRendererGameObject.AddComponent<FadeRenderer>();
		}
		FadeRenderer.FadeRendererColor fadeRendererColor = new FadeRenderer.FadeRendererColor();
		fadeRendererColor.go = go;
		fadeRendererColor.startValue = startValue;
		fadeRendererColor.currentValue = startValue;
		fadeRendererColor.endValue = endValue;
		fadeRendererColor.startTime = Time.time + delay;
		fadeRendererColor.realStartTime = Time.realtimeSinceStartup + delay;
		fadeRendererColor.endTime = fadeRendererColor.startTime + duration;
		fadeRendererColor.realEndTime = fadeRendererColor.realStartTime + duration;
		fadeRendererColor.useRealTime = useRealTime;
		FadeRenderer.animationList.Add(fadeRendererColor);
		return fadeRendererColor;
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x000A33C4 File Offset: 0x000A15C4
	private void Update()
	{
		foreach (object obj in FadeRenderer.animationList)
		{
			FadeRenderer.FadeRendererColor fadeRendererColor = (FadeRenderer.FadeRendererColor)obj;
			if (fadeRendererColor != null)
			{
				if (fadeRendererColor.go == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.go.renderer == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.go.renderer.material == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.useRealTime)
				{
					if (Time.time > fadeRendererColor.endTime)
					{
						fadeRendererColor.currentValue = fadeRendererColor.endValue;
						FadeRenderer.UpdateRenderer(fadeRendererColor);
						FadeRenderer.animationList.Remove(fadeRendererColor);
						break;
					}
					if (Time.realtimeSinceStartup > fadeRendererColor.realStartTime)
					{
						float num = (Time.realtimeSinceStartup - fadeRendererColor.realStartTime) / (fadeRendererColor.realEndTime - fadeRendererColor.realStartTime);
						fadeRendererColor.currentValue = Color.Lerp(fadeRendererColor.startValue, fadeRendererColor.endValue, num);
						FadeRenderer.UpdateRenderer(fadeRendererColor);
					}
				}
				else
				{
					if (Time.time > fadeRendererColor.endTime)
					{
						fadeRendererColor.currentValue = fadeRendererColor.endValue;
						FadeRenderer.UpdateRenderer(fadeRendererColor);
						FadeRenderer.animationList.Remove(fadeRendererColor);
						break;
					}
					if (Time.time > fadeRendererColor.startTime)
					{
						float num2 = (Time.time - fadeRendererColor.startTime) / (fadeRendererColor.endTime - fadeRendererColor.startTime);
						fadeRendererColor.currentValue = Color.Lerp(fadeRendererColor.startValue, fadeRendererColor.endValue, num2);
						FadeRenderer.UpdateRenderer(fadeRendererColor);
					}
				}
			}
		}
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x000A35BC File Offset: 0x000A17BC
	private static void UpdateRenderer(FadeRenderer.FadeRendererColor theAnim)
	{
		if (theAnim.go.renderer.material.HasProperty("_Color"))
		{
			theAnim.go.renderer.material.SetColor("_Color", theAnim.currentValue);
		}
		else if (theAnim.go.renderer.material.HasProperty("_TintColor"))
		{
			theAnim.go.renderer.material.SetColor("_TintColor", theAnim.currentValue);
		}
		else if (theAnim.go.renderer.material.HasProperty("_MainColor"))
		{
			theAnim.go.renderer.material.SetColor("_MainColor", theAnim.currentValue);
		}
	}

	// Token: 0x04001843 RID: 6211
	public static ArrayList animationList = new ArrayList();

	// Token: 0x04001844 RID: 6212
	private static GameObject _fadeRendererGameObject;

	// Token: 0x0200030E RID: 782
	public class FadeRendererColor
	{
		// Token: 0x060017AB RID: 6059 RVA: 0x000A3698 File Offset: 0x000A1898
		public void End()
		{
			this.currentValue = this.endValue;
			FadeRenderer.UpdateRenderer(this);
			FadeRenderer.animationList.Remove(this);
		}

		// Token: 0x04001845 RID: 6213
		public GameObject go;

		// Token: 0x04001846 RID: 6214
		public Color startValue;

		// Token: 0x04001847 RID: 6215
		public Color currentValue;

		// Token: 0x04001848 RID: 6216
		public Color endValue;

		// Token: 0x04001849 RID: 6217
		public float startTime;

		// Token: 0x0400184A RID: 6218
		public float realStartTime;

		// Token: 0x0400184B RID: 6219
		public float currentTime;

		// Token: 0x0400184C RID: 6220
		public float endTime;

		// Token: 0x0400184D RID: 6221
		public float realEndTime;

		// Token: 0x0400184E RID: 6222
		public EZAnimation.EASING_TYPE easing;

		// Token: 0x0400184F RID: 6223
		public bool useRealTime;
	}
}
