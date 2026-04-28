using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class EZAnimator : MonoBehaviour
{
	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000070 RID: 112 RVA: 0x00003A6C File Offset: 0x00001C6C
	public static EZAnimator instance
	{
		get
		{
			if (EZAnimator.s_Instance == null)
			{
				GameObject gameObject = new GameObject("EZAnimator");
				EZAnimator.s_Instance = (EZAnimator)gameObject.AddComponent(typeof(EZAnimator));
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return EZAnimator.s_Instance;
		}
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00003ABC File Offset: 0x00001CBC
	public static bool Exists()
	{
		return EZAnimator.s_Instance != null;
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00003ACC File Offset: 0x00001CCC
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00003AD4 File Offset: 0x00001CD4
	private void OnLevelWasLoaded(int level)
	{
		if (EZAnimator.animations == null)
		{
			return;
		}
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00003AE4 File Offset: 0x00001CE4
	protected static IEnumerator AnimPump(bool isRT)
	{
		float startTime = global::UnityEngine.Time.realtimeSinceStartup;
		EZLinkedListIterator<EZAnimation> i = EZAnimator.animations.Begin();
		EZAnimator.pumpIsDone = false;
		while (EZAnimator.pumpIsRunning)
		{
			float elapsed = global::UnityEngine.Time.deltaTime;
			i.Begin(EZAnimator.animations);
			while (!i.Done)
			{
				if (i.Current.GetType() == typeof(AnimateScale))
				{
					AnimateScale animScale = (AnimateScale)i.Current;
					if (animScale.isRT)
					{
						if (global::UnityEngine.Time.timeScale > 0f)
						{
							elapsed = global::UnityEngine.Time.deltaTime / global::UnityEngine.Time.timeScale;
						}
						else
						{
							elapsed = 0f;
						}
					}
				}
				else if (i.Current.GetType() == typeof(AnimatePosition))
				{
					AnimatePosition animPos = (AnimatePosition)i.Current;
					if (animPos.isRT)
					{
						if (global::UnityEngine.Time.timeScale > 0f)
						{
							elapsed = global::UnityEngine.Time.deltaTime / global::UnityEngine.Time.timeScale;
						}
						else
						{
							elapsed = 0f;
						}
					}
				}
				if (!i.Current.Step(elapsed))
				{
					EZAnimation anim = i.Current;
					EZAnimator.animations.Remove(anim);
					EZAnimator.ReturnAnimToPool(anim);
				}
				i.NextNoRemove();
			}
			yield return null;
		}
		EZAnimator.pumpIsDone = true;
		yield break;
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00003AF8 File Offset: 0x00001CF8
	public void StartAnimationPump()
	{
		if (!EZAnimator.pumpIsRunning)
		{
			EZAnimator.pumpIsRunning = true;
			base.StartCoroutine(this.PumpStarter());
		}
	}

	// Token: 0x06000076 RID: 118 RVA: 0x00003B18 File Offset: 0x00001D18
	public void StartAnimationPump(bool isRT)
	{
		if (!EZAnimator.pumpIsRunning)
		{
			global::EB.Debug.Log("PUMP NOT RUNNING, RT = " + isRT, new object[0]);
			EZAnimator.pumpIsRunning = true;
			base.StartCoroutine(this.PumpStarter(isRT));
		}
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00003B54 File Offset: 0x00001D54
	protected IEnumerator PumpStarter()
	{
		while (!EZAnimator.pumpIsDone)
		{
			yield return null;
		}
		base.StartCoroutine(EZAnimator.AnimPump(false));
		yield break;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00003B70 File Offset: 0x00001D70
	protected IEnumerator PumpStarter(bool isRT)
	{
		while (!EZAnimator.pumpIsDone)
		{
			yield return null;
		}
		global::EB.Debug.Log("STARTING ANIM PUMP, RT = " + isRT, new object[0]);
		base.StartCoroutine(EZAnimator.AnimPump(isRT));
		yield break;
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00003B9C File Offset: 0x00001D9C
	public static void StopAnimationPump()
	{
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00003BA0 File Offset: 0x00001DA0
	protected EZAnimation CreateNewAnimation(EZAnimation.ANIM_TYPE type)
	{
		switch (type)
		{
		case EZAnimation.ANIM_TYPE.AnimClip:
			return new RunAnimClip();
		case EZAnimation.ANIM_TYPE.Translate:
			return new AnimatePosition();
		case EZAnimation.ANIM_TYPE.PunchPosition:
			return new PunchPosition();
		case EZAnimation.ANIM_TYPE.Crash:
			return new Crash();
		case EZAnimation.ANIM_TYPE.SmoothCrash:
			return new SmoothCrash();
		case EZAnimation.ANIM_TYPE.Shake:
			return new Shake();
		case EZAnimation.ANIM_TYPE.Scale:
			return new AnimateScale();
		case EZAnimation.ANIM_TYPE.PunchScale:
			return new PunchScale();
		case EZAnimation.ANIM_TYPE.Rotate:
			return new AnimateRotation();
		case EZAnimation.ANIM_TYPE.PunchRotation:
			return new PunchRotation();
		case EZAnimation.ANIM_TYPE.ShakeRotation:
			return new ShakeRotation();
		case EZAnimation.ANIM_TYPE.CrashRotation:
			return new CrashRotation();
		case EZAnimation.ANIM_TYPE.FadeAudio:
			return new FadeAudio();
		case EZAnimation.ANIM_TYPE.TuneAudio:
			return new TuneAudio();
		}
		return null;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00003C54 File Offset: 0x00001E54
	public EZAnimation GetAnimation(EZAnimation.ANIM_TYPE type)
	{
		EZLinkedList<EZAnimation> ezlinkedList;
		if (EZAnimator.freeAnimPool.TryGetValue(type, out ezlinkedList) && !ezlinkedList.Empty)
		{
			EZAnimation head = ezlinkedList.Head;
			ezlinkedList.Remove(head);
			return head;
		}
		return this.CreateNewAnimation(type);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00003C98 File Offset: 0x00001E98
	protected static void ReturnAnimToPool(EZAnimation anim)
	{
		anim.Clear();
		EZLinkedList<EZAnimation> ezlinkedList;
		if (!EZAnimator.freeAnimPool.TryGetValue(anim.type, out ezlinkedList))
		{
			ezlinkedList = new EZLinkedList<EZAnimation>();
			EZAnimator.freeAnimPool.Add(anim.type, ezlinkedList);
		}
		ezlinkedList.Add(anim);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00003CE0 File Offset: 0x00001EE0
	public void AddAnimation(EZAnimation a)
	{
		if (!a.running)
		{
			EZAnimator.animations.Add(a);
			a.running = true;
		}
		this.StartAnimationPump();
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00003D08 File Offset: 0x00001F08
	public void AddAnimation(EZAnimation a, bool isRT)
	{
		if (!a.running)
		{
			EZAnimator.animations.Add(a);
			a.running = true;
		}
		this.StartAnimationPump(isRT);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00003D3C File Offset: 0x00001F3C
	public void AddTransition(EZTransition t)
	{
		if (t.animationTypes == null)
		{
			return;
		}
		for (int i = 0; i < t.animationTypes.Length; i++)
		{
			EZAnimation.ANIM_TYPE anim_TYPE = t.animationTypes[i];
			if (anim_TYPE == EZAnimation.ANIM_TYPE.FadeSprite || anim_TYPE == EZAnimation.ANIM_TYPE.FadeText || anim_TYPE == EZAnimation.ANIM_TYPE.FadeMaterial || anim_TYPE == EZAnimation.ANIM_TYPE.AnimClip)
			{
				EZLinkedList<EZLinkedListNode<GameObject>> subSubjects = t.SubSubjects;
				if (subSubjects.Rewind())
				{
					do
					{
						EZAnimation ezanimation = this.GetAnimation(anim_TYPE);
						t.animParams[i].transition = t;
						if (!ezanimation.Start(subSubjects.Current.val, t.animParams[i]))
						{
							EZAnimator.ReturnAnimToPool(ezanimation);
						}
						else if (ezanimation.running)
						{
							EZLinkedListNode<EZAnimation> ezlinkedListNode = t.AddRunningAnim();
							ezlinkedListNode.val = ezanimation;
							ezanimation.Data = ezlinkedListNode;
						}
					}
					while (subSubjects.MoveNext());
				}
			}
			if (!(t.MainSubject == null))
			{
				EZAnimation ezanimation = this.GetAnimation(anim_TYPE);
				t.animParams[i].transition = t;
				if (!ezanimation.Start(t.MainSubject, t.animParams[i]))
				{
					EZAnimator.ReturnAnimToPool(ezanimation);
				}
				else if (ezanimation.running)
				{
					EZLinkedListNode<EZAnimation> ezlinkedListNode = t.AddRunningAnim();
					ezlinkedListNode.val = ezanimation;
					ezanimation.Data = ezlinkedListNode;
				}
			}
		}
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00003E88 File Offset: 0x00002088
	public void StopAnimation(EZAnimation a)
	{
		this.StopAnimation(a, false);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00003E94 File Offset: 0x00002094
	public void StopAnimation(EZAnimation a, bool end)
	{
		if (!a.running)
		{
			return;
		}
		if (end)
		{
			a._end();
		}
		else
		{
			a._stop();
		}
		EZAnimator.animations.Remove(a);
		EZAnimator.ReturnAnimToPool(a);
		if (EZAnimator.animations.Empty)
		{
			EZAnimator.StopAnimationPump();
		}
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00003EEC File Offset: 0x000020EC
	public void Stop(object obj)
	{
		this.Stop(obj, false);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00003EF8 File Offset: 0x000020F8
	public void Stop(object obj, bool end)
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			if (ezlinkedListIterator.Current.GetSubject() == obj)
			{
				EZAnimation ezanimation = ezlinkedListIterator.Current;
				if (ezanimation.running)
				{
					if (end)
					{
						ezanimation._end();
					}
					else
					{
						ezanimation._stop();
					}
					EZAnimator.animations.Remove(ezanimation);
					EZAnimator.ReturnAnimToPool(ezanimation);
				}
			}
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00003F74 File Offset: 0x00002174
	public void Stop(object obj, EZAnimation.ANIM_TYPE type, bool end)
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			if (ezlinkedListIterator.Current.GetSubject() == obj && ezlinkedListIterator.Current.type == type)
			{
				EZAnimation ezanimation = ezlinkedListIterator.Current;
				if (ezanimation.running)
				{
					if (end)
					{
						ezanimation._end();
					}
					else
					{
						ezanimation._stop();
					}
					EZAnimator.animations.Remove(ezanimation);
					EZAnimator.ReturnAnimToPool(ezanimation);
				}
			}
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00004000 File Offset: 0x00002200
	public void End(object obj)
	{
		this.Stop(obj, true);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x0000400C File Offset: 0x0000220C
	public void EndAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.End();
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06000087 RID: 135 RVA: 0x00004048 File Offset: 0x00002248
	public void StopAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.Stop();
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00004084 File Offset: 0x00002284
	public void PauseAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.paused = true;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06000089 RID: 137 RVA: 0x000040C0 File Offset: 0x000022C0
	public void UnpauseAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.paused = false;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x0600008A RID: 138 RVA: 0x000040FC File Offset: 0x000022FC
	public static int GetNumAnimations()
	{
		return EZAnimator.animations.Count;
	}

	// Token: 0x0400002E RID: 46
	private static EZAnimator s_Instance = null;

	// Token: 0x0400002F RID: 47
	protected static Dictionary<EZAnimation.ANIM_TYPE, EZLinkedList<EZAnimation>> freeAnimPool = new Dictionary<EZAnimation.ANIM_TYPE, EZLinkedList<EZAnimation>>();

	// Token: 0x04000030 RID: 48
	protected static EZLinkedList<EZAnimation> animations = new EZLinkedList<EZAnimation>();

	// Token: 0x04000031 RID: 49
	protected static bool pumpIsRunning = false;

	// Token: 0x04000032 RID: 50
	protected static bool pumpIsDone = true;
}
