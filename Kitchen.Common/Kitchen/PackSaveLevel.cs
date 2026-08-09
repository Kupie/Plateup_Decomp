using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000381 RID: 897
	[Serializable]
	public static class PackSaveLevel
	{
		// Token: 0x02000382 RID: 898
		public class Save : PackSaver<PackSaveLevel.V1>
		{
			// Token: 0x06000A6A RID: 2666 RVA: 0x0002DE5A File Offset: 0x0002C05A
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000383 RID: 899
		public class LoadV1 : PackLoader<PackSaveLevel.V1>
		{
			// Token: 0x06000A6C RID: 2668 RVA: 0x0002DE6A File Offset: 0x0002C06A
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000384 RID: 900
		[AutoUnionIndex(2)]
		[MessagePackObject(false)]
		[Serializable]
		public struct V1 : IPackSaveObject, ISaveObject, IProgress
		{
			// Token: 0x06000A6D RID: 2669 RVA: 0x0002DE74 File Offset: 0x0002C074
			public bool Save(EntityManager em, Entity e)
			{
				SPlayerLevel splayerLevel;
				if (!em.RequireComponent(e, out splayerLevel))
				{
					return false;
				}
				this.Level = splayerLevel.Level;
				this.ExpProgress = splayerLevel.ExpProgress;
				return true;
			}

			// Token: 0x06000A6E RID: 2670 RVA: 0x0002DEA8 File Offset: 0x0002C0A8
			public void Load(EntityManager em)
			{
				Entity entity = em.CreateEntity();
				em.AddComponent<CPersistThroughSceneChanges>(entity);
				em.AddComponentData<SPlayerLevel>(entity, new SPlayerLevel
				{
					Level = this.Level,
					ExpProgress = this.ExpProgress
				});
			}

			// Token: 0x06000A6F RID: 2671 RVA: 0x0002DEF4 File Offset: 0x0002C0F4
			public ProgressInfo Progress()
			{
				return new ProgressInfo
				{
					Level = this.Level,
					Exp = this.ExpProgress
				};
			}

			// Token: 0x0400094D RID: 2381
			[Key(0)]
			public int Level;

			// Token: 0x0400094E RID: 2382
			[Key(1)]
			public int ExpProgress;
		}
	}
}
