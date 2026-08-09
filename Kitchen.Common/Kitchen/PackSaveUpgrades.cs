using System;
using MessagePack;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200038D RID: 909
	public static class PackSaveUpgrades
	{
		// Token: 0x0200038E RID: 910
		public class Save : PackSaver<PackSaveUpgrades.V3>
		{
			// Token: 0x06000A7D RID: 2685 RVA: 0x0002E0FC File Offset: 0x0002C2FC
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200038F RID: 911
		public class LoadV3 : PackLoader<PackSaveUpgrades.V3>
		{
			// Token: 0x06000A7F RID: 2687 RVA: 0x0002E10C File Offset: 0x0002C30C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000390 RID: 912
		public class LoadV2 : PackLoader<PackSaveUpgrades.V2>
		{
			// Token: 0x06000A81 RID: 2689 RVA: 0x0002E11C File Offset: 0x0002C31C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000391 RID: 913
		public class LoadV1 : PackLoader<PackSaveUpgrades.V1>
		{
			// Token: 0x06000A83 RID: 2691 RVA: 0x0002E12C File Offset: 0x0002C32C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000392 RID: 914
		[AutoUnionIndex(10)]
		[MessagePackObject(false)]
		public struct V3 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A84 RID: 2692 RVA: 0x0002E134 File Offset: 0x0002C334
			public bool Save(EntityManager em, Entity e)
			{
				EntityContext entityContext = new EntityContext(em);
				CUpgrade cupgrade;
				if (!entityContext.Require<CUpgrade>(e, out cupgrade))
				{
					return false;
				}
				if (entityContext.Has<CPlant>(e))
				{
					return false;
				}
				this.ID = cupgrade.ID;
				this.IsFromLevel = cupgrade.IsFromLevel;
				CPersistentItemSlot cpersistentItemSlot;
				this.Slot = (entityContext.Require<CPersistentItemSlot>(e, out cpersistentItemSlot) ? cpersistentItemSlot.SlotID : 0);
				return true;
			}

			// Token: 0x06000A85 RID: 2693 RVA: 0x0002E198 File Offset: 0x0002C398
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				entityContext.Set<CUpgrade>(entity, new CUpgrade
				{
					ID = this.ID,
					IsFromLevel = this.IsFromLevel
				});
				if (this.Slot != 0)
				{
					entityContext.Set<CPersistentItemSlot>(entity, new CPersistentItemSlot
					{
						SlotID = this.Slot
					});
				}
			}

			// Token: 0x04000958 RID: 2392
			[Key(0)]
			public int ID;

			// Token: 0x04000959 RID: 2393
			[Key(1)]
			public bool IsFromLevel;

			// Token: 0x0400095A RID: 2394
			[Key(2)]
			public int Slot;
		}

		// Token: 0x02000393 RID: 915
		[MessagePackObject(false)]
		[AutoUnionIndex(3)]
		public struct V2 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A86 RID: 2694 RVA: 0x0002E210 File Offset: 0x0002C410
			public bool Save(EntityManager em, Entity e)
			{
				EntityContext entityContext = new EntityContext(em);
				CUpgrade cupgrade;
				if (!entityContext.Require<CUpgrade>(e, out cupgrade))
				{
					return false;
				}
				this.ID = cupgrade.ID;
				this.IsFromLevel = cupgrade.IsFromLevel;
				CHeldBy cheldBy;
				CPosition cposition;
				if (entityContext.Require<CHeldBy>(e, out cheldBy) && entityContext.Require<CPosition>(cheldBy, out cposition))
				{
					this.Location = cposition;
					this.HasLocation = true;
					return true;
				}
				if (entityContext.Require<CPosition>(e, out cposition))
				{
					this.Location = cposition;
					this.HasLocation = true;
					return true;
				}
				return true;
			}

			// Token: 0x06000A87 RID: 2695 RVA: 0x0002E2A0 File Offset: 0x0002C4A0
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				entityContext.Set<CUpgrade>(entity, new CUpgrade
				{
					ID = this.ID,
					IsFromLevel = this.IsFromLevel
				});
				if (this.HasLocation)
				{
					entityContext.Set<CPersistentItemLocation>(entity, new CPersistentItemLocation
					{
						Position = this.Location
					});
				}
			}

			// Token: 0x0400095B RID: 2395
			[Key(0)]
			public int ID;

			// Token: 0x0400095C RID: 2396
			[Key(1)]
			public bool IsFromLevel;

			// Token: 0x0400095D RID: 2397
			[Key(2)]
			public Vector3 Location;

			// Token: 0x0400095E RID: 2398
			[Key(3)]
			public bool HasLocation;
		}

		// Token: 0x02000394 RID: 916
		[MessagePackObject(false)]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A88 RID: 2696 RVA: 0x0002E318 File Offset: 0x0002C518
			public bool Save(EntityManager em, Entity e)
			{
				EntityContext entityContext = new EntityContext(em);
				CUpgrade cupgrade;
				if (!entityContext.Require<CUpgrade>(e, out cupgrade))
				{
					return false;
				}
				this.ID = cupgrade.ID;
				this.IsFromLevel = cupgrade.IsFromLevel;
				CHeldBy cheldBy;
				CPosition cposition;
				if (entityContext.Require<CHeldBy>(e, out cheldBy) && entityContext.Require<CPosition>(cheldBy, out cposition))
				{
					this.Location = new SerializableVector3(cposition);
					this.HasLocation = true;
					return true;
				}
				if (entityContext.Require<CPosition>(e, out cposition))
				{
					this.Location = new SerializableVector3(cposition);
					this.HasLocation = true;
					return true;
				}
				return true;
			}

			// Token: 0x06000A89 RID: 2697 RVA: 0x0002E3B4 File Offset: 0x0002C5B4
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				entityContext.Set<CUpgrade>(entity, new CUpgrade
				{
					ID = this.ID,
					IsFromLevel = this.IsFromLevel
				});
				if (this.HasLocation)
				{
					entityContext.Set<CPosition>(entity, new CPosition(this.Location.ToVector3()));
				}
			}

			// Token: 0x0400095F RID: 2399
			[Key(0)]
			public int ID;

			// Token: 0x04000960 RID: 2400
			[Key(1)]
			public bool IsFromLevel;

			// Token: 0x04000961 RID: 2401
			[Key(2)]
			public SerializableVector3 Location;

			// Token: 0x04000962 RID: 2402
			[Key(3)]
			public bool HasLocation;
		}
	}
}
