using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200056D RID: 1389
	public class CleanViews : GenericSystemBase
	{
		// Token: 0x06001093 RID: 4243 RVA: 0x00045B30 File Offset: 0x00043D30
		protected override void OnUpdate()
		{
			CleanViews.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CleanViews.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.entrypoint = base.World.GetExistingSystem<RouterManager>().Entrypoint;
			ForEachLambdaJobDescription entities = base.Entities;
			CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities3 = base.Entities;
			CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2 <>c__DisplayClass_OnUpdate_LambdaJob3 = default(CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2);
			<>c__DisplayClass_OnUpdate_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery3 = this.<>OnUpdate_LambdaJob2_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst3 = CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob2_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2>(ref <>c__DisplayClass_OnUpdate_LambdaJob3, entityQuery3, s_RunWithoutJobSystemDelegateFieldNoBurst3);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob2_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x00045D0C File Offset: 0x00043F0C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CleanViews.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = CleanViews.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			this.<>OnUpdate_LambdaJob2_entityQuery = CleanViews.<>GetEntityQuery_ForOnUpdate_LambdaJob2_From(this);
			CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob2_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob2");
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x00045DA8 File Offset: 0x00043FA8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CRemoveView>(),
				ComponentType.ReadOnly<CLinkedView>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x00045E1C File Offset: 0x0004401C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CLinkedView>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CRequiresView>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00045EA4 File Offset: 0x000440A4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CRemoveView>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CLinkedView>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000DEF RID: 3567
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000DF0 RID: 3568
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000DF1 RID: 3569
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000DF2 RID: 3570
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x04000DF3 RID: 3571
		private EntityQuery <>OnUpdate_LambdaJob2_entityQuery;

		// Token: 0x04000DF4 RID: 3572
		private ProfilerMarker <>OnUpdate_LambdaJob2_profilerMarker;

		// Token: 0x0200056F RID: 1391
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600109D RID: 4253 RVA: 0x00045F54 File Offset: 0x00044154
			internal void OriginalLambdaBody(Entity entity, in CLinkedView linked_view)
			{
				IViewRouter viewRouter = this.entrypoint;
				if (viewRouter != null)
				{
					viewRouter.BroadcastUpdate<DestroyViewData>(linked_view, default(DestroyViewData), MessageType.DestroyView);
				}
				this.ecb.RemoveComponent<CLinkedView>(entity);
				this.ecb.RemoveComponent<CRemoveView>(entity);
			}

			// Token: 0x0600109E RID: 4254 RVA: 0x00045F9F File Offset: 0x0004419F
			public void ReadFromDisplayClass(ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				this.entrypoint = displayClass.entrypoint;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600109F RID: 4255 RVA: 0x00045FB9 File Offset: 0x000441B9
			public void WriteToDisplayClass(ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.entrypoint = this.entrypoint;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060010A0 RID: 4256 RVA: 0x00045FD4 File Offset: 0x000441D4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060010A1 RID: 4257 RVA: 0x00046018 File Offset: 0x00044218
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked_view.For(i));
				}
			}

			// Token: 0x060010A2 RID: 4258 RVA: 0x0004607C File Offset: 0x0004427C
			public void ScheduleTimeInitialize(CleanViews componentSystem, ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060010A3 RID: 4259 RVA: 0x00046094 File Offset: 0x00044294
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000DF7 RID: 3575
			public IViewRouter entrypoint;

			// Token: 0x04000DF8 RID: 3576
			public EntityCommandBuffer ecb;

			// Token: 0x04000DF9 RID: 3577
			private CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000DFA RID: 3578
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000DFB RID: 3579
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000570 RID: 1392
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060010A4 RID: 4260 RVA: 0x000460B5 File Offset: 0x000442B5
				public void ScheduleTimeInitialize(CleanViews componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060010A5 RID: 4261 RVA: 0x000460D4 File Offset: 0x000442D4
				public CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000DFC RID: 3580
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000DFD RID: 3581
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x02000571 RID: 1393
				public struct Runtimes
				{
					// Token: 0x04000DFE RID: 3582
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000DFF RID: 3583
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
				}
			}
		}

		// Token: 0x02000572 RID: 1394
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060010A6 RID: 4262 RVA: 0x0004611C File Offset: 0x0004431C
			internal void OriginalLambdaBody(Entity entity, in CLinkedView linked_view)
			{
				IViewRouter viewRouter = this.entrypoint;
				if (viewRouter != null)
				{
					viewRouter.BroadcastUpdate<DestroyViewData>(linked_view, default(DestroyViewData), MessageType.DestroyView);
				}
				this.ecb.RemoveComponent<CLinkedView>(entity);
			}

			// Token: 0x060010A7 RID: 4263 RVA: 0x0004615B File Offset: 0x0004435B
			public void ReadFromDisplayClass(ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				this.entrypoint = displayClass.entrypoint;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060010A8 RID: 4264 RVA: 0x00046175 File Offset: 0x00044375
			public void WriteToDisplayClass(ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.entrypoint = this.entrypoint;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060010A9 RID: 4265 RVA: 0x00046190 File Offset: 0x00044390
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060010AA RID: 4266 RVA: 0x000461D4 File Offset: 0x000443D4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked_view.For(i));
				}
			}

			// Token: 0x060010AB RID: 4267 RVA: 0x00046238 File Offset: 0x00044438
			public void ScheduleTimeInitialize(CleanViews componentSystem, ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060010AC RID: 4268 RVA: 0x00046250 File Offset: 0x00044450
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E00 RID: 3584
			public IViewRouter entrypoint;

			// Token: 0x04000E01 RID: 3585
			public EntityCommandBuffer ecb;

			// Token: 0x04000E02 RID: 3586
			private CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E03 RID: 3587
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E04 RID: 3588
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000573 RID: 1395
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060010AD RID: 4269 RVA: 0x00046271 File Offset: 0x00044471
				public void ScheduleTimeInitialize(CleanViews componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060010AE RID: 4270 RVA: 0x00046290 File Offset: 0x00044490
				public CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E05 RID: 3589
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000E06 RID: 3590
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x02000574 RID: 1396
				public struct Runtimes
				{
					// Token: 0x04000E07 RID: 3591
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000E08 RID: 3592
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
				}
			}
		}

		// Token: 0x02000575 RID: 1397
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob2 : IJobChunk
		{
			// Token: 0x060010AF RID: 4271 RVA: 0x000462D5 File Offset: 0x000444D5
			internal void OriginalLambdaBody(Entity entity)
			{
				this.ecb.RemoveComponent<CRemoveView>(entity);
			}

			// Token: 0x060010B0 RID: 4272 RVA: 0x000462E3 File Offset: 0x000444E3
			public void ReadFromDisplayClass(ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060010B1 RID: 4273 RVA: 0x000462F1 File Offset: 0x000444F1
			public void WriteToDisplayClass(ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060010B2 RID: 4274 RVA: 0x00046300 File Offset: 0x00044500
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060010B3 RID: 4275 RVA: 0x00046344 File Offset: 0x00044544
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i));
				}
			}

			// Token: 0x060010B4 RID: 4276 RVA: 0x00046399 File Offset: 0x00044599
			public void ScheduleTimeInitialize(CleanViews componentSystem, ref CleanViews.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060010B5 RID: 4277 RVA: 0x000463B4 File Offset: 0x000445B4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2 ptr = ref UnsafeUtility.AsRef<CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000E09 RID: 3593
			public EntityCommandBuffer ecb;

			// Token: 0x04000E0A RID: 3594
			private CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000E0B RID: 3595
			[NativeDisableUnsafePtrRestriction]
			private unsafe CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000E0C RID: 3596
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000576 RID: 1398
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060010B6 RID: 4278 RVA: 0x000463D5 File Offset: 0x000445D5
				public void ScheduleTimeInitialize(CleanViews componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060010B7 RID: 4279 RVA: 0x000463E4 File Offset: 0x000445E4
				public CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CleanViews.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000E0D RID: 3597
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x02000577 RID: 1399
				public struct Runtimes
				{
					// Token: 0x04000E0E RID: 3598
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;
				}
			}
		}
	}
}
