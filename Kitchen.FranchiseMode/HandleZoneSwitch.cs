using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000046 RID: 70
	public class HandleZoneSwitch : FranchiseSystem
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00005F68 File Offset: 0x00004168
		protected override void Initialise()
		{
			base.Initialise();
			this.ZoneEntities = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CZonedEntity)
			});
			this.Players = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CPlayer)
			});
			this.Requests = base.GetEntityQuery(new ComponentType[] { typeof(CRequestZoneSwitch) });
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006020 File Offset: 0x00004220
		protected override void OnUpdate()
		{
			bool flag = false;
			using (EntityLookup<CPosition, NullType, NullType> entityLookup = EntityLookup.Create<CPosition>(this.Players))
			{
				Bounds bounds = new Bounds(new Vector3(-7.5f, 0f, 2.5f), new Vector3(6f, 10f, 13.5f));
				foreach (EntityData<CPosition, NullType, NullType> entityData in entityLookup.Iterate())
				{
					if (bounds.Contains(entityData.Value1.Position))
					{
						flag = true;
						break;
					}
				}
				HandleZoneSwitch.SCurrentState scurrentState;
				base.Require<HandleZoneSwitch.SCurrentState>(out scurrentState);
				if (scurrentState.Zone == FranchiseZone.Null)
				{
					scurrentState.Zone = FranchiseZone.Garage;
					scurrentState.TransitionTimer = 0f;
				}
				if (!this.Requests.IsEmpty)
				{
					CRequestZoneSwitch crequestZoneSwitch = this.Requests.First<CRequestZoneSwitch>();
					if (scurrentState.Zone != crequestZoneSwitch.Zone && (!flag || crequestZoneSwitch.IgnorePlayersInside))
					{
						scurrentState.Zone = crequestZoneSwitch.Zone;
						scurrentState.TransitionTimer = 0f;
						scurrentState.Source = crequestZoneSwitch.Source;
					}
					base.EntityManager.DestroyEntity(this.Requests);
				}
				if (scurrentState.TransitionTimer <= 10f)
				{
					scurrentState.TransitionTimer += base.Time.DeltaTime;
					base.Set<HandleZoneSwitch.SCurrentState>(scurrentState);
					using (EntityLookup<CPosition, CZonedEntity, NullType> entityLookup2 = EntityLookup.Create<CPosition, CZonedEntity>(this.ZoneEntities))
					{
						foreach (EntityData<CPosition, CZonedEntity, NullType> entityData2 in entityLookup2.Iterate())
						{
							bool flag2 = entityData2.Value2.Zone == scurrentState.Zone;
							int num = global::UnityEngine.Random.Range(0, 2);
							float num2 = 1.5f + Mathf.Pow(scurrentState.TransitionTimer / 0.25f, 2f);
							float magnitude = (entityData2.Value1.Position - scurrentState.Source).magnitude;
							if (num2 > magnitude - (float)(flag2 ? 0 : (-2)) + (float)num)
							{
								if (!flag2)
								{
									base.EntityManager.AddComponent<CHideView>(entityData2.Entity);
									if (base.Has<CIsInteractive>(entityData2.Entity))
									{
										base.Set<HandleZoneSwitch.CEntityWasInteractive>(entityData2.Entity);
										base.Unset<CIsInteractive>(entityData2.Entity);
									}
								}
								else
								{
									base.EntityManager.RemoveComponent<CHideView>(entityData2.Entity);
									if (base.Has<HandleZoneSwitch.CEntityWasInteractive>(entityData2.Entity))
									{
										base.Unset<HandleZoneSwitch.CEntityWasInteractive>(entityData2.Entity);
										base.Set<CIsInteractive>(entityData2.Entity);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000AB RID: 171
		private EntityQuery ZoneEntities;

		// Token: 0x040000AC RID: 172
		private EntityQuery Requests;

		// Token: 0x040000AD RID: 173
		private EntityQuery Players;

		// Token: 0x040000AE RID: 174
		public const float TransitionTimePerTile = 0.25f;

		// Token: 0x040000AF RID: 175
		public const int TransitionGap = 2;

		// Token: 0x040000B0 RID: 176
		public const int Variation = 2;

		// Token: 0x02000047 RID: 71
		public struct CEntityWasInteractive : IComponentData
		{
		}

		// Token: 0x02000048 RID: 72
		public struct SCurrentState : IComponentData
		{
			// Token: 0x040000B1 RID: 177
			public FranchiseZone Zone;

			// Token: 0x040000B2 RID: 178
			public float TransitionTimer;

			// Token: 0x040000B3 RID: 179
			public Vector3 Source;
		}
	}
}
