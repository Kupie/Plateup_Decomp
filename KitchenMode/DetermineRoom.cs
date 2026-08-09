using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020001B3 RID: 435
	[UpdateInGroup(typeof(DetermineEffectsGroup))]
	public class DetermineRoom : GameEffectSystemBase
	{
		// Token: 0x0600047D RID: 1149 RVA: 0x00013798 File Offset: 0x00011998
		protected override void Initialise()
		{
			base.Initialise();
			this.EffectAppliers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CAppliesEffect),
				typeof(CEffectRangeRoom),
				typeof(CPosition)
			});
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00013800 File Offset: 0x00011A00
		protected override void OnUpdate()
		{
			DetermineRoom.<>c__DisplayClass2_0 CS$<>8__locals1 = default(DetermineRoom.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.effectors = this.EffectAppliers.ToEntityArray(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.effectors.Dispose();
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x000138D0 File Offset: 0x00011AD0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineRoom.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00013908 File Offset: 0x00011B08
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

		// Token: 0x040003F2 RID: 1010
		private EntityQuery EffectAppliers;

		// Token: 0x040003F3 RID: 1011
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003F4 RID: 1012
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001B5 RID: 437
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000484 RID: 1156 RVA: 0x00013990 File Offset: 0x00011B90
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CAffectedBy> affected_by, in CPosition position)
			{
				for (int i = 0; i < this.effectors.Length; i++)
				{
					Entity entity = this.effectors[i];
					int room = this.<>4__this.TileManager.GetRoom(position);
					int room2 = this.<>4__this.TileManager.GetRoom(this._ComponentDataFromEntity_CPosition_0[entity]);
					if (room == room2)
					{
						affected_by.Add(entity);
					}
				}
			}

			// Token: 0x06000485 RID: 1157 RVA: 0x00013A0E File Offset: 0x00011C0E
			public void ReadFromDisplayClass(ref DetermineRoom.<>c__DisplayClass2_0 displayClass)
			{
				this.effectors = displayClass.effectors;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x06000486 RID: 1158 RVA: 0x00013A28 File Offset: 0x00011C28
			public void WriteToDisplayClass(ref DetermineRoom.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.effectors = this.effectors;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x06000487 RID: 1159 RVA: 0x00013A44 File Offset: 0x00011C44
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000488 RID: 1160 RVA: 0x00013A88 File Offset: 0x00011C88
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_affected_by.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x06000489 RID: 1161 RVA: 0x00013B03 File Offset: 0x00011D03
			public void ScheduleTimeInitialize(DetermineRoom componentSystem, ref DetermineRoom.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x0600048A RID: 1162 RVA: 0x00013B28 File Offset: 0x00011D28
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040003F7 RID: 1015
			public NativeArray<Entity> effectors;

			// Token: 0x040003F8 RID: 1016
			public DetermineRoom <>4__this;

			// Token: 0x040003F9 RID: 1017
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x040003FA RID: 1018
			private DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003FB RID: 1019
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003FC RID: 1020
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001B6 RID: 438
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600048B RID: 1163 RVA: 0x00013B49 File Offset: 0x00011D49
				public void ScheduleTimeInitialize(DetermineRoom componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_affected_by.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600048C RID: 1164 RVA: 0x00013B74 File Offset: 0x00011D74
				public DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineRoom.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_affected_by = this.forParameter_affected_by.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040003FD RID: 1021
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003FE RID: 1022
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_affected_by;

				// Token: 0x040003FF RID: 1023
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x020001B7 RID: 439
				public struct Runtimes
				{
					// Token: 0x04000400 RID: 1024
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000401 RID: 1025
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_affected_by;

					// Token: 0x04000402 RID: 1026
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}
		}
	}
}
