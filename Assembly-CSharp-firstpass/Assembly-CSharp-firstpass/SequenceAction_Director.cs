using System;
using EB;
using EB.Director;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B6 RID: 182
[MenuItem(Path = "Actions/Director")]
public class SequenceAction_Director : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005BF RID: 1471 RVA: 0x0001CD40 File Offset: 0x0001AF40
	public override void Dispose()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
			this._instance.enabled = false;
		}
	}

	// Token: 0x060005C0 RID: 1472 RVA: 0x0001CD78 File Offset: 0x0001AF78
	public override void Init()
	{
		GameObject gameObject = GameObject.Find(this.DirectorData.name);
		this._instance = ((!(gameObject != null)) ? null : gameObject.GetComponent<global::EB.Director.Component>());
		if (this._instance == null)
		{
			global::EB.Debug.LogWarning("ERROR: missing director " + this.DirectorData.name + " data on prefab or in pool!", new object[0]);
			global::UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			this._instance.enabled = true;
			global::UnityEngine.Object.DontDestroyOnLoad(this._instance);
			this._instance.Bind(this);
			this._instance.enabled = false;
		}
	}

	// Token: 0x060005C1 RID: 1473 RVA: 0x0001CE24 File Offset: 0x0001B024
	public override bool Update()
	{
		return this._instance != null && this._instance.IsPlaying;
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x0001CE44 File Offset: 0x0001B044
	[Entry]
	public void Play()
	{
		if (this._instance != null)
		{
			this._instance.enabled = true;
			global::UnityEngine.Time.timeScale = 1f;
			global::EB.Debug.Log("Playing " + this.DirectorData.name + " from " + base.Parent.name, new object[0]);
			this._instance.Play();
			DirectorInformation.CameraToLerpFrom = this.DirectorData.name;
			this.Activate();
		}
	}

	// Token: 0x060005C3 RID: 1475 RVA: 0x0001CECC File Offset: 0x0001B0CC
	[Entry]
	public void Pause()
	{
		if (this._instance != null)
		{
			this._instance.Pause();
		}
	}

	// Token: 0x060005C4 RID: 1476 RVA: 0x0001CEEC File Offset: 0x0001B0EC
	[Entry]
	public void Resume()
	{
		if (this._instance != null)
		{
			this._instance.Resume();
		}
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x0001CF0C File Offset: 0x0001B10C
	[Entry]
	public void Stop()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
		}
	}

	// Token: 0x0400035F RID: 863
	[Property]
	public GameObject DirectorData;

	// Token: 0x04000360 RID: 864
	[Variable(Show = false)]
	public Variable[] Groups = new Variable[0];

	// Token: 0x04000361 RID: 865
	[Trigger(Show = false)]
	public Trigger[] Events = new Trigger[0];

	// Token: 0x04000362 RID: 866
	private global::EB.Director.Component _instance;

	// Token: 0x04000363 RID: 867
	[Trigger]
	public Trigger Started = new Trigger();

	// Token: 0x04000364 RID: 868
	[Trigger]
	public Trigger Stopped = new Trigger();
}
