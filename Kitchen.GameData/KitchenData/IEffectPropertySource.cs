using System;

namespace KitchenData
{
	// Token: 0x0200006D RID: 109
	public interface IEffectPropertySource
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000FE RID: 254
		IEffectRange EffectRange { get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000FF RID: 255
		IEffectCondition EffectCondition { get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000100 RID: 256
		IEffectType EffectType { get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000101 RID: 257
		EffectRepresentation EffectInformation { get; }
	}
}
