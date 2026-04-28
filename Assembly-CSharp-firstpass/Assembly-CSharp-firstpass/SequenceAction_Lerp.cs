using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[MenuItem(Path = "Actions/Lerp")]
public class SequenceAction_Lerp : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000731 RID: 1841 RVA: 0x000244D8 File Offset: 0x000226D8
	[Entry]
	public void Start()
	{
		this._t = 0f;
		this.Duration = Mathf.Max(this.Duration, 0.01f);
		this.Activate();
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x00024510 File Offset: 0x00022710
	public override bool Update()
	{
		this._t += global::UnityEngine.Time.deltaTime;
		float num = Mathf.Clamp01(this._t / this.Duration);
		this.Lerp(num);
		if (num > 0.99f)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x00024564 File Offset: 0x00022764
	private void Lerp(float t)
	{
		GameObject gameObject = (GameObject)this.From.Value;
		GameObject gameObject2 = (GameObject)this.To.Value;
		GameObject gameObject3 = (GameObject)this.Target.Value;
		if (gameObject3 != null && gameObject != null && gameObject2 != null)
		{
			gameObject3.transform.position = Vector3.Lerp(gameObject.transform.position, gameObject2.transform.position, t);
			gameObject3.transform.rotation = Quaternion.Slerp(gameObject.transform.rotation, gameObject2.transform.rotation, t);
		}
		if (this.useScale)
		{
			if (gameObject3 != null && gameObject != null)
			{
				gameObject3.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, new Vector3(this.scaleTarget, this.scaleTarget, this.scaleTarget), t);
			}
			else
			{
				global::EB.Debug.Log("SequenceAction_Lerp - scale cannot be used - target or from missing", new object[0]);
			}
		}
	}

	// Token: 0x0400044F RID: 1103
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable From = Variable.Null;

	// Token: 0x04000450 RID: 1104
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable To = Variable.Null;

	// Token: 0x04000451 RID: 1105
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000452 RID: 1106
	[Property]
	public float Duration = 1f;

	// Token: 0x04000453 RID: 1107
	[Property]
	public bool useScale;

	// Token: 0x04000454 RID: 1108
	[Property]
	public float scaleTarget = 1f;

	// Token: 0x04000455 RID: 1109
	private float _t;

	// Token: 0x04000456 RID: 1110
	[Trigger]
	public Trigger Finished = new Trigger();
}
