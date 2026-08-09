using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000533 RID: 1331
	public class SpreadFire : GameSystemBase
	{
		// Token: 0x06000F30 RID: 3888 RVA: 0x00040B18 File Offset: 0x0003ED18
		protected override void Initialise()
		{
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
			{
				typeof(CIsOnFire),
				typeof(CPosition)
			}));
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00040B8C File Offset: 0x0003ED8C
		protected override void OnUpdate()
		{
			SpreadFire.<>c__DisplayClass2_0 CS$<>8__locals1 = default(SpreadFire.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			int num = this.Players.CalculateEntityCount();
			CS$<>8__locals1.player_factor = DifficultyHelpers.FireSpreadModifier(num);
			CS$<>8__locals1.extra_flammability = base.HasStatus(RestaurantStatus.HeatFlammableMesses);
			ForEachLambdaJobDescription entities = base.Entities;
			SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00040C98 File Offset: 0x0003EE98
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SpreadFire.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00040CD0 File Offset: 0x0003EED0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CIsOnFire>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000E7B RID: 3707
		private EntityQuery Players;

		// Token: 0x04000E7C RID: 3708
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000E7D RID: 3709
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000535 RID: 1333
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000F37 RID: 3895 RVA: 0x00040D58 File Offset: 0x0003EF58
			internal void OriginalLambdaBody(Entity e, in CPosition pos)
			{
				int room = this.<>4__this.TileManager.GetRoom(pos);
				foreach (LayoutPosition layoutPosition in LayoutHelpers.AllNearby)
				{
					Vector3 vector = layoutPosition + pos;
					Entity primaryOccupant = this.<>4__this.TileManager.GetPrimaryOccupant(vector);
					if (this.<>4__this.EntityManager.HasComponent<CAppliance>(primaryOccupant) && this.<>4__this.EntityManager.HasComponent<CIsInteractive>(primaryOccupant) && (!this.<>4__this.EntityManager.HasComponent<CFireImmune>(primaryOccupant) || (this.extra_flammability && this.<>4__this.Has<CMess>(primaryOccupant))) && !this.<>4__this.EntityManager.HasComponent<CIsOnFire>(primaryOccupant) && (this.<>4__this.TileManager.GetRoom(vector) == room || (this.extra_flammability && this.<>4__this.TileManager.CanReach(pos, vector, false))))
					{
						double num = ((this.extra_flammability || this.<>4__this.EntityManager.HasComponent<CHighlyFlammable>(primaryOccupant)) ? 0.1 : 0.02);
						if ((double)global::UnityEngine.Random.value < num * (double)this.dt * (double)this.player_factor)
						{
							this.ecb.AddComponent<CIsOnFire>(primaryOccupant);
						}
					}
				}
			}

			// Token: 0x06000F38 RID: 3896 RVA: 0x00040F20 File Offset: 0x0003F120
			public void ReadFromDisplayClass(ref SpreadFire.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.extra_flammability = displayClass.extra_flammability;
				this.dt = displayClass.dt;
				this.player_factor = displayClass.player_factor;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000F39 RID: 3897 RVA: 0x00040F5E File Offset: 0x0003F15E
			public void WriteToDisplayClass(ref SpreadFire.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.extra_flammability = this.extra_flammability;
				displayClass.dt = this.dt;
				displayClass.player_factor = this.player_factor;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000F3A RID: 3898 RVA: 0x00040F9C File Offset: 0x0003F19C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000F3B RID: 3899 RVA: 0x00040FE0 File Offset: 0x0003F1E0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000F3C RID: 3900 RVA: 0x00041044 File Offset: 0x0003F244
			public void ScheduleTimeInitialize(SpreadFire componentSystem, ref SpreadFire.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000F3D RID: 3901 RVA: 0x0004105C File Offset: 0x0003F25C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E83 RID: 3715
			public SpreadFire <>4__this;

			// Token: 0x04000E84 RID: 3716
			public bool extra_flammability;

			// Token: 0x04000E85 RID: 3717
			public float dt;

			// Token: 0x04000E86 RID: 3718
			public float player_factor;

			// Token: 0x04000E87 RID: 3719
			public EntityCommandBuffer ecb;

			// Token: 0x04000E88 RID: 3720
			private SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E89 RID: 3721
			[NativeDisableUnsafePtrRestriction]
			private unsafe SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E8A RID: 3722
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000536 RID: 1334
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000F3E RID: 3902 RVA: 0x0004107D File Offset: 0x0003F27D
				public void ScheduleTimeInitialize(SpreadFire componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000F3F RID: 3903 RVA: 0x0004109C File Offset: 0x0003F29C
				public SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SpreadFire.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E8B RID: 3723
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000E8C RID: 3724
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000537 RID: 1335
				public struct Runtimes
				{
					// Token: 0x04000E8D RID: 3725
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000E8E RID: 3726
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
