using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000389 RID: 905
	public static class PackSaveSpeedrun
	{
		// Token: 0x0200038A RID: 906
		public class Save : PackSaver<PackSaveSpeedrun.V1>
		{
			// Token: 0x06000A77 RID: 2679 RVA: 0x0002E02B File Offset: 0x0002C22B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200038B RID: 907
		public class LoadV1 : PackLoader<PackSaveSpeedrun.V1>
		{
			// Token: 0x06000A79 RID: 2681 RVA: 0x0002E03B File Offset: 0x0002C23B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200038C RID: 908
		[MessagePackObject(false)]
		[AutoUnionIndex(8)]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A7A RID: 2682 RVA: 0x0002E044 File Offset: 0x0002C244
			public bool Save(EntityManager em, Entity e)
			{
				SBestSpeedrun sbestSpeedrun;
				if (!em.RequireComponent(e, out sbestSpeedrun))
				{
					return false;
				}
				this.Year = sbestSpeedrun.Year;
				this.Week = sbestSpeedrun.Week;
				this.DurationMilliseconds = sbestSpeedrun.DurationMilliseconds;
				this.Percentile = sbestSpeedrun.Percentile;
				return true;
			}

			// Token: 0x06000A7B RID: 2683 RVA: 0x0002E090 File Offset: 0x0002C290
			public void Load(EntityManager em)
			{
				Entity entity = em.CreateEntity();
				em.AddComponent<CPersistThroughSceneChanges>(entity);
				em.AddComponentData<SBestSpeedrun>(entity, new SBestSpeedrun
				{
					Year = this.Year,
					Week = this.Week,
					DurationMilliseconds = this.DurationMilliseconds,
					Percentile = this.Percentile
				});
			}

			// Token: 0x04000954 RID: 2388
			[Key(0)]
			public int Year;

			// Token: 0x04000955 RID: 2389
			[Key(1)]
			public int Week;

			// Token: 0x04000956 RID: 2390
			[Key(2)]
			public int DurationMilliseconds;

			// Token: 0x04000957 RID: 2391
			[Key(3)]
			public float Percentile;
		}
	}
}
