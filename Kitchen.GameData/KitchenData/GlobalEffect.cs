using System;

namespace KitchenData
{
	// Token: 0x020000BA RID: 186
	public class GlobalEffect : UnlockEffect, IEffectPropertySource
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000096D4 File Offset: 0x000078D4
		public IEffectRange EffectRange
		{
			get
			{
				return default(CEffectRangeGlobal);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000208 RID: 520 RVA: 0x000096EF File Offset: 0x000078EF
		IEffectRange IEffectPropertySource.EffectRange
		{
			get
			{
				return this.EffectRange;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000209 RID: 521 RVA: 0x000096F7 File Offset: 0x000078F7
		IEffectCondition IEffectPropertySource.EffectCondition
		{
			get
			{
				return this.EffectCondition;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000096FF File Offset: 0x000078FF
		IEffectType IEffectPropertySource.EffectType
		{
			get
			{
				return this.EffectType;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00009707 File Offset: 0x00007907
		EffectRepresentation IEffectPropertySource.EffectInformation
		{
			get
			{
				return this.EffectInformation;
			}
		}

		// Token: 0x040003C0 RID: 960
		public IEffectCondition EffectCondition;

		// Token: 0x040003C1 RID: 961
		public IEffectType EffectType;

		// Token: 0x040003C2 RID: 962
		public EffectRepresentation EffectInformation;
	}
}
