using System;
using AnimationOrTween;
using UnityEngine;

// Token: 0x0200020F RID: 527
[AddComponentMenu("NGUI/Interaction/Checkbox")]
public class UICheckbox : MonoBehaviour
{
	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000F5D RID: 3933 RVA: 0x000411A4 File Offset: 0x0003F3A4
	// (set) Token: 0x06000F5E RID: 3934 RVA: 0x000411AC File Offset: 0x0003F3AC
	public bool isChecked
	{
		get
		{
			return this.mChecked;
		}
		set
		{
			if (this.radioButtonRoot == null || value || this.optionCanBeNone || !this.mStarted)
			{
				this.Set(value);
			}
		}
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x000411F0 File Offset: 0x0003F3F0
	private void Awake()
	{
		this.mTrans = base.transform;
		if (this.checkSprite != null)
		{
			this.checkSprite.alpha = ((!this.startsChecked) ? 0f : 1f);
		}
		if (this.option)
		{
			this.option = false;
			if (this.radioButtonRoot == null)
			{
				this.radioButtonRoot = this.mTrans.parent;
			}
		}
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x00041274 File Offset: 0x0003F474
	private void Start()
	{
		if (this.eventReceiver == null)
		{
			this.eventReceiver = base.gameObject;
		}
		this.mChecked = !this.startsChecked;
		this.mStarted = true;
		this.Set(this.startsChecked);
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x000412C0 File Offset: 0x0003F4C0
	private void OnClick()
	{
		if (base.enabled)
		{
			this.isChecked = !this.isChecked;
		}
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x000412DC File Offset: 0x0003F4DC
	private void Set(bool state)
	{
		if (!this.mStarted)
		{
			this.mChecked = state;
			this.startsChecked = state;
			if (this.checkSprite != null)
			{
				this.checkSprite.alpha = ((!state) ? 0f : 1f);
			}
		}
		else if (this.mChecked != state)
		{
			if (this.radioButtonRoot != null && state)
			{
				UICheckbox[] componentsInChildren = this.radioButtonRoot.GetComponentsInChildren<UICheckbox>(true);
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UICheckbox uicheckbox = componentsInChildren[i];
					if (uicheckbox != this && uicheckbox.radioButtonRoot == this.radioButtonRoot)
					{
						uicheckbox.Set(false);
					}
					i++;
				}
			}
			this.mChecked = state;
			if (this.checkSprite != null)
			{
				TweenAlpha.Begin(this.checkSprite.gameObject, 0.15f, (!this.mChecked) ? 0f : 1f);
			}
			UICheckbox.current = this;
			if (this.onStateChange != null)
			{
				this.onStateChange(this.mChecked);
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
			{
				this.eventReceiver.SendMessage(this.functionName, this.mChecked, SendMessageOptions.DontRequireReceiver);
			}
			UICheckbox.current = null;
			if (this.checkAnimation != null)
			{
				ActiveAnimation.Play(this.checkAnimation, (!state) ? Direction.Reverse : Direction.Forward);
			}
		}
	}

	// Token: 0x040008EC RID: 2284
	public static UICheckbox current;

	// Token: 0x040008ED RID: 2285
	public UISprite checkSprite;

	// Token: 0x040008EE RID: 2286
	public Animation checkAnimation;

	// Token: 0x040008EF RID: 2287
	public bool startsChecked = true;

	// Token: 0x040008F0 RID: 2288
	public Transform radioButtonRoot;

	// Token: 0x040008F1 RID: 2289
	public bool optionCanBeNone;

	// Token: 0x040008F2 RID: 2290
	public GameObject eventReceiver;

	// Token: 0x040008F3 RID: 2291
	public string functionName = "OnActivate";

	// Token: 0x040008F4 RID: 2292
	public UICheckbox.OnStateChange onStateChange;

	// Token: 0x040008F5 RID: 2293
	[HideInInspector]
	[SerializeField]
	private bool option;

	// Token: 0x040008F6 RID: 2294
	private bool mChecked = true;

	// Token: 0x040008F7 RID: 2295
	private bool mStarted;

	// Token: 0x040008F8 RID: 2296
	private Transform mTrans;

	// Token: 0x02000306 RID: 774
	// (Invoke) Token: 0x060015F6 RID: 5622
	public delegate void OnStateChange(bool state);
}
