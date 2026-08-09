using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200006F RID: 111
	[CreateAssetMenu(fileName = "Effect", menuName = "Kitchen/Effect")]
	public class Effect : GameDataObject, IEffectPropertySource
	{
		// Token: 0x06000102 RID: 258 RVA: 0x00006F1C File Offset: 0x0000511C
		protected override void InitialiseDefaults()
		{
			this.Properties = new List<IEffectProperty>();
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00006F29 File Offset: 0x00005129
		IEffectRange IEffectPropertySource.EffectRange
		{
			get
			{
				return this.EffectRange;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006F31 File Offset: 0x00005131
		IEffectCondition IEffectPropertySource.EffectCondition
		{
			get
			{
				return this.EffectCondition;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00006F39 File Offset: 0x00005139
		IEffectType IEffectPropertySource.EffectType
		{
			get
			{
				return this.EffectType;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00006F41 File Offset: 0x00005141
		EffectRepresentation IEffectPropertySource.EffectInformation
		{
			get
			{
				return this.EffectInformation;
			}
		}

		// Token: 0x04000245 RID: 581
		public List<IEffectProperty> Properties;

		// Token: 0x04000246 RID: 582
		public IEffectRange EffectRange;

		// Token: 0x04000247 RID: 583
		public IEffectCondition EffectCondition;

		// Token: 0x04000248 RID: 584
		public IEffectType EffectType;

		// Token: 0x04000249 RID: 585
		public EffectRepresentation EffectInformation;
	}
}
