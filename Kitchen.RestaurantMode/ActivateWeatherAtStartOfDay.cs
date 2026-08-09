using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002BE RID: 702
	public class ActivateWeatherAtStartOfDay : StartOfDaySystem
	{
		// Token: 0x0600086B RID: 2155 RVA: 0x000294BC File Offset: 0x000276BC
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0002953C File Offset: 0x0002773C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ActivateWeatherAtStartOfDay.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00029574 File Offset: 0x00027774
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<SWeatherPrecipitation>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000717 RID: 1815
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000718 RID: 1816
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002C0 RID: 704
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000872 RID: 2162 RVA: 0x000295E3 File Offset: 0x000277E3
			internal void OriginalLambdaBody(Entity e, ref SWeatherPrecipitation weather)
			{
				weather.IsActive = global::UnityEngine.Random.value < 0.5f;
			}

			// Token: 0x06000873 RID: 2163 RVA: 0x000295F8 File Offset: 0x000277F8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000874 RID: 2164 RVA: 0x0002963C File Offset: 0x0002783C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_weather.For(i));
				}
			}

			// Token: 0x06000875 RID: 2165 RVA: 0x000296A0 File Offset: 0x000278A0
			public void ScheduleTimeInitialize(ActivateWeatherAtStartOfDay componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000876 RID: 2166 RVA: 0x000296B4 File Offset: 0x000278B4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400071B RID: 1819
			private ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400071C RID: 1820
			[NativeDisableUnsafePtrRestriction]
			private unsafe ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400071D RID: 1821
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002C1 RID: 705
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000877 RID: 2167 RVA: 0x000296D5 File Offset: 0x000278D5
				public void ScheduleTimeInitialize(ActivateWeatherAtStartOfDay componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_weather.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000878 RID: 2168 RVA: 0x000296F4 File Offset: 0x000278F4
				public ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ActivateWeatherAtStartOfDay.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_weather = this.forParameter_weather.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400071E RID: 1822
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400071F RID: 1823
				private LambdaParameterValueProvider_IComponentData<SWeatherPrecipitation> forParameter_weather;

				// Token: 0x020002C2 RID: 706
				public struct Runtimes
				{
					// Token: 0x04000720 RID: 1824
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000721 RID: 1825
					public LambdaParameterValueProvider_IComponentData<SWeatherPrecipitation>.Runtime runtime_weather;
				}
			}
		}
	}
}
