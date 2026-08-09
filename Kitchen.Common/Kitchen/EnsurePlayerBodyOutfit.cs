using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000353 RID: 851
	public class EnsurePlayerBodyOutfit : GenericSystemBase
	{
		// Token: 0x06000A00 RID: 2560 RVA: 0x0002C5FC File Offset: 0x0002A7FC
		protected override void OnUpdate()
		{
			this.FindDefaultCosmetic();
			ForEachLambdaJobDescription entities = base.Entities;
			EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0002C680 File Offset: 0x0002A880
		private void FindDefaultCosmetic()
		{
			if (this.DefaultCosmetic != null)
			{
				return;
			}
			foreach (PlayerCosmetic playerCosmetic in GameData.Main.Get<PlayerCosmetic>())
			{
				if (playerCosmetic.IsDefault && playerCosmetic.CosmeticType == CosmeticType.Outfit)
				{
					this.DefaultCosmetic = playerCosmetic;
					break;
				}
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0002C718 File Offset: 0x0002A918
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = EnsurePlayerBodyOutfit.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0002C750 File Offset: 0x0002A950
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CPlayer>(),
				ComponentType.ReadWrite<CPlayerCosmetics>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000905 RID: 2309
		private PlayerCosmetic DefaultCosmetic;

		// Token: 0x04000906 RID: 2310
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000907 RID: 2311
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000354 RID: 852
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000A06 RID: 2566 RVA: 0x0002C7C3 File Offset: 0x0002A9C3
			public void OriginalLambdaBody(Entity e, ref CPlayerCosmetics cosmetics)
			{
				this.hostInstance.<OnUpdate>b__1_0(e, ref cosmetics);
			}

			// Token: 0x06000A07 RID: 2567 RVA: 0x0002C7D8 File Offset: 0x0002A9D8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000A08 RID: 2568 RVA: 0x0002C81C File Offset: 0x0002AA1C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_cosmetics.For(i));
				}
			}

			// Token: 0x06000A09 RID: 2569 RVA: 0x0002C880 File Offset: 0x0002AA80
			public void ScheduleTimeInitialize(EnsurePlayerBodyOutfit componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000A0A RID: 2570 RVA: 0x0002C898 File Offset: 0x0002AA98
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000908 RID: 2312
			public EnsurePlayerBodyOutfit hostInstance;

			// Token: 0x04000909 RID: 2313
			private EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400090A RID: 2314
			[NativeDisableUnsafePtrRestriction]
			private unsafe EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400090B RID: 2315
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000355 RID: 853
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000A0B RID: 2571 RVA: 0x0002C8B9 File Offset: 0x0002AAB9
				public void ScheduleTimeInitialize(EnsurePlayerBodyOutfit componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cosmetics.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000A0C RID: 2572 RVA: 0x0002C8D8 File Offset: 0x0002AAD8
				public EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new EnsurePlayerBodyOutfit.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_cosmetics = this.forParameter_cosmetics.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400090C RID: 2316
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400090D RID: 2317
				private LambdaParameterValueProvider_IComponentData<CPlayerCosmetics> forParameter_cosmetics;

				// Token: 0x02000356 RID: 854
				public struct Runtimes
				{
					// Token: 0x0400090E RID: 2318
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400090F RID: 2319
					public LambdaParameterValueProvider_IComponentData<CPlayerCosmetics>.Runtime runtime_cosmetics;
				}
			}
		}
	}
}
