using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200062F RID: 1583
	public class FinishCarriedProcesses : GameSystemBase
	{
		// Token: 0x0600121A RID: 4634 RVA: 0x0004E4EB File Offset: 0x0004C6EB
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CItemUndergoingProcess) }));
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0004E51C File Offset: 0x0004C71C
		protected override void OnUpdate()
		{
			FinishCarriedProcesses.<>c__DisplayClass1_0 CS$<>8__locals1 = default(FinishCarriedProcesses.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			ForEachLambdaJobDescription entities = base.Entities;
			FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x0004E65C File Offset: 0x0004C85C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = FinishCarriedProcesses.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = FinishCarriedProcesses.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0004E6CC File Offset: 0x0004C8CC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemUndergoingProcess>(),
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0004E750 File Offset: 0x0004C950
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemUndergoingProcess>(),
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CStoredBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040011D4 RID: 4564
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040011D5 RID: 4565
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040011D6 RID: 4566
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040011D7 RID: 4567
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000631 RID: 1585
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001223 RID: 4643 RVA: 0x0004E7FC File Offset: 0x0004C9FC
			internal void OriginalLambdaBody(Entity e, ref CItemUndergoingProcess process, in CItem item_component, in CHeldBy holder)
			{
				if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(holder))
				{
					return;
				}
				if (process.Progress >= 0.9f && !process.IsBad && !process.IsBeingSplit)
				{
					process.Progress = 1f;
					process.IsSpecialFinish = true;
					return;
				}
				Item item;
				if (GameData.Main.TryGet<Item>(item_component.ID, out item, false) && item.AutomaticItemProcess.Process != null && item.AutomaticItemProcess.Process.ID == process.Process)
				{
					return;
				}
				this.ecb.RemoveComponent<CItemUndergoingProcess>(e);
			}

			// Token: 0x06001224 RID: 4644 RVA: 0x0004E8A1 File Offset: 0x0004CAA1
			public void ReadFromDisplayClass(ref FinishCarriedProcesses.<>c__DisplayClass1_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06001225 RID: 4645 RVA: 0x0004E8AF File Offset: 0x0004CAAF
			public void WriteToDisplayClass(ref FinishCarriedProcesses.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06001226 RID: 4646 RVA: 0x0004E8C0 File Offset: 0x0004CAC0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001227 RID: 4647 RVA: 0x0004E904 File Offset: 0x0004CB04
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_process.For(i), runtimes.runtime_item_component.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x06001228 RID: 4648 RVA: 0x0004E986 File Offset: 0x0004CB86
			public void ScheduleTimeInitialize(FinishCarriedProcesses componentSystem, ref FinishCarriedProcesses.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
			}

			// Token: 0x06001229 RID: 4649 RVA: 0x0004E9AC File Offset: 0x0004CBAC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040011DA RID: 4570
			public EntityCommandBuffer ecb;

			// Token: 0x040011DB RID: 4571
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040011DC RID: 4572
			private FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040011DD RID: 4573
			[NativeDisableUnsafePtrRestriction]
			private unsafe FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040011DE RID: 4574
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000632 RID: 1586
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600122A RID: 4650 RVA: 0x0004E9CD File Offset: 0x0004CBCD
				public void ScheduleTimeInitialize(FinishCarriedProcesses componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_item_component.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600122B RID: 4651 RVA: 0x0004EA04 File Offset: 0x0004CC04
				public FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item_component = this.forParameter_item_component.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040011DF RID: 4575
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040011E0 RID: 4576
				private LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess> forParameter_process;

				// Token: 0x040011E1 RID: 4577
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item_component;

				// Token: 0x040011E2 RID: 4578
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x02000633 RID: 1587
				public struct Runtimes
				{
					// Token: 0x040011E3 RID: 4579
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040011E4 RID: 4580
					public LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess>.Runtime runtime_process;

					// Token: 0x040011E5 RID: 4581
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item_component;

					// Token: 0x040011E6 RID: 4582
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
				}
			}
		}

		// Token: 0x02000634 RID: 1588
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x0600122C RID: 4652 RVA: 0x0004EA74 File Offset: 0x0004CC74
			internal void OriginalLambdaBody(Entity e, ref CItemUndergoingProcess process, in CItem item_component, in CStoredBy holder)
			{
				if (!this._ComponentDataFromEntity_CPlayer_0.HasComponent(holder) && !this._ComponentDataFromEntity_CEquippableTool_1.HasComponent(holder))
				{
					return;
				}
				Item item;
				if (GameData.Main.TryGet<Item>(item_component.ID, out item, false) && item.AutomaticItemProcess.Process != null && item.AutomaticItemProcess.Process.ID == process.Process)
				{
					return;
				}
				if (process.Progress < 0.9f || process.IsBad || process.IsBeingSplit)
				{
					this.ecb.RemoveComponent<CItemUndergoingProcess>(e);
					return;
				}
				process.Progress = 1f;
				process.IsSpecialFinish = true;
			}

			// Token: 0x0600122D RID: 4653 RVA: 0x0004EB33 File Offset: 0x0004CD33
			public void ReadFromDisplayClass(ref FinishCarriedProcesses.<>c__DisplayClass1_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600122E RID: 4654 RVA: 0x0004EB41 File Offset: 0x0004CD41
			public void WriteToDisplayClass(ref FinishCarriedProcesses.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600122F RID: 4655 RVA: 0x0004EB50 File Offset: 0x0004CD50
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001230 RID: 4656 RVA: 0x0004EB94 File Offset: 0x0004CD94
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_process.For(i), runtimes.runtime_item_component.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x06001231 RID: 4657 RVA: 0x0004EC16 File Offset: 0x0004CE16
			public void ScheduleTimeInitialize(FinishCarriedProcesses componentSystem, ref FinishCarriedProcesses.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPlayer_0 = componentSystem.GetComponentDataFromEntity<CPlayer>(true);
				this._ComponentDataFromEntity_CEquippableTool_1 = componentSystem.GetComponentDataFromEntity<CEquippableTool>(true);
			}

			// Token: 0x06001232 RID: 4658 RVA: 0x0004EC48 File Offset: 0x0004CE48
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040011E7 RID: 4583
			public EntityCommandBuffer ecb;

			// Token: 0x040011E8 RID: 4584
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPlayer> _ComponentDataFromEntity_CPlayer_0;

			// Token: 0x040011E9 RID: 4585
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CEquippableTool> _ComponentDataFromEntity_CEquippableTool_1;

			// Token: 0x040011EA RID: 4586
			private FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040011EB RID: 4587
			[NativeDisableUnsafePtrRestriction]
			private unsafe FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040011EC RID: 4588
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000635 RID: 1589
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001233 RID: 4659 RVA: 0x0004EC69 File Offset: 0x0004CE69
				public void ScheduleTimeInitialize(FinishCarriedProcesses componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_item_component.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06001234 RID: 4660 RVA: 0x0004ECA0 File Offset: 0x0004CEA0
				public FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FinishCarriedProcesses.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_item_component = this.forParameter_item_component.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040011ED RID: 4589
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040011EE RID: 4590
				private LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess> forParameter_process;

				// Token: 0x040011EF RID: 4591
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item_component;

				// Token: 0x040011F0 RID: 4592
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CStoredBy> forParameter_holder;

				// Token: 0x02000636 RID: 1590
				public struct Runtimes
				{
					// Token: 0x040011F1 RID: 4593
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040011F2 RID: 4594
					public LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess>.Runtime runtime_process;

					// Token: 0x040011F3 RID: 4595
					public LambdaParameterValueProvider_IComponentData<CItem>.Runtime runtime_item_component;

					// Token: 0x040011F4 RID: 4596
					public LambdaParameterValueProvider_IComponentData<CStoredBy>.Runtime runtime_holder;
				}
			}
		}
	}
}
