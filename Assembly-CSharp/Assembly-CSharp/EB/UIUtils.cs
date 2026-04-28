using System;
using UnityEngine;

namespace EB
{
	// Token: 0x020002F9 RID: 761
	public static class UIUtils
	{
		// Token: 0x060016E1 RID: 5857 RVA: 0x0009CE64 File Offset: 0x0009B064
		public static void ApplyTints(GameObject container, string identifier, Color tint)
		{
			foreach (GameObject gameObject in Util.GetObjects(container, identifier))
			{
				UIWidget component = gameObject.GetComponent<UIWidget>();
				if (component != null)
				{
					component.color = tint;
				}
			}
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x0009CEAC File Offset: 0x0009B0AC
		public static void SetAllAlphaValues(GameObject container, float alpha)
		{
			foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(container))
			{
				Color color = uiwidget.color;
				color.a = alpha;
				uiwidget.color = color;
			}
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x0009CEF0 File Offset: 0x0009B0F0
		public static void AssignTextAndResize(UILabel l, string text, Vector3 defaultSize)
		{
			if (l == null)
			{
				return;
			}
			l.transform.localScale = defaultSize;
			l.text = text;
			UIUtils.ResizeLabelForText(l);
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x0009CF24 File Offset: 0x0009B124
		public static void TruncateWithEllipsis(UILabel l, string s)
		{
			if (l == null)
			{
				return;
			}
			if (l.lineWidth <= 0 || l.maxLineCount != 1)
			{
				Debug.LogWarning("UILabel on game object '" + UIUtils.GetFullName(l.gameObject) + "' is not valid for TruncateWithEllipsis call.", new object[0]);
				return;
			}
			string text = s;
			for (;;)
			{
				l.text = text;
				Vector2 labelTextSize = UIUtils.GetLabelTextSize(l, false);
				if ((float)l.lineWidth >= labelTextSize.x)
				{
					break;
				}
				int length = text.Length;
				if (text.EndsWith("..."))
				{
					text = text.Substring(0, length - 4);
				}
				else
				{
					text = text.Substring(0, length - 1);
				}
				text += "...";
			}
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x0009CFF0 File Offset: 0x0009B1F0
		public static void ResizeLabelForText(UILabel l)
		{
			if (l == null)
			{
				return;
			}
			if (l.lineWidth <= 0 || l.maxLineCount != 1)
			{
				Debug.LogWarning("UILabel on game object '" + UIUtils.GetFullName(l.gameObject) + "' is not valid for resizing.", new object[0]);
				return;
			}
			Vector3 localScale = l.transform.localScale;
			float num = 1f;
			float num2 = 1f;
			if (!Mathf.Approximately(localScale.x, localScale.y))
			{
				float num3 = Mathf.Max(localScale.x, localScale.y);
				num = localScale.x / num3;
				num2 = localScale.y / num3;
			}
			for (;;)
			{
				Vector2 labelTextSize = UIUtils.GetLabelTextSize(l, false);
				if ((float)l.lineWidth >= labelTextSize.x)
				{
					break;
				}
				localScale.x -= num;
				localScale.y -= num2;
				l.transform.localScale = localScale;
			}
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x0009D0F8 File Offset: 0x0009B2F8
		public static void SetLabelContents(GameObject obj, object labelText)
		{
			if (obj != null)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(obj);
				if (uilabel != null)
				{
					string text = string.Empty;
					if (labelText != null)
					{
						text = labelText.ToString();
						if (text.StartsWith("ID_"))
						{
							text = Localizer.GetString(text);
							if (uilabel.font.onlyUppercase)
							{
								text = text.ToUpper();
							}
						}
					}
					uilabel.text = text;
				}
			}
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x0009D16C File Offset: 0x0009B36C
		public static void SetLabelContents(GameObject container, string labelName, object labelText)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			UIUtils.SetLabelContents(objectExactMatch, labelText);
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x0009D188 File Offset: 0x0009B388
		public static string GetLabelContents(GameObject container, string labelName)
		{
			string text = string.Empty;
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			if (objectExactMatch != null)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
				if (uilabel != null)
				{
					text = uilabel.text;
				}
			}
			return text;
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x0009D1CC File Offset: 0x0009B3CC
		public static void SetWidgetColor(GameObject obj, Color col)
		{
			if (obj != null)
			{
				UIWidget uiwidget = Util.FindComponent<UIWidget>(obj);
				if (uiwidget != null)
				{
					uiwidget.color = col;
				}
			}
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x0009D200 File Offset: 0x0009B400
		public static void SetWidgetColor(GameObject container, string labelName, Color col)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			UIUtils.SetWidgetColor(objectExactMatch, col);
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x0009D21C File Offset: 0x0009B41C
		public static Vector2 GetLabelTextSize(UILabel label, bool allowWrapping = true)
		{
			Vector2 zero = Vector2.zero;
			if (label != null)
			{
				string text = label.text;
				Vector3 localScale = label.cachedTransform.localScale;
				if (allowWrapping)
				{
					text = label.font.WrapText(label.text, (float)label.lineWidth / localScale.x, label.maxLineCount, label.supportEncoding, label.symbolStyle);
				}
				Vector2 vector = label.font.CalculatePrintedSize(text, label.supportEncoding, label.symbolStyle);
				zero.x = vector.x * localScale.x;
				zero.y = vector.y * localScale.y;
			}
			return zero;
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x0009D2D0 File Offset: 0x0009B4D0
		public static Vector2 GetProcessedLabelTextSize(UILabel label)
		{
			Vector2 zero = Vector2.zero;
			if (label != null)
			{
				string text = label.text;
				string processedText = label.processedText;
				if (!text.Contains("\n") && processedText.Contains("\n"))
				{
					text = processedText.Substring(0, processedText.IndexOf("\n"));
				}
				Vector3 vector = label.font.CalculatePrintedSize(text, label.supportEncoding, label.symbolStyle);
				int size = label.font.size;
				float x = label.transform.localScale.x;
				float num = 1f / (float)size;
				num *= (float)size / x;
				zero.x = vector.x / num;
				zero.y = vector.y / num;
			}
			return zero;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x0009D3AC File Offset: 0x0009B5AC
		public static string GetFullName(GameObject obj)
		{
			if (obj == null)
			{
				return "<null>";
			}
			string text = obj.name;
			while (obj != null)
			{
				Transform parent = obj.transform.parent;
				if (parent != null)
				{
					obj = parent.gameObject;
					text = obj.name + "/" + text;
				}
				else
				{
					obj = null;
				}
			}
			return text;
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x0009D420 File Offset: 0x0009B620
		public static void SetTexture(GameObject container, Texture2D uiTexture, bool resizeContainerToFit = true)
		{
			UITexture uitexture = Util.FindComponent<UITexture>(container);
			if (uitexture == null)
			{
				Debug.LogWarning("SetTexture: Nowhere to put texture!", new object[] { container });
				return;
			}
			if (uiTexture != null)
			{
				uitexture.mainTexture = uiTexture;
			}
			if (resizeContainerToFit)
			{
				Vector3 vector = new Vector3((float)uitexture.mainTexture.width, (float)uitexture.mainTexture.height, 0f);
				uitexture.transform.localScale = vector;
			}
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x0009D4A0 File Offset: 0x0009B6A0
		public static Vector2 GetLabelTextSize(GameObject container, string labelName)
		{
			Vector2 vector = Vector2.zero;
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			if (objectExactMatch != null)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
				vector = UIUtils.GetLabelTextSize(uilabel, true);
			}
			return vector;
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x0009D4D8 File Offset: 0x0009B6D8
		public static void CenterSpriteAndLabel(GameObject button, string iconName, string labelName)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(button, iconName);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(button, labelName);
			float x = UIUtils.GetProcessedLabelTextSize(objectExactMatch2.GetComponent<UILabel>()).x;
			float x2 = objectExactMatch.transform.localScale.x;
			float num = objectExactMatch2.transform.localPosition.x - objectExactMatch.transform.localPosition.x - x2;
			float num2 = x2 + num + x;
			Vector3 localPosition = objectExactMatch.transform.localPosition;
			localPosition.x = -(num2 / 2f);
			objectExactMatch.transform.localPosition = localPosition;
			Vector3 localPosition2 = objectExactMatch2.transform.localPosition;
			localPosition2.x = localPosition.x + x2 + num;
			objectExactMatch2.transform.localPosition = localPosition2;
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x0009D5AC File Offset: 0x0009B7AC
		public static T GetOrAssign<T>(ref T result, GameObject container, string childName = "") where T : Component
		{
			if (result != null)
			{
				return result;
			}
			if (childName != string.Empty)
			{
				container = Util.GetObjectExactMatch(container, childName);
			}
			result = Util.FindComponent<T>(container);
			return result;
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x0009D604 File Offset: 0x0009B804
		public static char TextValidatorForName(string prevStr, char nextChar)
		{
			if (prevStr.Length >= 12)
			{
				return '\0';
			}
			if (!"`~@#%^*()_-+={[}]|\\\t;:'\",<.>/¡™¢∞§¶•≠œ∑†¥ππ“‘«åß∂ƒ©\u02d9∆\u02da¬…æΩ≈√∫\uf2dcµ≤≥÷⁄‹›ﬁﬂ‡°·‚—±Œ„\u00b4‰ˇ\u00a8ˆ∏”’»\u02dd\u00b8\u02db◊\u02dc\u00af\u02d8¿₨₣₤₠₳• ".Contains(nextChar.ToString()))
			{
				return nextChar;
			}
			return '\0';
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x0009D63C File Offset: 0x0009B83C
		public static char TextValidatorForEmail(string prevStr, char nextChar)
		{
			if (prevStr.Length >= 45)
			{
				return '\0';
			}
			if ("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890".Contains(nextChar.ToString()))
			{
				return nextChar;
			}
			if ("!#$%&'*+-/=?^_`{|}~\"(),:;<>@[\\]. ".Contains(nextChar.ToString()))
			{
				return nextChar;
			}
			return '\0';
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x0009D68C File Offset: 0x0009B88C
		public static char TextValidatorForPassword(string prevStr, char nextChar)
		{
			if (prevStr.Length >= 25)
			{
				return '\0';
			}
			if (char.IsLetterOrDigit(nextChar) || char.IsPunctuation(nextChar) || char.IsWhiteSpace(nextChar))
			{
				return nextChar;
			}
			return '\0';
		}

		// Token: 0x04001769 RID: 5993
		private const string validRegularTextChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";

		// Token: 0x0400176A RID: 5994
		private const string invalidNameTextChars = "`~@#%^*()_-+={[}]|\\\t;:'\",<.>/¡™¢∞§¶•≠œ∑†¥ππ“‘«åß∂ƒ©\u02d9∆\u02da¬…æΩ≈√∫\uf2dcµ≤≥÷⁄‹›ﬁﬂ‡°·‚—±Œ„\u00b4‰ˇ\u00a8ˆ∏”’»\u02dd\u00b8\u02db◊\u02dc\u00af\u02d8¿₨₣₤₠₳• ";
	}
}
