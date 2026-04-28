using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B3 RID: 179
[MenuItem(Path = "Actions/Enable Button")]
public class SequenceAction_EnableButton : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000551 RID: 1361 RVA: 0x000219A0 File Offset: 0x0001FBA0
	[Entry]
	public void Enable()
	{
		GameObject gameObject = GameObject.Find(this._buttonName);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<ButtonScript>())
		{
			gameObject.GetComponent<ButtonScript>().SetEnabled(true);
		}
		else if (gameObject.GetComponent<UIButton>())
		{
			gameObject.GetComponent<UIButton>().isEnabled = true;
		}
		else
		{
			foreach (BoxCollider boxCollider in Util.FindAllComponents<BoxCollider>(gameObject))
			{
				boxCollider.enabled = true;
			}
		}
		this.OnEnable.Invoke();
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x00021A3C File Offset: 0x0001FC3C
	[Entry]
	public void Disable()
	{
		GameObject gameObject = GameObject.Find(this._buttonName);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<ButtonScript>())
		{
			gameObject.GetComponent<ButtonScript>().SetEnabled(false);
		}
		else if (gameObject.GetComponent<UIButton>())
		{
			gameObject.GetComponent<UIButton>().isEnabled = false;
		}
		else
		{
			foreach (BoxCollider boxCollider in Util.FindAllComponents<BoxCollider>(gameObject))
			{
				boxCollider.enabled = false;
			}
		}
		this.OnDisable.Invoke();
	}

	// Token: 0x040004EB RID: 1259
	[Property]
	public string _buttonName = string.Empty;

	// Token: 0x040004EC RID: 1260
	[Trigger]
	public Trigger OnEnable = new Trigger();

	// Token: 0x040004ED RID: 1261
	[Trigger]
	public Trigger OnDisable = new Trigger();
}
