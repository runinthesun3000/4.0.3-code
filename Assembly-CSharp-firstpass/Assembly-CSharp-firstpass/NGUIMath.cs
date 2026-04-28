using System;
using UnityEngine;

// Token: 0x02000239 RID: 569
public static class NGUIMath
{
	// Token: 0x06001056 RID: 4182 RVA: 0x000482B8 File Offset: 0x000464B8
	public static float Lerp(float from, float to, float factor)
	{
		return from * (1f - factor) + to * factor;
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x000482C8 File Offset: 0x000464C8
	public static int ClampIndex(int val, int max)
	{
		return (val >= 0) ? ((val >= max) ? (max - 1) : val) : 0;
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x000482E8 File Offset: 0x000464E8
	public static int RepeatIndex(int val, int max)
	{
		if (max < 1)
		{
			return 0;
		}
		while (val < 0)
		{
			val += max;
		}
		while (val >= max)
		{
			val -= max;
		}
		return val;
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x00048324 File Offset: 0x00046524
	public static float WrapAngle(float angle)
	{
		while (angle > 180f)
		{
			angle -= 360f;
		}
		while (angle < -180f)
		{
			angle += 360f;
		}
		return angle;
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x0004835C File Offset: 0x0004655C
	public static float Wrap01(float val)
	{
		return val - (float)Mathf.FloorToInt(val);
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x00048368 File Offset: 0x00046568
	public static int HexToDecimal(char ch)
	{
		switch (ch)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		default:
			switch (ch)
			{
			case 'a':
				break;
			case 'b':
				return 11;
			case 'c':
				return 12;
			case 'd':
				return 13;
			case 'e':
				return 14;
			case 'f':
				return 15;
			default:
				return 15;
			}
			break;
		case 'A':
			break;
		case 'B':
			return 11;
		case 'C':
			return 12;
		case 'D':
			return 13;
		case 'E':
			return 14;
		case 'F':
			return 15;
		}
		return 10;
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x0004842C File Offset: 0x0004662C
	public static char DecimalToHexChar(int num)
	{
		if (num > 15)
		{
			return 'F';
		}
		if (num < 10)
		{
			return (char)(48 + num);
		}
		return (char)(65 + num - 10);
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x00048450 File Offset: 0x00046650
	public static string DecimalToHex(int num)
	{
		num &= 16777215;
		return num.ToString("X6");
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x00048468 File Offset: 0x00046668
	public static int ColorToInt(Color c)
	{
		int num = 0;
		num |= Mathf.RoundToInt(c.r * 255f) << 24;
		num |= Mathf.RoundToInt(c.g * 255f) << 16;
		num |= Mathf.RoundToInt(c.b * 255f) << 8;
		return num | Mathf.RoundToInt(c.a * 255f);
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x000484D4 File Offset: 0x000466D4
	public static Color IntToColor(int val)
	{
		float num = 0.003921569f;
		Color black = Color.black;
		black.r = num * (float)((val >> 24) & 255);
		black.g = num * (float)((val >> 16) & 255);
		black.b = num * (float)((val >> 8) & 255);
		black.a = num * (float)(val & 255);
		return black;
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x0004853C File Offset: 0x0004673C
	public static string IntToBinary(int val, int bits)
	{
		string text = string.Empty;
		int i = bits;
		while (i > 0)
		{
			if (i == 8 || i == 16 || i == 24)
			{
				text += " ";
			}
			text += (((val & (1 << --i)) == 0) ? '0' : '1');
		}
		return text;
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x000485AC File Offset: 0x000467AC
	public static Color HexToColor(uint val)
	{
		return NGUIMath.IntToColor((int)val);
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x000485B4 File Offset: 0x000467B4
	public static Rect ConvertToTexCoords(Rect rect, int width, int height)
	{
		Rect rect2 = rect;
		if ((float)width != 0f && (float)height != 0f)
		{
			rect2.xMin = rect.xMin / (float)width;
			rect2.xMax = rect.xMax / (float)width;
			rect2.yMin = 1f - rect.yMax / (float)height;
			rect2.yMax = 1f - rect.yMin / (float)height;
		}
		return rect2;
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x0004862C File Offset: 0x0004682C
	public static Rect ConvertToPixels(Rect rect, int width, int height, bool round)
	{
		Rect rect2 = rect;
		if (round)
		{
			rect2.xMin = (float)Mathf.RoundToInt(rect.xMin * (float)width);
			rect2.xMax = (float)Mathf.RoundToInt(rect.xMax * (float)width);
			rect2.yMin = (float)Mathf.RoundToInt((1f - rect.yMax) * (float)height);
			rect2.yMax = (float)Mathf.RoundToInt((1f - rect.yMin) * (float)height);
		}
		else
		{
			rect2.xMin = rect.xMin * (float)width;
			rect2.xMax = rect.xMax * (float)width;
			rect2.yMin = (1f - rect.yMax) * (float)height;
			rect2.yMax = (1f - rect.yMin) * (float)height;
		}
		return rect2;
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x00048700 File Offset: 0x00046900
	public static Rect MakePixelPerfect(Rect rect)
	{
		rect.xMin = (float)Mathf.RoundToInt(rect.xMin);
		rect.yMin = (float)Mathf.RoundToInt(rect.yMin);
		rect.xMax = (float)Mathf.RoundToInt(rect.xMax);
		rect.yMax = (float)Mathf.RoundToInt(rect.yMax);
		return rect;
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x00048760 File Offset: 0x00046960
	public static Rect MakePixelPerfect(Rect rect, int width, int height)
	{
		rect = NGUIMath.ConvertToPixels(rect, width, height, true);
		rect.xMin = (float)Mathf.RoundToInt(rect.xMin);
		rect.yMin = (float)Mathf.RoundToInt(rect.yMin);
		rect.xMax = (float)Mathf.RoundToInt(rect.xMax);
		rect.yMax = (float)Mathf.RoundToInt(rect.yMax);
		return NGUIMath.ConvertToTexCoords(rect, width, height);
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x000487D0 File Offset: 0x000469D0
	public static Vector3 ApplyHalfPixelOffset(Vector3 pos)
	{
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			pos.x -= 0.5f;
			pos.y += 0.5f;
		}
		return pos;
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x00048824 File Offset: 0x00046A24
	public static Vector3 ApplyHalfPixelOffset(Vector3 pos, Vector3 scale)
	{
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			if (Mathf.RoundToInt(scale.x) == Mathf.RoundToInt(scale.x * 0.5f) * 2)
			{
				pos.x -= 0.5f;
			}
			if (Mathf.RoundToInt(scale.y) == Mathf.RoundToInt(scale.y * 0.5f) * 2)
			{
				pos.y += 0.5f;
			}
		}
		return pos;
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x000488C0 File Offset: 0x00046AC0
	public static Vector2 ConstrainRect(Vector2 minRect, Vector2 maxRect, Vector2 minArea, Vector2 maxArea)
	{
		Vector2 zero = Vector2.zero;
		float num = maxRect.x - minRect.x;
		float num2 = maxRect.y - minRect.y;
		float num3 = maxArea.x - minArea.x;
		float num4 = maxArea.y - minArea.y;
		if (num > num3)
		{
			float num5 = num - num3;
			minArea.x -= num5;
			maxArea.x += num5;
		}
		if (num2 > num4)
		{
			float num6 = num2 - num4;
			minArea.y -= num6;
			maxArea.y += num6;
		}
		if (minRect.x < minArea.x)
		{
			zero.x += minArea.x - minRect.x;
		}
		if (maxRect.x > maxArea.x)
		{
			zero.x -= maxRect.x - maxArea.x;
		}
		if (minRect.y < minArea.y)
		{
			zero.y += minArea.y - minRect.y;
		}
		if (maxRect.y > maxArea.y)
		{
			zero.y -= maxRect.y - maxArea.y;
		}
		return zero;
	}

	// Token: 0x06001069 RID: 4201 RVA: 0x00048A30 File Offset: 0x00046C30
	public static Bounds CalculateAbsoluteWidgetBounds(Transform trans)
	{
		UIWidget[] componentsInChildren = trans.GetComponentsInChildren<UIWidget>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(trans.position, Vector3.zero);
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			UIWidget uiwidget = componentsInChildren[i];
			Vector2 vector3 = uiwidget.relativeSize;
			Vector2 pivotOffset = uiwidget.pivotOffset;
			float num2 = (pivotOffset.x + 0.5f) * vector3.x;
			float num3 = (pivotOffset.y - 0.5f) * vector3.y;
			vector3 *= 0.5f;
			Transform cachedTransform = uiwidget.cachedTransform;
			Vector3 vector4 = cachedTransform.TransformPoint(new Vector3(num2 - vector3.x, num3 - vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 - vector3.x, num3 + vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 + vector3.x, num3 - vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 + vector3.x, num3 + vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			i++;
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x0600106A RID: 4202 RVA: 0x00048BF4 File Offset: 0x00046DF4
	public static Bounds CalculateRelativeWidgetBounds(Transform root, Transform child)
	{
		UIWidget[] componentsInChildren = child.GetComponentsInChildren<UIWidget>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(Vector3.zero, Vector3.zero);
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			UIWidget uiwidget = componentsInChildren[i];
			Vector2 vector3 = uiwidget.relativeSize;
			Vector2 pivotOffset = uiwidget.pivotOffset;
			Transform cachedTransform = uiwidget.cachedTransform;
			float num2 = (pivotOffset.x + 0.5f) * vector3.x;
			float num3 = (pivotOffset.y - 0.5f) * vector3.y;
			vector3 *= 0.5f;
			Vector3 vector4 = new Vector3(num2 - vector3.x, num3 - vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 - vector3.x, num3 + vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 + vector3.x, num3 - vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 + vector3.x, num3 + vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			i++;
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x00048E04 File Offset: 0x00047004
	public static Bounds CalculateRelativeInnerBounds(Transform root, UISlicedSprite sprite)
	{
		Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
		Vector2 vector = sprite.relativeSize;
		Vector2 pivotOffset = sprite.pivotOffset;
		Transform cachedTransform = sprite.cachedTransform;
		float num = (pivotOffset.x + 0.5f) * vector.x;
		float num2 = (pivotOffset.y - 0.5f) * vector.y;
		vector *= 0.5f;
		float x = cachedTransform.localScale.x;
		float y = cachedTransform.localScale.y;
		Vector4 border = sprite.border;
		if (x != 0f)
		{
			border.x /= x;
			border.z /= x;
		}
		if (y != 0f)
		{
			border.y /= y;
			border.w /= y;
		}
		float num3 = num - vector.x + border.x;
		float num4 = num + vector.x - border.z;
		float num5 = num2 - vector.y + border.y;
		float num6 = num2 + vector.y - border.w;
		Vector3 vector2 = new Vector3(num3, num5, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		Bounds bounds = new Bounds(vector2, Vector3.zero);
		vector2 = new Vector3(num3, num6, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		vector2 = new Vector3(num4, num6, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		vector2 = new Vector3(num4, num5, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x00048FF8 File Offset: 0x000471F8
	public static Bounds CalculateRelativeInnerBounds(Transform root, UISprite sprite)
	{
		if (sprite is UISlicedSprite)
		{
			return NGUIMath.CalculateRelativeInnerBounds(root, sprite as UISlicedSprite);
		}
		return NGUIMath.CalculateRelativeWidgetBounds(root, sprite.cachedTransform);
	}

	// Token: 0x0600106D RID: 4205 RVA: 0x0004902C File Offset: 0x0004722C
	public static Bounds CalculateRelativeWidgetBounds(Transform trans)
	{
		return NGUIMath.CalculateRelativeWidgetBounds(trans, trans);
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x00049038 File Offset: 0x00047238
	public static Vector3 SpringDampen(ref Vector3 velocity, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		float num = 1f - strength * 0.001f;
		int num2 = Mathf.RoundToInt(deltaTime * 1000f);
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < num2; i++)
		{
			vector += velocity * 0.06f;
			velocity *= num;
		}
		return vector;
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x000490B4 File Offset: 0x000472B4
	public static Vector2 SpringDampen(ref Vector2 velocity, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		float num = 1f - strength * 0.001f;
		int num2 = Mathf.RoundToInt(deltaTime * 1000f);
		Vector2 vector = Vector2.zero;
		for (int i = 0; i < num2; i++)
		{
			vector += velocity * 0.06f;
			velocity *= num;
		}
		return vector;
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x00049130 File Offset: 0x00047330
	public static float SpringLerp(float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		int num = Mathf.RoundToInt(deltaTime * 1000f);
		deltaTime = 0.001f * strength;
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 = Mathf.Lerp(num2, 1f, deltaTime);
		}
		return num2;
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x0004918C File Offset: 0x0004738C
	public static float SpringLerp(float from, float to, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		int num = Mathf.RoundToInt(deltaTime * 1000f);
		deltaTime = 0.001f * strength;
		for (int i = 0; i < num; i++)
		{
			from = Mathf.Lerp(from, to, deltaTime);
		}
		return from;
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x000491E0 File Offset: 0x000473E0
	public static Vector2 SpringLerp(Vector2 from, Vector2 to, float strength, float deltaTime)
	{
		return Vector2.Lerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x000491F0 File Offset: 0x000473F0
	public static Vector3 SpringLerp(Vector3 from, Vector3 to, float strength, float deltaTime)
	{
		return Vector3.Lerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x00049200 File Offset: 0x00047400
	public static Quaternion SpringLerp(Quaternion from, Quaternion to, float strength, float deltaTime)
	{
		return Quaternion.Slerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00049210 File Offset: 0x00047410
	public static float RotateTowards(float from, float to, float maxAngle)
	{
		float num = NGUIMath.WrapAngle(to - from);
		if (Mathf.Abs(num) > maxAngle)
		{
			num = maxAngle * Mathf.Sign(num);
		}
		return from + num;
	}
}
