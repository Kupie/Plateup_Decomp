using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000032 RID: 50
	public class AchievementWhatAState : WatchCountAchievement<AchievementWhatAState.SState>
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000398A File Offset: 0x00001B8A
		protected override string Identifier
		{
			get
			{
				return "WHAT_A_STATE";
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003991 File Offset: 0x00001B91
		protected override EntityQuery GetQuery()
		{
			return base.GetEntityQuery(new ComponentType[] { typeof(CMess) });
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000039B5 File Offset: 0x00001BB5
		protected override int RequiredCount { get; } = 10;

		// Token: 0x0600008E RID: 142 RVA: 0x000039CD File Offset: 0x00001BCD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x02000033 RID: 51
		public struct SState : IComponentData, IAchievementSatisfied
		{
			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600008F RID: 143 RVA: 0x000039D5 File Offset: 0x00001BD5
			// (set) Token: 0x06000090 RID: 144 RVA: 0x000039DD File Offset: 0x00001BDD
			public bool IsSatisfied { readonly get; set; }
		}
	}
}
