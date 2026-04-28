using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E8 RID: 232
[MenuItem(Path = "Actions/Lock Position Rotation")]
public class SequenceAction_LockPositionRotation : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000738 RID: 1848 RVA: 0x000246FC File Offset: 0x000228FC
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			this._gameObject = (GameObject)this.Target.Value;
			this.Activate();
			this._started.Invoke();
		}
		else
		{
			global::EB.Debug.LogError("GameObject does not exist attached to SequenceAction_LockPositionRotation!", new object[0]);
		}
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x00024758 File Offset: 0x00022958
	public override bool Update()
	{
		if (this._gameObject != null)
		{
			if (this._lockHeight)
			{
				this._gameObject.transform.position = new Vector3(this._gameObject.transform.position.x, this._originalPosition.y, this._gameObject.transform.position.z);
			}
			else if (this._lockLocalHeight)
			{
				this._gameObject.transform.localPosition = new Vector3(this._gameObject.transform.localPosition.x, this._originalLocalPosition.y, this._gameObject.transform.localPosition.z);
			}
			if (this._onlyRotateAroundX)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._gameObject.transform.eulerAngles.x, this._originalEulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundY)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._gameObject.transform.eulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundZ)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._originalEulerAngles.y, this._gameObject.transform.eulerAngles.z);
			}
		}
		return true;
	}

	// Token: 0x04000459 RID: 1113
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400045A RID: 1114
	[Property]
	public bool _lockHeight;

	// Token: 0x0400045B RID: 1115
	[Property]
	public bool _lockLocalHeight;

	// Token: 0x0400045C RID: 1116
	[Property]
	public bool _onlyRotateAroundX;

	// Token: 0x0400045D RID: 1117
	[Property]
	public bool _onlyRotateAroundY;

	// Token: 0x0400045E RID: 1118
	[Property]
	public bool _onlyRotateAroundZ;

	// Token: 0x0400045F RID: 1119
	private Vector3 _originalLocalPosition;

	// Token: 0x04000460 RID: 1120
	private Vector3 _originalPosition;

	// Token: 0x04000461 RID: 1121
	private Vector3 _originalEulerAngles;

	// Token: 0x04000462 RID: 1122
	private GameObject _gameObject;

	// Token: 0x04000463 RID: 1123
	[Trigger]
	public Trigger _started = new Trigger();
}
