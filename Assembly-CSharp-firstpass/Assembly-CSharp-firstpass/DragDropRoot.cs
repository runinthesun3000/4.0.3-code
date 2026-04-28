using System;
using UnityEngine;

// Token: 0x020001F0 RID: 496
[AddComponentMenu("NGUI/Examples/Drag & Drop Root")]
public class DragDropRoot : MonoBehaviour
{
	// Token: 0x06000ED9 RID: 3801 RVA: 0x0003E668 File Offset: 0x0003C868
	private void Awake()
	{
		DragDropRoot.root = base.transform;
	}

	// Token: 0x04000859 RID: 2137
	public static Transform root;
}
