using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001A7 RID: 423
	[UpdateInGroup(typeof(DetermineEffectsGroup))]
	public class DetermineDirectional : GameEffectSystemBase
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x00012EC8 File Offset: 0x000110C8
		protected override void Initialise()
		{
			base.Initialise();
			this.EffectAppliers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CAppliesEffect),
				typeof(CEffectRangeDirectional),
				typeof(CPosition)
			});
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00012F30 File Offset: 0x00011130
		protected override void OnUpdate()
		{
			DetermineDirectional.<>c__DisplayClass2_0 CS$<>8__locals1 = default(DetermineDirectional.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.effectors = this.EffectAppliers.ToEntityArray(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.effectors.Dispose();
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00013008 File Offset: 0x00011208
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineDirectional.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00013040 File Offset: 0x00011240
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAffectedBy>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040003D2 RID: 978
		private EntityQuery EffectAppliers;

		// Token: 0x040003D3 RID: 979
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003D4 RID: 980
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001A9 RID: 425
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000458 RID: 1112 RVA: 0x000130C8 File Offset: 0x000112C8
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CAffectedBy> affected_by, in CPosition position)
			{
				for (int i = 0; i < this.effectors.Length; i++)
				{
					Entity entity = this.effectors[i];
					CPosition cposition = this._ComponentDataFromEntity_CPosition_0[entity];
					Vector3 vector = cposition.Forward(1f) + cposition.Position;
					if ((position - vector).Chebyshev() <= 0.25f)
					{
						int room = this.<>4__this.TileManager.GetRoom(position);
						int room2 = this.<>4__this.TileManager.GetRoom(this._ComponentDataFromEntity_CPosition_0[entity]);
						if (room == room2)
						{
							affected_by.Add(entity);
						}
					}
				}
			}

			// Token: 0x06000459 RID: 1113 RVA: 0x00013191 File Offset: 0x00011391
			public void ReadFromDisplayClass(ref DetermineDirectional.<>c__DisplayClass2_0 displayClass)
			{
				this.effectors = displayClass.effectors;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x0600045A RID: 1114 RVA: 0x000131AB File Offset: 0x000113AB
			public void WriteToDisplayClass(ref DetermineDirectional.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.effectors = this.effectors;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x0600045B RID: 1115 RVA: 0x000131C8 File Offset: 0x000113C8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600045C RID: 1116 RVA: 0x0001320C File Offset: 0x0001140C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_affected_by.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x0600045D RID: 1117 RVA: 0x00013287 File Offset: 0x00011487
			public void ScheduleTimeInitialize(DetermineDirectional componentSystem, ref DetermineDirectional.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x0600045E RID: 1118 RVA: 0x000132AC File Offset: 0x000114AC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003D7 RID: 983
			public NativeArray<Entity> effectors;

			// Token: 0x040003D8 RID: 984
			public DetermineDirectional <>4__this;

			// Token: 0x040003D9 RID: 985
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x040003DA RID: 986
			private DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003DB RID: 987
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003DC RID: 988
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001AA RID: 426
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600045F RID: 1119 RVA: 0x000132CD File Offset: 0x000114CD
				public void ScheduleTimeInitialize(DetermineDirectional componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_affected_by.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000460 RID: 1120 RVA: 0x000132F8 File Offset: 0x000114F8
				public DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineDirectional.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_affected_by = this.forParameter_affected_by.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003DD RID: 989
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003DE RID: 990
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_affected_by;

				// Token: 0x040003DF RID: 991
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x020001AB RID: 427
				public struct Runtimes
				{
					// Token: 0x040003E0 RID: 992
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040003E1 RID: 993
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_affected_by;

					// Token: 0x040003E2 RID: 994
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}
		}
	}
}
