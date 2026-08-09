using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200004A RID: 74
	public class ZoneSwitchTriggers : FranchiseSystem
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x000062F8 File Offset: 0x000044F8
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CPlayer)
			});
			this.Triggers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CZoneTrigger)
			});
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006388 File Offset: 0x00004588
		protected override void OnUpdate()
		{
			using (EntityLookup<CPosition, NullType, NullType> entityLookup = EntityLookup.Create<CPosition>(this.Players))
			{
				using (EntityLookup<CZoneTrigger, CPosition, NullType> entityLookup2 = EntityLookup.Create<CZoneTrigger, CPosition>(this.Triggers))
				{
					foreach (EntityData<CZoneTrigger, CPosition, NullType> entityData in entityLookup2.Iterate())
					{
						foreach (EntityData<CPosition, NullType, NullType> entityData2 in entityLookup.Iterate())
						{
							if ((entityData.Value2.Position - entityData2.Value1.Position).Chebyshev() <= 0.5f)
							{
								base.Set<CRequestZoneSwitch>(new CRequestZoneSwitch
								{
									Zone = entityData.Value1.Zone,
									Source = entityData2.Value1.Position
								});
								return;
							}
						}
					}
				}
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000B7 RID: 183
		private EntityQuery Players;

		// Token: 0x040000B8 RID: 184
		private EntityQuery Triggers;
	}
}
