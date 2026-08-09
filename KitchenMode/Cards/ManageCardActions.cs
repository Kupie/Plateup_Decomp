using System;
using Unity.Entities;

namespace Kitchen.Cards
{
	// Token: 0x02000716 RID: 1814
	public class ManageCardActions : GameSystemBase
	{
		// Token: 0x0600149F RID: 5279 RVA: 0x00057238 File Offset: 0x00055438
		protected override void Initialise()
		{
			base.Initialise();
			this.Rerolls = base.GetEntityQuery(new ComponentType[] { typeof(CGrantsCardReroll) });
			this.Skips = base.GetEntityQuery(new ComponentType[] { typeof(CGrantsCardSkip) });
			this.Reports = base.GetEntityQuery(new ComponentType[] { typeof(CReportUsedCardAction) });
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x000572C4 File Offset: 0x000554C4
		protected override void OnUpdate()
		{
			int used_rerolls = 0;
			int used_rerolls_today = 0;
			int used_skips = 0;
			int used_skips_today = 0;
			int day = base.GetOrDefault<SDay>().Day;
			this.Reports.RunForEach(delegate(Entity e, CReportUsedCardAction action)
			{
				if (action.UsedReroll && day == action.Day)
				{
					int num = used_rerolls_today;
					used_rerolls_today = num + 1;
				}
				if (action.UsedSkip && day == action.Day)
				{
					int num = used_skips_today;
					used_skips_today = num + 1;
				}
				if (action.UsedReroll)
				{
					int num = used_rerolls;
					used_rerolls = num + 1;
				}
				if (action.UsedSkip)
				{
					int num = used_skips;
					used_skips = num + 1;
				}
			});
			ManageCardActions.Count rerolls = default(ManageCardActions.Count);
			this.Rerolls.RunForEach(delegate(Entity e, CGrantsCardReroll r)
			{
				CGrantsActionAfterDay cgrantsActionAfterDay;
				if (this.Require<CGrantsActionAfterDay>(e, out cgrantsActionAfterDay) && day < cgrantsActionAfterDay.MinDay)
				{
					return;
				}
				rerolls = new ManageCardActions.Count
				{
					DailyCount = rerolls.DailyCount + r.DailyIncrease,
					TotalCount = rerolls.TotalCount + r.TotalIncrease
				};
			});
			bool flag = used_rerolls_today < rerolls.DailyCount || used_rerolls < rerolls.DailyCount + rerolls.TotalCount;
			ManageCardActions.Count skips = default(ManageCardActions.Count);
			this.Skips.RunForEach(delegate(Entity e, CGrantsCardSkip r)
			{
				CGrantsActionAfterDay cgrantsActionAfterDay2;
				if (this.Require<CGrantsActionAfterDay>(e, out cgrantsActionAfterDay2) && day < cgrantsActionAfterDay2.MinDay)
				{
					return;
				}
				skips = new ManageCardActions.Count
				{
					DailyCount = skips.DailyCount + r.DailyIncrease,
					TotalCount = skips.TotalCount + r.TotalIncrease
				};
			});
			bool flag2 = used_skips < skips.DailyCount || used_skips < skips.DailyCount + skips.TotalCount;
			base.Set<SCardActionDetails>(new SCardActionDetails
			{
				CanReroll = flag,
				CanSkip = flag2,
				RerollIndex = used_rerolls
			});
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400142F RID: 5167
		private EntityQuery Rerolls;

		// Token: 0x04001430 RID: 5168
		private EntityQuery Skips;

		// Token: 0x04001431 RID: 5169
		private EntityQuery Reports;

		// Token: 0x02000717 RID: 1815
		private struct Count
		{
			// Token: 0x04001432 RID: 5170
			public int DailyCount;

			// Token: 0x04001433 RID: 5171
			public int TotalCount;
		}
	}
}
