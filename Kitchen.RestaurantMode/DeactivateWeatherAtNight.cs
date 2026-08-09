using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002C3 RID: 707
	public class DeactivateWeatherAtNight : NightSystem
	{
		// Token: 0x06000879 RID: 2169 RVA: 0x0002973C File Offset: 0x0002793C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000297BC File Offset: 0x000279BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DeactivateWeatherAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x000297F4 File Offset: 0x000279F4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<SWeatherPrecipitation>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000722 RID: 1826
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000723 RID: 1827
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002C5 RID: 709
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000880 RID: 2176 RVA: 0x00029863 File Offset: 0x00027A63
			internal void OriginalLambdaBody(Entity e, ref SWeatherPrecipitation weather)
			{
				weather.IsActive = false;
			}

			// Token: 0x06000881 RID: 2177 RVA: 0x0002986C File Offset: 0x00027A6C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000882 RID: 2178 RVA: 0x000298B0 File Offset: 0x00027AB0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_weather.For(i));
				}
			}

			// Token: 0x06000883 RID: 2179 RVA: 0x00029914 File Offset: 0x00027B14
			public void ScheduleTimeInitialize(DeactivateWeatherAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000884 RID: 2180 RVA: 0x00029928 File Offset: 0x00027B28
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000726 RID: 1830
			private DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000727 RID: 1831
			[NativeDisableUnsafePtrRestriction]
			private unsafe DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000728 RID: 1832
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002C6 RID: 710
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000885 RID: 2181 RVA: 0x00029949 File Offset: 0x00027B49
				public void ScheduleTimeInitialize(DeactivateWeatherAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_weather.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000886 RID: 2182 RVA: 0x00029968 File Offset: 0x00027B68
				public DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DeactivateWeatherAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_weather = this.forParameter_weather.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000729 RID: 1833
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400072A RID: 1834
				private LambdaParameterValueProvider_IComponentData<SWeatherPrecipitation> forParameter_weather;

				// Token: 0x020002C7 RID: 711
				public struct Runtimes
				{
					// Token: 0x0400072B RID: 1835
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400072C RID: 1836
					public LambdaParameterValueProvider_IComponentData<SWeatherPrecipitation>.Runtime runtime_weather;
				}
			}
		}
	}
}
