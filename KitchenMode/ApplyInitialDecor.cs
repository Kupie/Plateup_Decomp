using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004ED RID: 1261
	public class ApplyInitialDecor : GameSystemBase
	{
		// Token: 0x06000E51 RID: 3665 RVA: 0x0003DB44 File Offset: 0x0003BD44
		protected override void Initialise()
		{
			this.DecorApplications = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CApplyInitialDecor) }).None(new ComponentType[] { typeof(ApplyInitialDecor.CApplied) }) });
			base.RequireForUpdate(this.DecorApplications);
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0003DBC0 File Offset: 0x0003BDC0
		protected override void OnUpdate()
		{
			using (NativeArray<Entity> nativeArray = this.DecorApplications.ToEntityArray(Allocator.Temp))
			{
				base.EntityManager.AddComponent<ApplyInitialDecor.CApplied>(this.DecorApplications);
				using (NativeArray<CLayoutRoomTile> nativeArray2 = base.Tiles.ToNativeArray(Allocator.Temp))
				{
					foreach (Entity entity in nativeArray)
					{
						this.RoomIDs.Clear();
						CApplyInitialDecor capplyInitialDecor;
						if (base.Require<CApplyInitialDecor>(entity, out capplyInitialDecor))
						{
							foreach (CLayoutRoomTile clayoutRoomTile in nativeArray2)
							{
								if (!this.RoomIDs.Contains(clayoutRoomTile.RoomID) && clayoutRoomTile.Type == capplyInitialDecor.Type)
								{
									this.RoomIDs.Add(clayoutRoomTile.RoomID);
									this.Request(clayoutRoomTile.RoomID, capplyInitialDecor.Decor);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x0003DD10 File Offset: 0x0003BF10
		protected void Request(int room_id, int decor_id)
		{
			Decor decor;
			if (!GameData.Main.TryGet<Decor>(decor_id, out decor, false))
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CChangeDecorEvent>(entity, new CChangeDecorEvent
			{
				RoomID = room_id,
				DecorID = decor.ID,
				Type = decor.Type
			});
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000DC3 RID: 3523
		private EntityQuery DecorApplications;

		// Token: 0x04000DC4 RID: 3524
		private HashSet<int> RoomIDs = new HashSet<int>();

		// Token: 0x020004EE RID: 1262
		private struct CApplied : IComponentData
		{
		}
	}
}
