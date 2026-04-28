using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000330 RID: 816
public class EBWorldPainterData : MonoBehaviour
{
	// Token: 0x06001899 RID: 6297 RVA: 0x000A770C File Offset: 0x000A590C
	public EBWorldPainterData()
	{
		EBWorldPainterData.nextRegionID = 0;
		this.points = new List<EBWorldPainterData.Point>();
		this.regions = new List<EBWorldPainterData.Region>();
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x000A773C File Offset: 0x000A593C
	public void Clone(EBWorldPainterData toClone)
	{
		this.worldBounds = toClone.worldBounds;
		this.points = new List<EBWorldPainterData.Point>(toClone.points);
		this.regions = new List<EBWorldPainterData.Region>(toClone.regions);
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x000A7778 File Offset: 0x000A5978
	public void Unpack()
	{
		EBWorldPainterData.nextRegionID = this.regions.Count;
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			for (int i = 0; i < region.points.Count; i++)
			{
				bool flag = false;
				foreach (EBWorldPainterData.Point point in this.points)
				{
					if (region.points[i].location == point.location)
					{
						region.points[i] = point;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					global::EB.Debug.LogError("Can't hook back up a region point!", new object[0]);
				}
			}
			for (int j = 0; j < region.visibleRegions.Count; j++)
			{
				bool flag2 = false;
				foreach (EBWorldPainterData.Region region2 in this.regions)
				{
					if (region2.id == region.visibleRegions[j].id)
					{
						region.visibleRegions[j] = region2;
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					global::EB.Debug.LogError("Can't hook back up a visible region!", new object[0]);
				}
			}
		}
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x000A7964 File Offset: 0x000A5B64
	public EBWorldPainterData.Point ClosestPoint(EBWorldPainterData.Point p)
	{
		int num = -1;
		float num2 = float.MaxValue;
		for (int i = 0; i < this.points.Count; i++)
		{
			float num3 = Vector2.Distance(p.location, this.points[i].location);
			if (num3 < num2)
			{
				num = i;
				num2 = num3;
			}
		}
		return this.points[num];
	}

	// Token: 0x0600189D RID: 6301 RVA: 0x000A79CC File Offset: 0x000A5BCC
	public EBWorldPainterData.Point[] ClosestLine(EBWorldPainterData.Point p)
	{
		Vector2 location = p.location;
		float num = float.MaxValue;
		EBWorldPainterData.Point point = null;
		EBWorldPainterData.Point point2 = null;
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			for (int i = 0; i < region.points.Count; i++)
			{
				EBWorldPainterData.Point point3 = region.points[i];
				EBWorldPainterData.Point point4 = region.points[(i + 1) % region.points.Count];
				Vector2 location2 = point3.location;
				Vector2 location3 = point4.location;
				float num2 = Mathf.Abs((location3.x - location2.x) * (location2.y - location.y) - (location2.x - location.x) * (location3.y - location2.y)) / Mathf.Sqrt((location3.x - location2.x) * (location3.x - location2.x) + (location3.y - location2.y) * (location3.y - location2.y));
				float num3 = Vector2.Distance(location2, location) + Vector2.Distance(location3, location);
				if (num2 * num3 < num)
				{
					point = point3;
					point2 = point4;
					num = num2 * num3;
				}
			}
		}
		return new EBWorldPainterData.Point[] { point, point2 };
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x000A7B64 File Offset: 0x000A5D64
	public Bounds WorldBounds()
	{
		return this.worldBounds;
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x000A7B6C File Offset: 0x000A5D6C
	public void SetWorldBounds(Bounds wb)
	{
		this.worldBounds = wb;
		if (this.regions.Count == 0)
		{
			EBWorldPainterData.Region region = new EBWorldPainterData.Region();
			Vector2 vector = new Vector2(this.worldBounds.min.x, this.worldBounds.min.z);
			Vector2 vector2 = new Vector2(this.worldBounds.min.x, this.worldBounds.max.z);
			Vector2 vector3 = new Vector2(this.worldBounds.max.x, this.worldBounds.max.z);
			Vector2 vector4 = new Vector2(this.worldBounds.max.x, this.worldBounds.min.z);
			this.points.Add(new EBWorldPainterData.Point(vector));
			this.points.Add(new EBWorldPainterData.Point(vector2));
			this.points.Add(new EBWorldPainterData.Point(vector3));
			this.points.Add(new EBWorldPainterData.Point(vector4));
			region.points.Add(this.points[0]);
			region.points.Add(this.points[1]);
			region.points.Add(this.points[2]);
			region.points.Add(this.points[3]);
			this.regions.Add(region);
		}
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x000A7D00 File Offset: 0x000A5F00
	public void SetWorldBounds(MeshRenderer[] renderers)
	{
		Bounds bounds = default(Bounds);
		if (renderers.Length == 0)
		{
			return;
		}
		bounds = renderers[0].bounds;
		for (int i = 1; i < renderers.Length; i++)
		{
			bounds.Encapsulate(renderers[i].bounds);
		}
		this.SetWorldBounds(bounds);
	}

	// Token: 0x060018A1 RID: 6305 RVA: 0x000A7D54 File Offset: 0x000A5F54
	public bool InsertPoint(EBWorldPainterData.Point pointToAdd, EBWorldPainterData.Point pBefore, EBWorldPainterData.Point pAfter)
	{
		this.points.Add(pointToAdd);
		bool flag = false;
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			flag |= region.InsertPoint(pointToAdd, pBefore, pAfter);
		}
		return flag;
	}

	// Token: 0x060018A2 RID: 6306 RVA: 0x000A7DD0 File Offset: 0x000A5FD0
	public bool SplitRegionAcrossPoints(EBWorldPainterData.Region region, EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		EBWorldPainterData.Region region2 = region.SplitAcrossPoints(p1, p2);
		if (region2 == null)
		{
			return false;
		}
		region2.visibleRegions.Add(region);
		region2.visibleRegions.AddRange(region.visibleRegions);
		region.visibleRegions.Add(region2);
		this.regions.Add(region2);
		return true;
	}

	// Token: 0x060018A3 RID: 6307 RVA: 0x000A7E24 File Offset: 0x000A6024
	public bool RemoveLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		EBWorldPainterData.Region[] array = this.RegionsContainingLine(p1, p2);
		if (array.Length != 2)
		{
			return false;
		}
		EBWorldPainterData.Region region = array[0];
		EBWorldPainterData.Region region2 = array[1];
		EBWorldPainterData.Point point = ((region.PointBefore(p1) != p2) ? region.PointBefore(p1) : region.PointAfter(p1));
		EBWorldPainterData.Point point2 = ((region.PointBefore(p2) != p1) ? region.PointBefore(p2) : region.PointAfter(p2));
		EBWorldPainterData.Point point3 = ((region2.PointBefore(p1) != p2) ? region2.PointBefore(p1) : region2.PointAfter(p1));
		EBWorldPainterData.Point point4 = ((region2.PointBefore(p2) != p1) ? region2.PointBefore(p2) : region2.PointAfter(p2));
		if (point == point3 || point == point4 || point2 == point3 || point2 == point4)
		{
			return false;
		}
		region.MakeStartEnd(p1, p2);
		region2.MakeStartEnd(p1, p2);
		if (region.points[0] == region2.points[0])
		{
			region2.points.Reverse();
		}
		region.points.RemoveAt(0);
		region2.points.RemoveAt(0);
		EBWorldPainterData.Region region3 = new EBWorldPainterData.Region();
		region3.points = new List<EBWorldPainterData.Point>(region.points);
		region3.points.AddRange(region2.points);
		region3.visibleRegions.AddRange(region.visibleRegions);
		foreach (EBWorldPainterData.Region region4 in region2.visibleRegions)
		{
			if (!region3.visibleRegions.Contains(region4))
			{
				region3.visibleRegions.Add(region4);
			}
		}
		this.regions.Remove(region);
		this.regions.Remove(region2);
		this.regions.Add(region3);
		return true;
	}

	// Token: 0x060018A4 RID: 6308 RVA: 0x000A8028 File Offset: 0x000A6228
	public EBWorldPainterData.Region[] RegionsContainingPoints(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		List<EBWorldPainterData.Region> list = new List<EBWorldPainterData.Region>();
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			if (region.ContainsPoint(p1) && region.ContainsPoint(p2))
			{
				list.Add(region);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x000A80B4 File Offset: 0x000A62B4
	public EBWorldPainterData.Region[] RegionsContainingLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
	{
		List<EBWorldPainterData.Region> list = new List<EBWorldPainterData.Region>();
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			if (region.ContainsLine(p1, p2))
			{
				list.Add(region);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x000A8134 File Offset: 0x000A6334
	public EBWorldPainterData.Region[] RegionsPointIsInside(EBWorldPainterData.Point p1)
	{
		EBWorldPainterData.Point point = new EBWorldPainterData.Point(-100000f, -100000f);
		List<EBWorldPainterData.Region> list = new List<EBWorldPainterData.Region>();
		foreach (EBWorldPainterData.Region region in this.regions)
		{
			int num = 0;
			for (int i = 0; i < region.points.Count; i++)
			{
				EBWorldPainterData.Point point2 = region.points[i];
				EBWorldPainterData.Point point3 = region.points[(i + 1) % region.points.Count];
				if (EBWorldPainterData.LinesCross(p1, point, point2, point3))
				{
					num++;
				}
			}
			if (num % 2 == 1)
			{
				list.Add(region);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060018A7 RID: 6311 RVA: 0x000A8228 File Offset: 0x000A6428
	private static float Determinant(float a, float b, float c, float d)
	{
		return a * d - b * c;
	}

	// Token: 0x060018A8 RID: 6312 RVA: 0x000A8234 File Offset: 0x000A6434
	private static float Cross(Vector2 a, Vector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}

	// Token: 0x060018A9 RID: 6313 RVA: 0x000A8258 File Offset: 0x000A6458
	private static bool LinesCross(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2, EBWorldPainterData.Point p3, EBWorldPainterData.Point p4)
	{
		Vector2 location = p1.location;
		Vector2 vector = p2.location - p1.location;
		Vector2 location2 = p3.location;
		Vector2 vector2 = p4.location - p3.location;
		float num = EBWorldPainterData.Cross(vector, vector2);
		if (num == 0f)
		{
			return false;
		}
		float num2 = EBWorldPainterData.Cross(location2 - location, vector2) / num;
		float num3 = EBWorldPainterData.Cross(location2 - location, vector) / num;
		return num2 <= 1f && num2 >= 0f && num3 <= 1f && num3 >= 0f;
	}

	// Token: 0x04001947 RID: 6471
	public Bounds worldBounds;

	// Token: 0x04001948 RID: 6472
	public List<EBWorldPainterData.Point> points;

	// Token: 0x04001949 RID: 6473
	public List<EBWorldPainterData.Region> regions;

	// Token: 0x0400194A RID: 6474
	private static int nextRegionID;

	// Token: 0x02000331 RID: 817
	[global::System.Serializable]
	public class Point
	{
		// Token: 0x060018AA RID: 6314 RVA: 0x000A8308 File Offset: 0x000A6508
		public Point()
		{
			this.location = Vector2.zero;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x000A831C File Offset: 0x000A651C
		public Point(Vector2 l)
		{
			this.location = l;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x000A832C File Offset: 0x000A652C
		public Point(float x, float y)
		{
			this.location = new Vector2(x, y);
		}

		// Token: 0x0400194B RID: 6475
		public Vector2 location;
	}

	// Token: 0x02000332 RID: 818
	[global::System.Serializable]
	public class Region
	{
		// Token: 0x060018AD RID: 6317 RVA: 0x000A8344 File Offset: 0x000A6544
		public Region()
		{
			this.id = EBWorldPainterData.nextRegionID++;
			this.points = new List<EBWorldPainterData.Point>();
			this.visibleRegions = new List<EBWorldPainterData.Region>();
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x000A8378 File Offset: 0x000A6578
		public bool ContainsPoint(EBWorldPainterData.Point p)
		{
			return this.points.Contains(p);
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x000A8388 File Offset: 0x000A6588
		public bool ContainsLine(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
		{
			for (int i = 0; i < this.points.Count; i++)
			{
				if ((this.points[i] == p1 && this.points[(i + 1) % this.points.Count] == p2) || (this.points[i] == p2 && this.points[(i + 1) % this.points.Count] == p1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x000A8418 File Offset: 0x000A6618
		public EBWorldPainterData.Point PointBefore(EBWorldPainterData.Point p)
		{
			if (!this.ContainsPoint(p))
			{
				return null;
			}
			if (this.points.IndexOf(p) == 0)
			{
				return this.points[this.points.Count - 1];
			}
			return this.points[this.points.IndexOf(p) - 1];
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x000A8478 File Offset: 0x000A6678
		public EBWorldPainterData.Point PointAfter(EBWorldPainterData.Point p)
		{
			if (!this.ContainsPoint(p))
			{
				return null;
			}
			return this.points[(this.points.IndexOf(p) + 1) % this.points.Count];
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x000A84B8 File Offset: 0x000A66B8
		public bool MakeStartEnd(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
		{
			if (!this.ContainsLine(p1, p2))
			{
				return false;
			}
			int num = this.points.Count - 1;
			while ((this.points[0] != p1 || this.points[num] != p2) && (this.points[0] != p2 || this.points[num] != p1))
			{
				this.points.Add(this.points[0]);
				this.points.RemoveAt(0);
			}
			return true;
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x000A8554 File Offset: 0x000A6754
		public bool InsertPoint(EBWorldPainterData.Point p, EBWorldPainterData.Point pBefore, EBWorldPainterData.Point pAfter)
		{
			if (this.points.IndexOf(p) != -1)
			{
				return false;
			}
			for (int i = 0; i < this.points.Count; i++)
			{
				if ((this.points[i] == pBefore && this.points[(i + 1) % this.points.Count] == pAfter) || (this.points[i] == pAfter && this.points[(i + 1) % this.points.Count] == pBefore))
				{
					this.points.Insert(i + 1, p);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x000A8608 File Offset: 0x000A6808
		public EBWorldPainterData.Region SplitAcrossPoints(EBWorldPainterData.Point p1, EBWorldPainterData.Point p2)
		{
			if (p1 == p2)
			{
				return null;
			}
			bool flag = false;
			bool flag2 = false;
			foreach (EBWorldPainterData.Point point in this.points)
			{
				if (point == p1)
				{
					flag = true;
				}
				if (point == p2)
				{
					flag2 = true;
				}
				if (flag && flag2)
				{
					break;
				}
			}
			if (!flag || !flag2)
			{
				return null;
			}
			if (this.points.IndexOf(p1) > this.points.IndexOf(p2))
			{
				EBWorldPainterData.Point point2 = p1;
				p1 = p2;
				p2 = point2;
			}
			EBWorldPainterData.Region region = new EBWorldPainterData.Region();
			region.points.Add(p2);
			bool flag3 = false;
			for (int i = this.points.Count - 1; i >= 0; i--)
			{
				if (!flag3)
				{
					if (this.points[i] == p2)
					{
						flag3 = true;
					}
				}
				else
				{
					if (this.points[i] == p1)
					{
						break;
					}
					region.points.Add(this.points[i]);
					this.points.RemoveAt(i);
				}
			}
			region.points.Add(p1);
			return region;
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x000A8774 File Offset: 0x000A6974
		public bool SeesRegion(EBWorldPainterData.Region region)
		{
			return this.visibleRegions.Contains(region);
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x000A8784 File Offset: 0x000A6984
		public void ToggleSeesRegion(EBWorldPainterData.Region region)
		{
			if (!this.visibleRegions.Contains(region))
			{
				this.visibleRegions.Add(region);
			}
			else
			{
				this.visibleRegions.Remove(region);
			}
		}

		// Token: 0x0400194C RID: 6476
		public int id;

		// Token: 0x0400194D RID: 6477
		public List<EBWorldPainterData.Point> points;

		// Token: 0x0400194E RID: 6478
		public List<EBWorldPainterData.Region> visibleRegions;

		// Token: 0x0400194F RID: 6479
		public Bounds bounds;
	}
}
