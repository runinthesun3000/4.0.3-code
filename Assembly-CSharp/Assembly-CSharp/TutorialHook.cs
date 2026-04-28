using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002F3 RID: 755
public class TutorialHook : MonoBehaviour
{
	// Token: 0x060016AF RID: 5807 RVA: 0x0009B4B4 File Offset: 0x000996B4
	private void EnableButton(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			if (param.toggleCollidersRecursively)
			{
				foreach (Collider collider in Util.FindAllComponents<Collider>(base.gameObject))
				{
					collider.enabled = true;
				}
			}
			else if (base.collider != null)
			{
				base.collider.enabled = true;
			}
			bool flag = this._savedAlphas.Count > 0;
			int num = 0;
			UIWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				if (uiwidget is UILabel)
				{
					uiwidget.enabled = true;
				}
				uiwidget.alpha = ((!flag) ? 1f : this._savedAlphas[num]);
				num++;
			}
			this._savedAlphas.Clear();
		}
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x0009B5BC File Offset: 0x000997BC
	private void DisableButton(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			bool flag = this._savedAlphas.Count == 0;
			if (param.toggleCollidersRecursively)
			{
				foreach (Collider collider in Util.FindAllComponents<Collider>(base.gameObject))
				{
					collider.enabled = false;
				}
			}
			else if (base.collider != null)
			{
				base.collider.enabled = false;
			}
			UIWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				if (flag)
				{
					this._savedAlphas.Add(uiwidget.alpha);
				}
				uiwidget.alpha *= param.alpha;
			}
		}
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x0009B6A4 File Offset: 0x000998A4
	private void TutorialHookEnableGlow(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "glow");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
			}
			else
			{
				global::EB.Debug.Log("Unable to find glow object in " + base.name, new object[0]);
			}
		}
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x0009B70C File Offset: 0x0009990C
	private void TutorialHookDisableGlow(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "glow");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
			else
			{
				global::EB.Debug.Log("Unable to find glow object in " + base.name, new object[0]);
			}
		}
	}

	// Token: 0x0400171F RID: 5919
	public string _tutorialId;

	// Token: 0x04001720 RID: 5920
	private List<float> _savedAlphas = new List<float>();

	// Token: 0x020002F4 RID: 756
	public class Parameters
	{
		// Token: 0x04001721 RID: 5921
		public string tutorialId;

		// Token: 0x04001722 RID: 5922
		public float alpha;

		// Token: 0x04001723 RID: 5923
		public bool toggleCollidersRecursively;
	}
}
