using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000035 RID: 53
	public class AchievementWorkHard : AchievementRequiresEndDay<AchievementWorkHard.SState>
	{
		// Token: 0x06000091 RID: 145 RVA: 0x000039E6 File Offset: 0x00001BE6
		protected override void Initialise()
		{
			base.Initialise();
			this.ServedEvents = base.GetEntityQuery(new ComponentType[] { typeof(CGroupServedEvent) });
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003A16 File Offset: 0x00001C16
		protected override string Identifier
		{
			get
			{
				return "WORK_HARD";
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002827 File Offset: 0x00000A27
		protected override bool IsSatisfied(AchievementWorkHard.SState data)
		{
			return false;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003A1D File Offset: 0x00001C1D
		protected override void Reset(ref AchievementWorkHard.SState data)
		{
			data.Served = 0;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003A28 File Offset: 0x00001C28
		protected override void Check(ref AchievementWorkHard.SState data)
		{
			data.Served += this.ServedEvents.CalculateEntityCount();
			base.EntityManager.DestroyEntity(this.ServedEvents);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003A66 File Offset: 0x00001C66
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400006C RID: 108
		public const float RequiredCustomerGroups = 30f;

		// Token: 0x0400006D RID: 109
		private EntityQuery ServedEvents;

		// Token: 0x02000036 RID: 54
		public struct SState : IComponentData
		{
			// Token: 0x0400006E RID: 110
			public int Served;
		}
	}
}
