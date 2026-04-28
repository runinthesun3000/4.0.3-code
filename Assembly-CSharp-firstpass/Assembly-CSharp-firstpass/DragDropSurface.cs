using System;
using UnityEngine;

// Token: 0x020001F1 RID: 497
[AddComponentMenu("NGUI/Examples/Drag & Drop Surface")]
public class DragDropSurface : MonoBehaviour
{
	// Token: 0x06000EDB RID: 3803 RVA: 0x0003E680 File Offset: 0x0003C880
	private void OnDrop(GameObject go)
	{
		DragDropItem component = go.GetComponent<DragDropItem>();
		if (component != null)
		{
			GameObject gameObject = NGUITools.AddChild(base.gameObject, component.prefab);
			Transform transform = gameObject.transform;
			transform.position = UICamera.lastHit.point;
			if (this.rotatePlacedObject)
			{
				transform.rotation = Quaternion.LookRotation(UICamera.lastHit.normal) * Quaternion.Euler(90f, 0f, 0f);
			}
			global::UnityEngine.Object.Destroy(go);
		}
	}

	// Token: 0x0400085A RID: 2138
	public bool rotatePlacedObject;
}
