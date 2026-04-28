using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FD RID: 253
[MenuItem(Path = "Actions/Spawn")]
public class SequenceAction_Spawn : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600064E RID: 1614 RVA: 0x00026D28 File Offset: 0x00024F28
	[Entry]
	public void Spawn()
	{
		GameObject prefab = this.GetPrefab();
		if (prefab == null)
		{
			global::EB.Debug.LogError(string.Concat(new object[]
			{
				"Invalid prefab on node ",
				base.Id,
				" parent: ",
				base.Parent.name
			}), new object[0]);
			return;
		}
		bool flag = this.locatorTarget != null && this.locatorTarget != string.Empty;
		GameObject gameObject = null;
		if (flag)
		{
			gameObject = GameObject.Find(this.locatorTarget);
			if (gameObject == null)
			{
				global::EB.Debug.Log("Creating new GameObject: " + this.locatorTarget, new object[0]);
				gameObject = new GameObject(this.locatorTarget);
			}
		}
		if (gameObject != null)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate(prefab, gameObject.transform.position + new Vector3(this.X, this.Y, this.Z), gameObject.transform.rotation) as GameObject;
			gameObject2.hideFlags = HideFlags.DontSave;
			gameObject2.transform.parent = gameObject.transform;
			if (this._useXYZLocally)
			{
				gameObject2.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			}
			this.Spawned.Value = gameObject2;
		}
		else if (!flag)
		{
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
			gameObject3.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			this.Spawned.Value = gameObject3;
		}
		else
		{
			global::EB.Debug.LogError("Cannot find a suitable locator for spawning Object " + prefab.name, new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x00026F00 File Offset: 0x00025100
	private GameObject GetPrefab()
	{
		return this.Prefab;
	}

	// Token: 0x040005D6 RID: 1494
	[Property]
	public GameObject Prefab;

	// Token: 0x040005D7 RID: 1495
	[Property]
	public string locatorTarget;

	// Token: 0x040005D8 RID: 1496
	[Property]
	public float X;

	// Token: 0x040005D9 RID: 1497
	[Property]
	public float Y;

	// Token: 0x040005DA RID: 1498
	[Property]
	public float Z;

	// Token: 0x040005DB RID: 1499
	[Property]
	public bool _useXYZLocally;

	// Token: 0x040005DC RID: 1500
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x040005DD RID: 1501
	[Trigger]
	public Trigger Finished = new Trigger();
}
