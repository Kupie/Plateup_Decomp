using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C5 RID: 453
	public struct CAppliesEffect : IComponentData
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x000143E6 File Offset: 0x000125E6
		public static implicit operator bool(CAppliesEffect a)
		{
			return a.IsActive;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000143F0 File Offset: 0x000125F0
		public static implicit operator CAppliesEffect(bool a)
		{
			return new CAppliesEffect
			{
				IsActive = a
			};
		}

		// Token: 0x04000423 RID: 1059
		public bool IsActive;
	}
}
