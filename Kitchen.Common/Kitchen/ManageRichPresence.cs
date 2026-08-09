using System;
using Kitchen.NetworkSupport;
using Platforms;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000340 RID: 832
	[UpdateInGroup(typeof(RichPresenceGroup), OrderFirst = true)]
	public class ManageRichPresence : GenericSystemBase
	{
		// Token: 0x060009D5 RID: 2517 RVA: 0x0002BBA8 File Offset: 0x00029DA8
		protected override void Initialise()
		{
			base.Initialise();
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
			this.RichPresence = base.GetEntityQuery(new ComponentType[] { typeof(CRichPresenceData) });
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0002BC0C File Offset: 0x00029E0C
		protected override void OnUpdate()
		{
			ManageRichPresence.<>c__DisplayClass3_0 CS$<>8__locals1 = default(ManageRichPresence.<>c__DisplayClass3_0);
			if (this.RichPresence.IsEmpty)
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CRichPresenceData),
					typeof(CRequiresView),
					typeof(CPosition),
					typeof(CPersistThroughSceneChanges)
				});
				base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.SteamRichPresence
				});
			}
			CS$<>8__locals1.players = this.Players.CalculateEntityCount();
			ForEachLambdaJobDescription entities = base.Entities;
			ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002BD8C File Offset: 0x00029F8C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ManageRichPresence.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002BDC4 File Offset: 0x00029FC4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CRichPresenceData>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040008D5 RID: 2261
		private EntityQuery Players;

		// Token: 0x040008D6 RID: 2262
		private EntityQuery RichPresence;

		// Token: 0x040008D7 RID: 2263
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040008D8 RID: 2264
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000342 RID: 834
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060009DC RID: 2524 RVA: 0x0002BE27 File Offset: 0x0002A027
			internal void OriginalLambdaBody(Entity entity, ref CRichPresenceData data)
			{
				data.Players = this.players;
				data.IsMultiplayer = NetworkHelpers.CurrentNetworkPermissions != NetworkPermissions.Private;
				data.Day = 0;
				data.IsInGame = false;
			}

			// Token: 0x060009DD RID: 2525 RVA: 0x0002BE54 File Offset: 0x0002A054
			public void ReadFromDisplayClass(ref ManageRichPresence.<>c__DisplayClass3_0 displayClass)
			{
				this.players = displayClass.players;
			}

			// Token: 0x060009DE RID: 2526 RVA: 0x0002BE62 File Offset: 0x0002A062
			public void WriteToDisplayClass(ref ManageRichPresence.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.players = this.players;
			}

			// Token: 0x060009DF RID: 2527 RVA: 0x0002BE70 File Offset: 0x0002A070
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060009E0 RID: 2528 RVA: 0x0002BEB4 File Offset: 0x0002A0B4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_data.For(i));
				}
			}

			// Token: 0x060009E1 RID: 2529 RVA: 0x0002BF18 File Offset: 0x0002A118
			public void ScheduleTimeInitialize(ManageRichPresence componentSystem, ref ManageRichPresence.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060009E2 RID: 2530 RVA: 0x0002BF30 File Offset: 0x0002A130
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040008DA RID: 2266
			public int players;

			// Token: 0x040008DB RID: 2267
			private ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040008DC RID: 2268
			[NativeDisableUnsafePtrRestriction]
			private unsafe ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040008DD RID: 2269
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000343 RID: 835
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060009E3 RID: 2531 RVA: 0x0002BF51 File Offset: 0x0002A151
				public void ScheduleTimeInitialize(ManageRichPresence componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_data.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060009E4 RID: 2532 RVA: 0x0002BF70 File Offset: 0x0002A170
				public ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ManageRichPresence.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_data = this.forParameter_data.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040008DE RID: 2270
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x040008DF RID: 2271
				private LambdaParameterValueProvider_IComponentData<CRichPresenceData> forParameter_data;

				// Token: 0x02000344 RID: 836
				public struct Runtimes
				{
					// Token: 0x040008E0 RID: 2272
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x040008E1 RID: 2273
					public LambdaParameterValueProvider_IComponentData<CRichPresenceData>.Runtime runtime_data;
				}
			}
		}
	}
}
