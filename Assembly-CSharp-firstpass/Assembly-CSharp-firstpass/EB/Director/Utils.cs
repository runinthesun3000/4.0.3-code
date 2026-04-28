using System;
using System.Reflection;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000A4 RID: 164
	public static class Utils
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x0001B230 File Offset: 0x00019430
		public static bool HasGroupInput(GroupType type)
		{
			switch (type)
			{
			case GroupType.Actor:
			case GroupType.Camera:
			case GroupType.ImageEffect:
				return true;
			}
			return false;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001B264 File Offset: 0x00019464
		public static bool HasBlendMode(TrackType type)
		{
			switch (type)
			{
			case TrackType.Event:
			case TrackType.EnableComponent:
				return false;
			}
			return true;
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001B294 File Offset: 0x00019494
		private static void SetValue(FieldInfo field, object instance, object value)
		{
			try
			{
				field.SetValue(instance, value);
			}
			catch
			{
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001B2D0 File Offset: 0x000194D0
		public static void ApplyVariable(VariableType type, FieldInfo field, object instance, float blend, KeyFrame from, KeyFrame to)
		{
			switch (type)
			{
			case VariableType.Float:
				Utils.SetValue(field, instance, Mathf.Lerp(from.FloatValue, to.FloatValue, blend));
				break;
			case VariableType.Vector2:
				Utils.SetValue(field, instance, Vector2.Lerp(from.Vector2Value, to.Vector2Value, blend));
				break;
			case VariableType.Vector3:
				Utils.SetValue(field, instance, Vector3.Lerp(from.Vector3Value, to.Vector3Value, blend));
				break;
			case VariableType.Vector4:
				Utils.SetValue(field, instance, Vector4.Lerp(from.Vector4Value, to.Vector4Value, blend));
				break;
			case VariableType.Color:
				Utils.SetValue(field, instance, Color.Lerp(from.ColorValue, to.ColorValue, blend));
				break;
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001B3BC File Offset: 0x000195BC
		public static VariableType GetVariableType(FieldInfo field)
		{
			if (field != null)
			{
				if (field.FieldType == typeof(float))
				{
					return VariableType.Float;
				}
				if (field.FieldType == typeof(Vector2))
				{
					return VariableType.Vector2;
				}
				if (field.FieldType == typeof(Vector3))
				{
					return VariableType.Vector3;
				}
				if (field.FieldType == typeof(Vector4))
				{
					return VariableType.Vector4;
				}
				if (field.FieldType == typeof(Color))
				{
					return VariableType.Color;
				}
			}
			return VariableType.None;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001B444 File Offset: 0x00019644
		public static Type GetType(string name)
		{
			return Type.GetType(name, false);
		}
	}
}
