using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200002A RID: 42
	public class AchievementPleaseWait : AchievementManager<AchievementPleaseWait.SState>
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000034D6 File Offset: 0x000016D6
		protected override string Identifier
		{
			get
			{
				return "PLEASE_WAIT";
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000034DD File Offset: 0x000016DD
		protected override void Initialise()
		{
			base.Initialise();
			this.Groups = base.GetEntityQuery(new ComponentType[] { typeof(CCustomerGroup) });
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003510 File Offset: 0x00001710
		protected override void HandleUpdate(ref AchievementPleaseWait.SState data)
		{
			if (base.Has<SPracticeMode>())
			{
				return;
			}
			if (base.Has<SIsNightTime>())
			{
				data.First = default(Entity);
			}
			if (!(data.First == default(Entity)))
			{
				STime stime;
				if (base.Require<STime>(out stime) && stime.TimeOfDayUnbounded >= 0.99f && base.Has<CGroupReadyToOrder>(data.First))
				{
					base.Unlock(null);
				}
				return;
			}
			if (this.Groups.IsEmpty)
			{
				return;
			}
			data.First = this.Groups.First();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000035A4 File Offset: 0x000017A4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000059 RID: 89
		private EntityQuery Groups;

		// Token: 0x0200002B RID: 43
		public struct SState : IComponentData
		{
			// Token: 0x0400005A RID: 90
			public Entity First;
		}
	}
}
