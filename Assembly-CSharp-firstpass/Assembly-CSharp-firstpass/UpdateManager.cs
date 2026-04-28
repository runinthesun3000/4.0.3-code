using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000243 RID: 579
[AddComponentMenu("NGUI/Internal/Update Manager")]
[ExecuteInEditMode]
public class UpdateManager : MonoBehaviour
{
	// Token: 0x060010FA RID: 4346 RVA: 0x0004BDC4 File Offset: 0x00049FC4
	private static int Compare(UpdateManager.UpdateEntry a, UpdateManager.UpdateEntry b)
	{
		if (a.index < b.index)
		{
			return 1;
		}
		if (a.index > b.index)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x0004BDF0 File Offset: 0x00049FF0
	private static void CreateInstance()
	{
		if (UpdateManager.mInst == null)
		{
			UpdateManager.mInst = global::UnityEngine.Object.FindObjectOfType(typeof(UpdateManager)) as UpdateManager;
			if (UpdateManager.mInst == null && Application.isPlaying)
			{
				GameObject gameObject = new GameObject("_UpdateManager");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				UpdateManager.mInst = gameObject.AddComponent<UpdateManager>();
			}
		}
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0004BE5C File Offset: 0x0004A05C
	private void UpdateList(List<UpdateManager.UpdateEntry> list, float delta)
	{
		int i = list.Count;
		while (i > 0)
		{
			UpdateManager.UpdateEntry updateEntry = list[--i];
			if (updateEntry.isMonoBehaviour)
			{
				if (updateEntry.mb == null)
				{
					list.RemoveAt(i);
					continue;
				}
				if (!updateEntry.mb.enabled || !NGUITools.GetActive(updateEntry.mb.gameObject))
				{
					continue;
				}
			}
			updateEntry.func(delta);
		}
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0004BEE8 File Offset: 0x0004A0E8
	private void Start()
	{
		if (Application.isPlaying)
		{
			this.mTime = Time.realtimeSinceStartup;
			base.StartCoroutine(this.CoroutineFunction());
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0004BF18 File Offset: 0x0004A118
	private void OnApplicationQuit()
	{
		global::UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x0004BF28 File Offset: 0x0004A128
	private void Update()
	{
		if (UpdateManager.mInst != this)
		{
			NGUITools.Destroy(base.gameObject);
		}
		else
		{
			this.UpdateList(this.mOnUpdate, Time.deltaTime);
		}
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x0004BF68 File Offset: 0x0004A168
	private void LateUpdate()
	{
		this.UpdateList(this.mOnLate, Time.deltaTime);
		if (!Application.isPlaying)
		{
			this.CoroutineUpdate();
		}
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x0004BF98 File Offset: 0x0004A198
	private bool CoroutineUpdate()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - this.mTime;
		if (num < 0.001f)
		{
			return true;
		}
		this.mTime = realtimeSinceStartup;
		this.UpdateList(this.mOnCoro, num);
		bool isPlaying = Application.isPlaying;
		int i = this.mDest.size;
		while (i > 0)
		{
			UpdateManager.DestroyEntry destroyEntry = this.mDest.buffer[--i];
			if (!isPlaying || destroyEntry.time < this.mTime)
			{
				if (destroyEntry.obj != null)
				{
					NGUITools.Destroy(destroyEntry.obj);
					destroyEntry.obj = null;
				}
				this.mDest.RemoveAt(i);
			}
		}
		if (this.mOnUpdate.Count == 0 && this.mOnLate.Count == 0 && this.mOnCoro.Count == 0 && this.mDest.size == 0)
		{
			NGUITools.Destroy(base.gameObject);
			return false;
		}
		return true;
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x0004C0A0 File Offset: 0x0004A2A0
	private IEnumerator CoroutineFunction()
	{
		while (Application.isPlaying)
		{
			if (!this.CoroutineUpdate())
			{
				break;
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x0004C0BC File Offset: 0x0004A2BC
	private void Add(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func, List<UpdateManager.UpdateEntry> list)
	{
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			UpdateManager.UpdateEntry updateEntry = list[i];
			if (updateEntry.func == func)
			{
				return;
			}
			i++;
		}
		list.Add(new UpdateManager.UpdateEntry
		{
			index = updateOrder,
			func = func,
			mb = mb,
			isMonoBehaviour = (mb != null)
		});
		if (updateOrder != 0)
		{
			list.Sort(new Comparison<UpdateManager.UpdateEntry>(UpdateManager.Compare));
		}
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0004C148 File Offset: 0x0004A348
	public static void AddUpdate(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnUpdate);
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0004C168 File Offset: 0x0004A368
	public static void AddLateUpdate(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnLate);
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x0004C188 File Offset: 0x0004A388
	public static void AddCoroutine(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnCoro);
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x0004C1A8 File Offset: 0x0004A3A8
	public static void AddDestroy(global::UnityEngine.Object obj, float delay)
	{
		if (obj == null)
		{
			return;
		}
		if (Application.isPlaying)
		{
			if (delay > 0f)
			{
				UpdateManager.CreateInstance();
				UpdateManager.DestroyEntry destroyEntry = new UpdateManager.DestroyEntry();
				destroyEntry.obj = obj;
				destroyEntry.time = Time.realtimeSinceStartup + delay;
				UpdateManager.mInst.mDest.Add(destroyEntry);
			}
			else
			{
				global::UnityEngine.Object.Destroy(obj);
			}
		}
		else
		{
			global::UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	// Token: 0x04000A62 RID: 2658
	private static UpdateManager mInst;

	// Token: 0x04000A63 RID: 2659
	private List<UpdateManager.UpdateEntry> mOnUpdate = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000A64 RID: 2660
	private List<UpdateManager.UpdateEntry> mOnLate = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000A65 RID: 2661
	private List<UpdateManager.UpdateEntry> mOnCoro = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000A66 RID: 2662
	private BetterList<UpdateManager.DestroyEntry> mDest = new BetterList<UpdateManager.DestroyEntry>();

	// Token: 0x04000A67 RID: 2663
	private float mTime;

	// Token: 0x02000244 RID: 580
	public class UpdateEntry
	{
		// Token: 0x04000A68 RID: 2664
		public int index;

		// Token: 0x04000A69 RID: 2665
		public UpdateManager.OnUpdate func;

		// Token: 0x04000A6A RID: 2666
		public MonoBehaviour mb;

		// Token: 0x04000A6B RID: 2667
		public bool isMonoBehaviour;
	}

	// Token: 0x02000245 RID: 581
	public class DestroyEntry
	{
		// Token: 0x04000A6C RID: 2668
		public global::UnityEngine.Object obj;

		// Token: 0x04000A6D RID: 2669
		public float time;
	}

	// Token: 0x02000316 RID: 790
	// (Invoke) Token: 0x06001636 RID: 5686
	public delegate void OnUpdate(float delta);
}
