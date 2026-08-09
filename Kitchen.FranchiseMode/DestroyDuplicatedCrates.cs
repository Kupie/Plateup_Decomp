using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200003D RID: 61
	public class DestroyDuplicatedCrates : FranchiseSystem
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x000054D4 File Offset: 0x000036D4
		protected override void OnUpdate()
		{
			DestroyDuplicatedCrates.<>c__DisplayClass1_0 CS$<>8__locals1 = default(DestroyDuplicatedCrates.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			this.Positions.Clear();
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000055AF File Offset: 0x000037AF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyDuplicatedCrates.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000055E4 File Offset: 0x000037E4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCrate>(),
				ComponentType.ReadOnly<CCrateAppliance>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000094 RID: 148
		private HashSet<CPosition> Positions = new HashSet<CPosition>();

		// Token: 0x04000095 RID: 149
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000096 RID: 150
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200003F RID: 63
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060000CA RID: 202 RVA: 0x00005667 File Offset: 0x00003867
			internal void OriginalLambdaBody(Entity e, in CCrateAppliance appliance, in CPosition pos)
			{
				if (this.<>4__this.Positions.Contains(pos))
				{
					this.ecb.DestroyEntity(e);
					return;
				}
				this.<>4__this.Positions.Add(pos);
			}

			// Token: 0x060000CB RID: 203 RVA: 0x000056A5 File Offset: 0x000038A5
			public void ReadFromDisplayClass(ref DestroyDuplicatedCrates.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060000CC RID: 204 RVA: 0x000056BF File Offset: 0x000038BF
			public void WriteToDisplayClass(ref DestroyDuplicatedCrates.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060000CD RID: 205 RVA: 0x000056DC File Offset: 0x000038DC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060000CE RID: 206 RVA: 0x00005720 File Offset: 0x00003920
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x060000CF RID: 207 RVA: 0x00005793 File Offset: 0x00003993
			public void ScheduleTimeInitialize(DestroyDuplicatedCrates componentSystem, ref DestroyDuplicatedCrates.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060000D0 RID: 208 RVA: 0x000057AC File Offset: 0x000039AC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000099 RID: 153
			public DestroyDuplicatedCrates <>4__this;

			// Token: 0x0400009A RID: 154
			public EntityCommandBuffer ecb;

			// Token: 0x0400009B RID: 155
			private DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400009C RID: 156
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400009D RID: 157
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000040 RID: 64
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060000D1 RID: 209 RVA: 0x000057CD File Offset: 0x000039CD
				public void ScheduleTimeInitialize(DestroyDuplicatedCrates componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060000D2 RID: 210 RVA: 0x000057F8 File Offset: 0x000039F8
				public DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DestroyDuplicatedCrates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400009E RID: 158
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400009F RID: 159
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCrateAppliance> forParameter_appliance;

				// Token: 0x040000A0 RID: 160
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000041 RID: 65
				public struct Runtimes
				{
					// Token: 0x040000A1 RID: 161
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040000A2 RID: 162
					public LambdaParameterValueProvider_IComponentData<CCrateAppliance>.Runtime runtime_appliance;

					// Token: 0x040000A3 RID: 163
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
