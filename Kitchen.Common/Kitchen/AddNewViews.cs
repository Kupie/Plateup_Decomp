using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000564 RID: 1380
	public class AddNewViews : ViewSystemBase
	{
		// Token: 0x06001076 RID: 4214 RVA: 0x000452C0 File Offset: 0x000434C0
		protected override void Initialise()
		{
			base.Initialise();
			this.NeedsRefresh = base.GetEntityQuery(new ComponentType[] { typeof(CRefreshView) });
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x000452F0 File Offset: 0x000434F0
		protected override void OnUpdate()
		{
			AddNewViews.<>c__DisplayClass3_0 CS$<>8__locals1 = default(AddNewViews.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			base.EntityManager.RemoveComponent<CRefreshView>(this.NeedsRefresh);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x00045474 File Offset: 0x00043674
		private ViewIdentifier GetNewIdentifier()
		{
			return new ViewIdentifier
			{
				Identifier = AddNewViews.LastAssignedID++
			};
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x000454A8 File Offset: 0x000436A8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AddNewViews.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = AddNewViews.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00045518 File Offset: 0x00043718
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CRequiresView>() };
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CHideView>(),
				ComponentType.ReadWrite<CRemoveView>(),
				ComponentType.ReadWrite<CLinkedView>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x000455C0 File Offset: 0x000437C0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CRequiresView>(),
				ComponentType.ReadOnly<CLinkedView>()
			};
			entityQueryDesc.Any = new ComponentType[] { ComponentType.ReadWrite<CRefreshView>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000DD2 RID: 3538
		private EntityQuery NeedsRefresh;

		// Token: 0x04000DD3 RID: 3539
		private static int LastAssignedID = 100;

		// Token: 0x04000DD4 RID: 3540
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000DD5 RID: 3541
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000DD6 RID: 3542
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000DD7 RID: 3543
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000566 RID: 1382
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001081 RID: 4225 RVA: 0x00045680 File Offset: 0x00043880
			internal void OriginalLambdaBody(Entity entity, in CRequiresView view_req)
			{
				ViewIdentifier newIdentifier = this.<>4__this.GetNewIdentifier();
				this.<>4__this.SendUpdate<CreateViewData>(newIdentifier, new CreateViewData
				{
					ViewMode = view_req.ViewMode,
					ViewType = view_req.Type
				}, MessageType.CreateView, 0);
				this.ecb.AddComponent<CLinkedView>(entity, new CLinkedView
				{
					Identifier = newIdentifier
				});
			}

			// Token: 0x06001082 RID: 4226 RVA: 0x000456E7 File Offset: 0x000438E7
			public void ReadFromDisplayClass(ref AddNewViews.<>c__DisplayClass3_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06001083 RID: 4227 RVA: 0x00045701 File Offset: 0x00043901
			public void WriteToDisplayClass(ref AddNewViews.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06001084 RID: 4228 RVA: 0x0004571C File Offset: 0x0004391C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001085 RID: 4229 RVA: 0x00045760 File Offset: 0x00043960
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_view_req.For(i));
				}
			}

			// Token: 0x06001086 RID: 4230 RVA: 0x000457C4 File Offset: 0x000439C4
			public void ScheduleTimeInitialize(AddNewViews componentSystem, ref AddNewViews.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06001087 RID: 4231 RVA: 0x000457DC File Offset: 0x000439DC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000DDA RID: 3546
			public AddNewViews <>4__this;

			// Token: 0x04000DDB RID: 3547
			public EntityCommandBuffer ecb;

			// Token: 0x04000DDC RID: 3548
			private AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000DDD RID: 3549
			[NativeDisableUnsafePtrRestriction]
			private unsafe AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000DDE RID: 3550
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000567 RID: 1383
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001088 RID: 4232 RVA: 0x000457FD File Offset: 0x000439FD
				public void ScheduleTimeInitialize(AddNewViews componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_view_req.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06001089 RID: 4233 RVA: 0x0004581C File Offset: 0x00043A1C
				public AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_view_req = this.forParameter_view_req.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000DDF RID: 3551
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000DE0 RID: 3552
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CRequiresView> forParameter_view_req;

				// Token: 0x02000568 RID: 1384
				public struct Runtimes
				{
					// Token: 0x04000DE1 RID: 3553
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000DE2 RID: 3554
					public LambdaParameterValueProvider_IComponentData<CRequiresView>.Runtime runtime_view_req;
				}
			}
		}

		// Token: 0x02000569 RID: 1385
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x0600108A RID: 4234 RVA: 0x00045864 File Offset: 0x00043A64
			internal void OriginalLambdaBody(Entity entity, in CRequiresView view_req, in CLinkedView view)
			{
				this.<>4__this.SendUpdate<CreateViewData>(view.Identifier, new CreateViewData
				{
					ViewMode = view_req.ViewMode,
					ViewType = view_req.Type,
					IsRedraw = true
				}, MessageType.CreateView, 0);
				foreach (ComponentSystemBase componentSystemBase in this.<>4__this.World.Systems)
				{
					ViewSystemBase viewSystemBase = componentSystemBase as ViewSystemBase;
					if (viewSystemBase != null)
					{
						viewSystemBase.Rebroadcast(view.Identifier);
					}
				}
				CMaintainInView cmaintainInView;
				if (this.<>4__this.EntityManager.RequireComponent(entity, out cmaintainInView))
				{
					this.<>4__this.SendUpdate<MaintainInViewData>(view.Identifier, new MaintainInViewData
					{
						ShouldMaintain = true,
						Radius = cmaintainInView.Radius + 0.5f
					}, MessageType.MaintainInBounds, 0);
				}
				this.ecb.AddComponent<CLinkedView>(entity, new CLinkedView
				{
					Identifier = view.Identifier
				});
			}

			// Token: 0x0600108B RID: 4235 RVA: 0x00045984 File Offset: 0x00043B84
			public void ReadFromDisplayClass(ref AddNewViews.<>c__DisplayClass3_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600108C RID: 4236 RVA: 0x0004599E File Offset: 0x00043B9E
			public void WriteToDisplayClass(ref AddNewViews.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600108D RID: 4237 RVA: 0x000459B8 File Offset: 0x00043BB8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600108E RID: 4238 RVA: 0x000459FC File Offset: 0x00043BFC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_view_req.For(i), runtimes.runtime_view.For(i));
				}
			}

			// Token: 0x0600108F RID: 4239 RVA: 0x00045A6F File Offset: 0x00043C6F
			public void ScheduleTimeInitialize(AddNewViews componentSystem, ref AddNewViews.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06001090 RID: 4240 RVA: 0x00045A88 File Offset: 0x00043C88
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000DE3 RID: 3555
			public AddNewViews <>4__this;

			// Token: 0x04000DE4 RID: 3556
			public EntityCommandBuffer ecb;

			// Token: 0x04000DE5 RID: 3557
			private AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000DE6 RID: 3558
			[NativeDisableUnsafePtrRestriction]
			private unsafe AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000DE7 RID: 3559
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200056A RID: 1386
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001091 RID: 4241 RVA: 0x00045AA9 File Offset: 0x00043CA9
				public void ScheduleTimeInitialize(AddNewViews componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_view_req.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06001092 RID: 4242 RVA: 0x00045AD4 File Offset: 0x00043CD4
				public AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AddNewViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_view_req = this.forParameter_view_req.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000DE8 RID: 3560
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000DE9 RID: 3561
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CRequiresView> forParameter_view_req;

				// Token: 0x04000DEA RID: 3562
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

				// Token: 0x0200056B RID: 1387
				public struct Runtimes
				{
					// Token: 0x04000DEB RID: 3563
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000DEC RID: 3564
					public LambdaParameterValueProvider_IComponentData<CRequiresView>.Runtime runtime_view_req;

					// Token: 0x04000DED RID: 3565
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
				}
			}
		}
	}
}
