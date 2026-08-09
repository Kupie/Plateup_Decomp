using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200022E RID: 558
	[UpdateInGroup(typeof(TimeManagementGroup))]
	public class UpdateSpeedrunDuration : RestaurantSystem
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x000217CE File Offset: 0x0001F9CE
		protected override void Initialise()
		{
			base.Initialise();
			this.Popups = base.GetEntityQuery(new ComponentType[] { typeof(CPopup) });
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00021800 File Offset: 0x0001FA00
		protected override void OnUpdate()
		{
			if (base.Has<SGameOver>())
			{
				return;
			}
			if (base.Has<SPracticeMode>())
			{
				return;
			}
			if (base.Time.IsPaused)
			{
				return;
			}
			if (!this.Popups.IsEmpty)
			{
				return;
			}
			SSpeedrunDuration sspeedrunDuration;
			base.Require<SSpeedrunDuration>(out sspeedrunDuration);
			sspeedrunDuration.Seconds += base.Time.DeltaTime;
			base.Set<SSpeedrunDuration>(sspeedrunDuration);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000556 RID: 1366
		private EntityQuery Popups;
	}
}
