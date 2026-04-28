using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200017D RID: 381
	public class RedeemerManager : SubSystem, Updatable
	{
		// Token: 0x06000B4C RID: 2892 RVA: 0x00032470 File Offset: 0x00030670
		public void AddRedeemerTranslator(IRedeemerTranslator translator)
		{
			foreach (IRedeemerDisplayMapping redeemerDisplayMapping in translator.DisplayMappings)
			{
				if (redeemerDisplayMapping.IsValid)
				{
					RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
					if (!this.TypeTexterMappers.TryGetValue(redeemerDisplayMapping.Type, out redeemerTypeDisplayMapper))
					{
						redeemerTypeDisplayMapper = new RedeemerManager.RedeemerTypeDisplayMapper();
						this.TypeTexterMappers.Add(redeemerDisplayMapping.Type, redeemerTypeDisplayMapper);
					}
					if (redeemerTypeDisplayMapper != null)
					{
						if (redeemerDisplayMapping.UseForAllData)
						{
							redeemerTypeDisplayMapper.Global = redeemerDisplayMapping;
						}
						else
						{
							redeemerTypeDisplayMapper.DataMappings[redeemerDisplayMapping.Data] = redeemerDisplayMapping;
						}
					}
				}
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0003253C File Offset: 0x0003073C
		public string GetTextureName(RedeemerItem item)
		{
			string text = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					text = redeemerDisplayMapping.GetTexture(item);
				}
			}
			return text;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000325A4 File Offset: 0x000307A4
		public Color GetQuantityTextColour(RedeemerItem item)
		{
			Color color = Color.white;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					color = redeemerDisplayMapping.GetQuantityColour(item);
				}
			}
			return color;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0003260C File Offset: 0x0003080C
		public Color GetBackgroundColour(RedeemerItem item)
		{
			Color color = Color.white;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					color = redeemerDisplayMapping.GetBackgroundColour(item);
				}
			}
			return color;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x00032674 File Offset: 0x00030874
		public string GetLabel(RedeemerItem item)
		{
			string text = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					text = redeemerDisplayMapping.GetLabel(item);
				}
			}
			return text;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000326DC File Offset: 0x000308DC
		public string GetDescription(RedeemerItem item)
		{
			string text = string.Empty;
			RedeemerManager.RedeemerTypeDisplayMapper redeemerTypeDisplayMapper = null;
			if (this.TypeTexterMappers.TryGetValue(item.Type, out redeemerTypeDisplayMapper))
			{
				IRedeemerDisplayMapping redeemerDisplayMapping = null;
				if (!redeemerTypeDisplayMapper.DataMappings.TryGetValue(item.Data, out redeemerDisplayMapping) && redeemerTypeDisplayMapper.UseGlobal)
				{
					redeemerDisplayMapping = redeemerTypeDisplayMapper.Global;
				}
				if (redeemerDisplayMapping != null)
				{
					text = redeemerDisplayMapping.GetDescription(item);
				}
			}
			return text;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00032744 File Offset: 0x00030944
		public override void Initialize(Config config)
		{
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00032748 File Offset: 0x00030948
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0003274C File Offset: 0x0003094C
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00032758 File Offset: 0x00030958
		public void Update()
		{
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0003275C File Offset: 0x0003095C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x04000681 RID: 1665
		private Dictionary<string, RedeemerManager.RedeemerTypeDisplayMapper> TypeTexterMappers = new Dictionary<string, RedeemerManager.RedeemerTypeDisplayMapper>();

		// Token: 0x0200017E RID: 382
		private class RedeemerTypeDisplayMapper
		{
			// Token: 0x17000164 RID: 356
			// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00032774 File Offset: 0x00030974
			public bool UseGlobal
			{
				get
				{
					return this.Global != null;
				}
			}

			// Token: 0x04000682 RID: 1666
			public Dictionary<string, IRedeemerDisplayMapping> DataMappings = new Dictionary<string, IRedeemerDisplayMapping>();

			// Token: 0x04000683 RID: 1667
			public IRedeemerDisplayMapping Global;
		}
	}
}
