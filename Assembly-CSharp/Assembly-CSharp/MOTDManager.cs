using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020001B4 RID: 436
public class MOTDManager
{
	// Token: 0x06000A7E RID: 2686 RVA: 0x000413DC File Offset: 0x0003F5DC
	public static void Initialize()
	{
		List<MOTDTemplate> templates = Hub.Instance.MOTDManager.Templates;
		foreach (MOTDTemplate motdtemplate in templates)
		{
			if (motdtemplate.IsValid)
			{
				List<string> templateImageParams = global::MOTDManager.GetTemplateImageParams(motdtemplate.Name);
				foreach (string text in templateImageParams)
				{
					string paramAsImage = motdtemplate.GetParamAsImage(text);
					if (!string.IsNullOrEmpty(paramAsImage))
					{
						Cache.Precache(paramAsImage, delegate(string filePath)
						{
						});
					}
				}
			}
		}
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x000414E4 File Offset: 0x0003F6E4
	public static List<string> GetTemplateImageParams(string template)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(template))
		{
			if (template != null)
			{
				if (global::MOTDManager.<>f__switch$map1 == null)
				{
					global::MOTDManager.<>f__switch$map1 = new Dictionary<string, int>(2)
					{
						{ "motd_1_image", 0 },
						{ "motd_sale", 0 }
					};
				}
				int num;
				if (global::MOTDManager.<>f__switch$map1.TryGetValue(template, out num))
				{
					if (num == 0)
					{
						list.Add("imageURL");
					}
				}
			}
		}
		return list;
	}
}
