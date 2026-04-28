using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000A2 RID: 162
	public struct QuatPos
	{
		// Token: 0x06000570 RID: 1392 RVA: 0x0001AEF4 File Offset: 0x000190F4
		public static QuatPos FromTransformGlobal(Transform t)
		{
			QuatPos quatPos;
			quatPos.quat = t.rotation;
			quatPos.pos = t.position;
			return quatPos;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001AF1C File Offset: 0x0001911C
		public static QuatPos FromTransformLocal(Transform t)
		{
			QuatPos quatPos;
			quatPos.quat = t.localRotation;
			quatPos.pos = t.localPosition;
			return quatPos;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001AF44 File Offset: 0x00019144
		public static QuatPos FromTransform(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				return QuatPos.FromTransformLocal(t);
			}
			return QuatPos.FromTransformGlobal(t);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001AF5C File Offset: 0x0001915C
		public void Apply(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				t.localPosition = this.pos;
				t.localRotation = this.quat;
			}
			else if (space == SpaceType.World)
			{
				t.position = this.pos;
				t.rotation = this.quat;
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0001AFAC File Offset: 0x000191AC
		public static QuatPos Lerp(QuatPos from, QuatPos to, float t)
		{
			QuatPos quatPos;
			quatPos.quat = Quaternion.Lerp(from.quat, to.quat, t);
			quatPos.pos = Vector3.Lerp(from.pos, to.pos, t);
			return quatPos;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001AFF0 File Offset: 0x000191F0
		public override string ToString()
		{
			return "quat: " + this.quat.ToString() + " pos: " + this.pos.ToString();
		}

		// Token: 0x04000322 RID: 802
		public Quaternion quat;

		// Token: 0x04000323 RID: 803
		public Vector3 pos;
	}
}
