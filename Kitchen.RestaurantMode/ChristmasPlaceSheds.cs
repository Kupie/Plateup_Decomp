using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000D7 RID: 215
	public class ChristmasPlaceSheds : GameSystemBase
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		protected override void Initialise()
		{
			base.Initialise();
			this.Sheds = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CChristmasShedPlaceholder),
				typeof(CPosition)
			});
			base.RequireForUpdate(this.Sheds);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000CB4C File Offset: 0x0000AD4C
		protected override void OnUpdate()
		{
			EntityContext entityContext = new EntityContext(base.EntityManager);
			using (NativeArray<Entity> nativeArray = this.Sheds.ToEntityArray(Allocator.Temp))
			{
				if (nativeArray.Length != 0)
				{
					this.Inputs.Clear();
					this.Outputs.Clear();
					this.ShedRooms.Clear();
					foreach (Entity entity in nativeArray)
					{
						CChristmasShedPlaceholder cchristmasShedPlaceholder;
						CPosition cposition;
						if (base.Require<CChristmasShedPlaceholder>(entity, out cchristmasShedPlaceholder) && base.Require<CPosition>(entity, out cposition))
						{
							(cchristmasShedPlaceholder.IsOutput ? this.Outputs : this.Inputs).Add(entity);
							int roomID = base.TileManager.GetTile(cposition).RoomID;
							this.ShedRooms.Add(roomID);
						}
					}
					int num = Math.Min(this.Inputs.Count, this.Outputs.Count);
					for (int i = 0; i < num; i++)
					{
						Entity entity2 = this.Inputs[i];
						Entity entity3 = this.Outputs[i];
						Entity entity4 = this.Replace(entityContext, entity2);
						Entity entity5 = this.Replace(entityContext, entity3);
						if (!(entity4 == default(Entity)) && !(entity5 == default(Entity)))
						{
							entityContext.Set<CConveyTeleport>(entity4, new CConveyTeleport
							{
								Target = entity5
							});
						}
					}
					foreach (int num2 in this.ShedRooms)
					{
						Entity entity6 = entityContext.CreateEntity();
						entityContext.Set<EnforcePlayerBounds.CRoomMarker>(entity6, new EnforcePlayerBounds.CRoomMarker
						{
							RoomID = num2
						});
					}
					base.EntityManager.DestroyEntity(this.Sheds);
				}
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000CD98 File Offset: 0x0000AF98
		private Entity Replace(EntityContext ctx, Entity e)
		{
			CPosition cposition;
			if (!base.Require<CPosition>(e, out cposition))
			{
				return default(Entity);
			}
			CChristmasShedPlaceholder cchristmasShedPlaceholder;
			if (!base.Require<CChristmasShedPlaceholder>(e, out cchristmasShedPlaceholder))
			{
				return default(Entity);
			}
			Entity entity = ctx.CreateEntity();
			ctx.Set<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = cchristmasShedPlaceholder.ShedID
			});
			ctx.Set<CPosition>(entity, cposition);
			return entity;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001E0 RID: 480
		public EntityQuery Sheds;

		// Token: 0x040001E1 RID: 481
		private HashSet<int> ShedRooms = new HashSet<int>();

		// Token: 0x040001E2 RID: 482
		private List<Entity> Inputs = new List<Entity>();

		// Token: 0x040001E3 RID: 483
		private List<Entity> Outputs = new List<Entity>();
	}
}
