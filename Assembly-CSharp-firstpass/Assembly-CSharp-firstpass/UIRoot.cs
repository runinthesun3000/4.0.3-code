using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200026D RID: 621
[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour
{
	// Token: 0x170002BE RID: 702
	// (get) Token: 0x0600123D RID: 4669 RVA: 0x00056600 File Offset: 0x00054800
	public static List<UIRoot> list
	{
		get
		{
			return UIRoot.mRoots;
		}
	}

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x0600123E RID: 4670 RVA: 0x00056608 File Offset: 0x00054808
	public int activeHeight
	{
		get
		{
			int num = Mathf.Max(2, Screen.height);
			if (this.scalingStyle == UIRoot.Scaling.FixedSize)
			{
				return this.manualHeight;
			}
			if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
			{
				return this.manualHeight;
			}
			if (num < this.minimumHeight)
			{
				return this.minimumHeight;
			}
			if (num > this.maximumHeight)
			{
				return this.maximumHeight;
			}
			return num;
		}
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x0600123F RID: 4671 RVA: 0x00056670 File Offset: 0x00054870
	public float pixelSizeAdjustment
	{
		get
		{
			return this.GetPixelSizeAdjustment(Screen.height);
		}
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x00056680 File Offset: 0x00054880
	public static float GetPixelSizeAdjustment(GameObject go)
	{
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(go);
		return (!(uiroot != null)) ? 1f : uiroot.pixelSizeAdjustment;
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x000566B0 File Offset: 0x000548B0
	public float GetPixelSizeAdjustment(int height)
	{
		height = Mathf.Max(2, height);
		if (this.scalingStyle == UIRoot.Scaling.FixedSize)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (height < this.minimumHeight)
		{
			return (float)this.minimumHeight / (float)height;
		}
		if (height > this.maximumHeight)
		{
			return (float)this.maximumHeight / (float)height;
		}
		return 1f;
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x00056728 File Offset: 0x00054928
	private void Awake()
	{
		this.mTrans = base.transform;
		UIRoot.mRoots.Add(this);
		if (this.automatic)
		{
			this.scalingStyle = UIRoot.Scaling.PixelPerfect;
			this.automatic = false;
		}
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00056768 File Offset: 0x00054968
	private void OnDestroy()
	{
		UIRoot.mRoots.Remove(this);
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x00056778 File Offset: 0x00054978
	private void Start()
	{
		UIOrthoCamera componentInChildren = base.GetComponentInChildren<UIOrthoCamera>();
		if (componentInChildren != null)
		{
			global::EB.Debug.LogWarning("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", new object[] { componentInChildren });
			Camera component = componentInChildren.gameObject.GetComponent<Camera>();
			componentInChildren.enabled = false;
			if (component != null)
			{
				component.orthographicSize = 1f;
			}
		}
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x000567D8 File Offset: 0x000549D8
	private void Update()
	{
		if (this.mTrans != null)
		{
			float num = (float)this.activeHeight;
			if (num > 0f)
			{
				float num2 = 2f / num;
				Vector3 localScale = this.mTrans.localScale;
				if (Mathf.Abs(localScale.x - num2) > 1.401298E-45f || Mathf.Abs(localScale.y - num2) > 1.401298E-45f || Mathf.Abs(localScale.z - num2) > 1.401298E-45f)
				{
					this.mTrans.localScale = new Vector3(num2, num2, num2);
				}
			}
		}
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00056878 File Offset: 0x00054A78
	public static void Broadcast(string funcName)
	{
		int i = 0;
		int count = UIRoot.mRoots.Count;
		while (i < count)
		{
			UIRoot uiroot = UIRoot.mRoots[i];
			if (uiroot != null)
			{
				uiroot.BroadcastMessage(funcName, SendMessageOptions.DontRequireReceiver);
			}
			i++;
		}
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x000568C4 File Offset: 0x00054AC4
	public static void Broadcast(string funcName, object param)
	{
		if (param == null)
		{
			global::EB.Debug.LogError("SendMessage is bugged when you try to pass 'null' in the parameter field. It behaves as if no parameter was specified.", new object[0]);
		}
		else
		{
			int i = 0;
			int count = UIRoot.mRoots.Count;
			while (i < count)
			{
				UIRoot uiroot = UIRoot.mRoots[i];
				if (uiroot != null)
				{
					uiroot.BroadcastMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
				}
				i++;
			}
		}
	}

	// Token: 0x04000BB4 RID: 2996
	private static List<UIRoot> mRoots = new List<UIRoot>();

	// Token: 0x04000BB5 RID: 2997
	public UIRoot.Scaling scalingStyle = UIRoot.Scaling.FixedSize;

	// Token: 0x04000BB6 RID: 2998
	[HideInInspector]
	public bool automatic;

	// Token: 0x04000BB7 RID: 2999
	public int manualHeight = 720;

	// Token: 0x04000BB8 RID: 3000
	public int minimumHeight = 320;

	// Token: 0x04000BB9 RID: 3001
	public int maximumHeight = 1536;

	// Token: 0x04000BBA RID: 3002
	private Transform mTrans;

	// Token: 0x0200026E RID: 622
	public enum Scaling
	{
		// Token: 0x04000BBC RID: 3004
		PixelPerfect,
		// Token: 0x04000BBD RID: 3005
		FixedSize,
		// Token: 0x04000BBE RID: 3006
		FixedSizeOnMobiles
	}
}
