using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000019 RID: 25
	public class AchievementFireBrigade : WatchCountAchievement<AchievementFireBrigade.SState>
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00002CBD File Offset: 0x00000EBD
		protected override EntityQuery GetQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CFire) });
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002CE1 File Offset: 0x00000EE1
		protected override int RequiredCount { get; } = 10;

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002CE9 File Offset: 0x00000EE9
		protected override string Identifier
		{
			get
			{
				return "FIRE_BRIGADE";
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002D00 File Offset: 0x00000F00
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0200001A RID: 26
		public struct SState : IComponentData, IAchievementSatisfied
		{
			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000043 RID: 67 RVA: 0x00002D08 File Offset: 0x00000F08
			// (set) Token: 0x06000044 RID: 68 RVA: 0x00002D10 File Offset: 0x00000F10
			public bool IsSatisfied { readonly get; set; }
		}
	}
}
