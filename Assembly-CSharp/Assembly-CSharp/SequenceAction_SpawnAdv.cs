using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FE RID: 254
[MenuItem(Path = "Actions/Spawn Adv")]
public class SequenceAction_SpawnAdv : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000651 RID: 1617 RVA: 0x00026F50 File Offset: 0x00025150
	[Entry]
	public void Spawn()
	{
		global::EB.Debug.Log("Type: " + this.Transform.GetType(), new object[0]);
		GameObject[] transforms = this.GetTransforms();
		GameObject prefab = this.GetPrefab();
		if (prefab == null)
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Prefab");
		}
		foreach (GameObject gameObject in transforms)
		{
			for (int j = 0; j < this.Count; j++)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate(prefab, gameObject.transform.position, gameObject.transform.rotation) as GameObject;
				if (gameObject2 != null)
				{
					this.Spawned.Value = gameObject2;
				}
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x00027028 File Offset: 0x00025228
	private GameObject GetPrefab()
	{
		if (!this.Prefab.IsNull)
		{
			return this.Prefab.Value as GameObject;
		}
		return null;
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x00027058 File Offset: 0x00025258
	private GameObject[] GetTransforms()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Variable variable in this.Transform)
		{
			GameObject[] objectList = Utils.GetObjectList<GameObject>(variable.Value);
			foreach (GameObject gameObject in objectList)
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	// Token: 0x040005DE RID: 1502
	[Property]
	public int Count = 1;

	// Token: 0x040005DF RID: 1503
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable[] Transform = new Variable[0];

	// Token: 0x040005E0 RID: 1504
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Prefab = Variable.Null;

	// Token: 0x040005E1 RID: 1505
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x040005E2 RID: 1506
	[Trigger]
	public Trigger Finished = new Trigger();
}
