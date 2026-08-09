using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000385 RID: 901
	public static class PackSavePlants
	{
		// Token: 0x02000386 RID: 902
		public class Save : PackSaver<PackSavePlants.V1>
		{
			// Token: 0x06000A71 RID: 2673 RVA: 0x0002DF2C File Offset: 0x0002C12C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000387 RID: 903
		public class LoadV1 : PackLoader<PackSavePlants.V1>
		{
			// Token: 0x06000A73 RID: 2675 RVA: 0x0002DF3C File Offset: 0x0002C13C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000388 RID: 904
		[AutoUnionIndex(11)]
		[MessagePackObject(false)]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A74 RID: 2676 RVA: 0x0002DF44 File Offset: 0x0002C144
			public bool Save(EntityManager em, Entity e)
			{
				EntityContext entityContext = new EntityContext(em);
				if (!entityContext.Has<CPersistThroughSceneChanges>(e))
				{
					return false;
				}
				if (!entityContext.Has<CPlant>(e))
				{
					return false;
				}
				this.Plant = new Optional<CPlant>(entityContext, e);
				this.Upgrade = new Optional<CUpgrade>(entityContext, e);
				this.Slot = new Optional<CPersistentItemSlot>(entityContext, e);
				this.Modifiers = new Optional<CModifiers>(entityContext, e);
				this.Seedling = new Optional<CSeedling>(entityContext, e);
				return true;
			}

			// Token: 0x06000A75 RID: 2677 RVA: 0x0002DFB4 File Offset: 0x0002C1B4
			public void Load(EntityManager em)
			{
				EntityContext entityContext = new EntityContext(em);
				Entity entity = entityContext.CreateEntity();
				entityContext.Add<CPersistThroughSceneChanges>(entity);
				this.Upgrade.Apply(entityContext, entity);
				this.Plant.Apply(entityContext, entity, default(CPlant));
				this.Slot.Apply(entityContext, entity);
				this.Modifiers.Apply(entityContext, entity);
				this.Seedling.Apply(entityContext, entity);
			}

			// Token: 0x0400094F RID: 2383
			[Key(0)]
			public Optional<CUpgrade> Upgrade;

			// Token: 0x04000950 RID: 2384
			[Key(1)]
			public Optional<CPersistentItemSlot> Slot;

			// Token: 0x04000951 RID: 2385
			[Key(2)]
			public Optional<CModifiers> Modifiers;

			// Token: 0x04000952 RID: 2386
			[Key(3)]
			public Optional<CSeedling> Seedling;

			// Token: 0x04000953 RID: 2387
			[Key(4)]
			public Optional<CPlant> Plant;
		}
	}
}
