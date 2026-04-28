using System;
using UnityEngine;

// Token: 0x020000A1 RID: 161
[ExecuteInEditMode]
public class SceneViewCameraFollower : MonoBehaviour
{
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class SceneViewFollower
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x00020464 File Offset: 0x0001E664
		private SceneViewFollower()
		{
			this.enable = false;
			this.positionOffset = Vector3.zero;
			this.enableFixedRotation = false;
			this.fixedRotation = Vector3.zero;
			this.size = 5f;
			this.orthographic = true;
			this.sceneViewIndex = 0;
		}

		// Token: 0x040004A7 RID: 1191
		public bool enable;

		// Token: 0x040004A8 RID: 1192
		public Vector3 positionOffset;

		// Token: 0x040004A9 RID: 1193
		public bool enableFixedRotation;

		// Token: 0x040004AA RID: 1194
		public Vector3 fixedRotation;

		// Token: 0x040004AB RID: 1195
		public Transform targetTransform;

		// Token: 0x040004AC RID: 1196
		public float size;

		// Token: 0x040004AD RID: 1197
		public bool orthographic;

		// Token: 0x040004AE RID: 1198
		public int sceneViewIndex;
	}
}
