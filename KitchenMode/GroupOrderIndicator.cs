using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003CF RID: 975
	public class GroupOrderIndicator : GameSystemBase
	{
		// Token: 0x06000A93 RID: 2707 RVA: 0x0002B6A0 File Offset: 0x000298A0
		protected override void OnUpdate()
		{
			GroupOrderIndicator.<>c__DisplayClass0_0 CS$<>8__locals1 = default(GroupOrderIndicator.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			SGameTime time = base.Time;
			CS$<>8__locals1.default_archetype = this.DefaultArchetype;
			ForEachLambdaJobDescription entities = base.Entities;
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities3 = base.Entities;
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2 <>c__DisplayClass_OnUpdate_LambdaJob3 = default(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2);
			<>c__DisplayClass_OnUpdate_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery3 = this.<>OnUpdate_LambdaJob2_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate3 = (JobsUtility.JobCompilerEnabled ? GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst : GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob2_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2>(ref <>c__DisplayClass_OnUpdate_LambdaJob3, entityQuery3, jobChunkRunWithoutJobSystemDelegate3);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob2_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities4 = base.Entities;
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3 <>c__DisplayClass_OnUpdate_LambdaJob4 = default(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3);
			<>c__DisplayClass_OnUpdate_LambdaJob4.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery4 = this.<>OnUpdate_LambdaJob3_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate4 = (JobsUtility.JobCompilerEnabled ? GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldBurst : GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob3_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3>(ref <>c__DisplayClass_OnUpdate_LambdaJob4, entityQuery4, jobChunkRunWithoutJobSystemDelegate4);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob3_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob4.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0002B960 File Offset: 0x00029B60
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupOrderIndicator.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = GroupOrderIndicator.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			this.<>OnUpdate_LambdaJob2_entityQuery = GroupOrderIndicator.<>GetEntityQuery_ForOnUpdate_LambdaJob2_From(this);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob2_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob2");
			this.<>OnUpdate_LambdaJob3_entityQuery = GroupOrderIndicator.<>GetEntityQuery_ForOnUpdate_LambdaJob3_From(this);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem);
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.s_RunWithoutJobSystemDelegateFieldNoBurst);
			this.<>OnUpdate_LambdaJob3_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob3");
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0002BA64 File Offset: 0x00029C64
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CWaitingForItem>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CAssignedTable>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CHasItemCollectionIndicator>() };
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<CGroupAwaitingOrder>(),
				ComponentType.ReadWrite<CGroupAwaitingExtra>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0002BB40 File Offset: 0x00029D40
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CInterfaceOf>(),
				ComponentType.ReadOnly<CDisplayedItem>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0002BBB4 File Offset: 0x00029DB4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCustomerGroup>(),
				ComponentType.ReadOnly<CHasItemCollectionIndicator>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0002BC28 File Offset: 0x00029E28
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob3_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CWaitingForItem>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CHasItemCollectionIndicator>()
			};
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<CGroupAwaitingOrder>(),
				ComponentType.ReadWrite<CGroupAwaitingExtra>(),
				ComponentType.ReadWrite<CGroupEating>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0002BCEE File Offset: 0x00029EEE
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob0_RunWithoutJobSystem_00000865$BurstDirectCall()
		{
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.Initialize();
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0002BCF5 File Offset: 0x00029EF5
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob1_RunWithoutJobSystem_0000086E$BurstDirectCall()
		{
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.Initialize();
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0002BCFC File Offset: 0x00029EFC
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob2_RunWithoutJobSystem_00000877$BurstDirectCall()
		{
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.Initialize();
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0002BD03 File Offset: 0x00029F03
		public static void Initialize$<>c__DisplayClass_OnUpdate_LambdaJob3_RunWithoutJobSystem_00000880$BurstDirectCall()
		{
			GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.Initialize();
		}

		// Token: 0x04000A19 RID: 2585
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000A1A RID: 2586
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000A1B RID: 2587
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000A1C RID: 2588
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x04000A1D RID: 2589
		private EntityQuery <>OnUpdate_LambdaJob2_entityQuery;

		// Token: 0x04000A1E RID: 2590
		private ProfilerMarker <>OnUpdate_LambdaJob2_profilerMarker;

		// Token: 0x04000A1F RID: 2591
		private EntityQuery <>OnUpdate_LambdaJob3_entityQuery;

		// Token: 0x04000A20 RID: 2592
		private ProfilerMarker <>OnUpdate_LambdaJob3_profilerMarker;

		// Token: 0x020003D1 RID: 977
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000AA3 RID: 2723 RVA: 0x0002BD48 File Offset: 0x00029F48
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CWaitingForItem> order, in DynamicBuffer<CGroupMember> members, in CAssignedTable table_set)
			{
				Entity entity = this.ecb.CreateEntity(this.default_archetype);
				this.ecb.AddBuffer<CDisplayedItem>(entity);
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CWaitingForItem> dynamicBuffer = order;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					DynamicBuffer<CGroupMember> dynamicBuffer2 = members;
					dynamicBuffer = order;
					CCustomerTablePlacement ccustomerTablePlacement = this._ComponentDataFromEntity_CCustomerTablePlacement_0[dynamicBuffer2[dynamicBuffer[num].MemberIndex]];
					Entity entity2 = entity;
					CDisplayedItem cdisplayedItem = default(CDisplayedItem);
					dynamicBuffer = order;
					cdisplayedItem.IsComplete = dynamicBuffer[num].Satisfied;
					dynamicBuffer = order;
					cdisplayedItem.Item = dynamicBuffer[num].Item;
					dynamicBuffer = order;
					cdisplayedItem.ItemID = dynamicBuffer[num].ItemID;
					cdisplayedItem.SeatPosition = ccustomerTablePlacement.SeatPosition;
					cdisplayedItem.TablePosition = ccustomerTablePlacement.TablePosition;
					dynamicBuffer = order;
					cdisplayedItem.IsSide = dynamicBuffer[num].IsSide;
					dynamicBuffer = order;
					bool flag;
					if (dynamicBuffer[num].ExtraRequested)
					{
						dynamicBuffer = order;
						flag = !dynamicBuffer[num].ExtraSatisfied;
					}
					else
					{
						flag = false;
					}
					cdisplayedItem.ShowExtra = flag;
					dynamicBuffer = order;
					cdisplayedItem.ExtraID = dynamicBuffer[num].Extra;
					dynamicBuffer = order;
					cdisplayedItem.IsSatisfiedBySharer = dynamicBuffer[num].SatisfiedBySharer;
					this.ecb.AppendToBuffer<CDisplayedItem>(entity2, cdisplayedItem);
					num++;
				}
				this.ecb.AddComponent<CInterfaceOf>(entity, new CInterfaceOf
				{
					Entity = e
				});
				this.ecb.AddComponent<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.ItemCollectionView
				});
				this.ecb.AddComponent<CPosition>(entity, this._ComponentDataFromEntity_CPosition_1[table_set]);
				this.ecb.AddComponent<CHasItemCollectionIndicator>(e, new CHasItemCollectionIndicator
				{
					Indicator = entity
				});
			}

			// Token: 0x06000AA4 RID: 2724 RVA: 0x0002BF58 File Offset: 0x0002A158
			public void ReadFromDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.default_archetype = displayClass.default_archetype;
			}

			// Token: 0x06000AA5 RID: 2725 RVA: 0x0002BF72 File Offset: 0x0002A172
			public void WriteToDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.default_archetype = this.default_archetype;
			}

			// Token: 0x06000AA6 RID: 2726 RVA: 0x0002BF8C File Offset: 0x0002A18C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000AA7 RID: 2727 RVA: 0x0002BFD0 File Offset: 0x0002A1D0
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CWaitingForItem> dynamicBuffer = runtimes.runtime_order.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer2 = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, in dynamicBuffer2, runtimes.runtime_table_set.For(i));
				}
			}

			// Token: 0x06000AA8 RID: 2728 RVA: 0x0002C062 File Offset: 0x0002A262
			public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem, ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CCustomerTablePlacement_0 = componentSystem.GetComponentDataFromEntity<CCustomerTablePlacement>(true);
				this._ComponentDataFromEntity_CPosition_1 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x06000AA9 RID: 2729 RVA: 0x0002C094 File Offset: 0x0002A294
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000AAA RID: 2730 RVA: 0x0002C0A0 File Offset: 0x0002A2A0
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A24 RID: 2596
			public EntityCommandBuffer ecb;

			// Token: 0x04000A25 RID: 2597
			public EntityArchetype default_archetype;

			// Token: 0x04000A26 RID: 2598
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CCustomerTablePlacement> _ComponentDataFromEntity_CCustomerTablePlacement_0;

			// Token: 0x04000A27 RID: 2599
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_1;

			// Token: 0x04000A28 RID: 2600
			private GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A29 RID: 2601
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A2A RID: 2602
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000A2B RID: 2603
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020003D2 RID: 978
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000AAB RID: 2731 RVA: 0x0002C0C1 File Offset: 0x0002A2C1
				public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_order.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table_set.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000AAC RID: 2732 RVA: 0x0002C0F8 File Offset: 0x0002A2F8
				public GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_order = this.forParameter_order.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table_set = this.forParameter_table_set.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A2C RID: 2604
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A2D RID: 2605
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem> forParameter_order;

				// Token: 0x04000A2E RID: 2606
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x04000A2F RID: 2607
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table_set;

				// Token: 0x020003D3 RID: 979
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000A30 RID: 2608
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A31 RID: 2609
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem>.Runtime runtime_order;

					// Token: 0x04000A32 RID: 2610
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;

					// Token: 0x04000A33 RID: 2611
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table_set;
				}
			}

			// Token: 0x020003D4 RID: 980
			// (Invoke) Token: 0x06000AAE RID: 2734
			public unsafe delegate void RunWithoutJobSystem_00000865$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020003D5 RID: 981
			internal static class RunWithoutJobSystem_00000865$BurstDirectCall
			{
				// Token: 0x06000AB1 RID: 2737 RVA: 0x0002C167 File Offset: 0x0002A367
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.Pointer == 0)
					{
						GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.DeferredCompilation, methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.Pointer;
				}

				// Token: 0x06000AB2 RID: 2738 RVA: 0x0002C194 File Offset: 0x0002A394
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000AB3 RID: 2739 RVA: 0x0002C1AC File Offset: 0x0002A3AC
				public unsafe static void Constructor()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000AB4 RID: 2740 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000AB5 RID: 2741 RVA: 0x0002C1BD File Offset: 0x0002A3BD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000865$BurstDirectCall()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.Constructor();
				}

				// Token: 0x06000AB6 RID: 2742 RVA: 0x0002C1C4 File Offset: 0x0002A3C4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem_00000865$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000A34 RID: 2612
				private static IntPtr Pointer;

				// Token: 0x04000A35 RID: 2613
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020003D6 RID: 982
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x06000AB7 RID: 2743 RVA: 0x0002C1F7 File Offset: 0x0002A3F7
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CInterfaceOf interface_of, in DynamicBuffer<CDisplayedItem> displayed_items)
			{
				if (!this._ComponentDataFromEntity_CHasItemCollectionIndicator_0.HasComponent(interface_of))
				{
					this.ecb.DestroyEntity(e);
				}
			}

			// Token: 0x06000AB8 RID: 2744 RVA: 0x0002C21E File Offset: 0x0002A41E
			public void ReadFromDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000AB9 RID: 2745 RVA: 0x0002C22C File Offset: 0x0002A42C
			public void WriteToDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000ABA RID: 2746 RVA: 0x0002C23C File Offset: 0x0002A43C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000ABB RID: 2747 RVA: 0x0002C280 File Offset: 0x0002A480
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CInterfaceOf ptr = ref runtimes.runtime_interface_of.For(i);
					DynamicBuffer<CDisplayedItem> dynamicBuffer = runtimes.runtime_displayed_items.For(i);
					this.OriginalLambdaBody(entity, in ptr, in dynamicBuffer);
				}
			}

			// Token: 0x06000ABC RID: 2748 RVA: 0x0002C2FB File Offset: 0x0002A4FB
			public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem, ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CHasItemCollectionIndicator_0 = componentSystem.GetComponentDataFromEntity<CHasItemCollectionIndicator>(true);
			}

			// Token: 0x06000ABD RID: 2749 RVA: 0x0002C320 File Offset: 0x0002A520
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000ABE RID: 2750 RVA: 0x0002C32C File Offset: 0x0002A52C
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[BurstCompile]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A36 RID: 2614
			public EntityCommandBuffer ecb;

			// Token: 0x04000A37 RID: 2615
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CHasItemCollectionIndicator> _ComponentDataFromEntity_CHasItemCollectionIndicator_0;

			// Token: 0x04000A38 RID: 2616
			private GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A39 RID: 2617
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A3A RID: 2618
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000A3B RID: 2619
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020003D7 RID: 983
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000ABF RID: 2751 RVA: 0x0002C34D File Offset: 0x0002A54D
				public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_interface_of.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_displayed_items.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000AC0 RID: 2752 RVA: 0x0002C378 File Offset: 0x0002A578
				public GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interface_of = this.forParameter_interface_of.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_displayed_items = this.forParameter_displayed_items.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A3C RID: 2620
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A3D RID: 2621
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_IComponentData<CInterfaceOf> forParameter_interface_of;

				// Token: 0x04000A3E RID: 2622
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CDisplayedItem> forParameter_displayed_items;

				// Token: 0x020003D8 RID: 984
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000A3F RID: 2623
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A40 RID: 2624
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CInterfaceOf>.Runtime runtime_interface_of;

					// Token: 0x04000A41 RID: 2625
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CDisplayedItem>.Runtime runtime_displayed_items;
				}
			}

			// Token: 0x020003D9 RID: 985
			// (Invoke) Token: 0x06000AC2 RID: 2754
			public unsafe delegate void RunWithoutJobSystem_0000086E$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020003DA RID: 986
			internal static class RunWithoutJobSystem_0000086E$BurstDirectCall
			{
				// Token: 0x06000AC5 RID: 2757 RVA: 0x0002C3D2 File Offset: 0x0002A5D2
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.Pointer == 0)
					{
						GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.DeferredCompilation, methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.Pointer;
				}

				// Token: 0x06000AC6 RID: 2758 RVA: 0x0002C400 File Offset: 0x0002A600
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000AC7 RID: 2759 RVA: 0x0002C418 File Offset: 0x0002A618
				public unsafe static void Constructor()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000AC8 RID: 2760 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000AC9 RID: 2761 RVA: 0x0002C429 File Offset: 0x0002A629
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_0000086E$BurstDirectCall()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.Constructor();
				}

				// Token: 0x06000ACA RID: 2762 RVA: 0x0002C430 File Offset: 0x0002A630
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem_0000086E$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000A42 RID: 2626
				private static IntPtr Pointer;

				// Token: 0x04000A43 RID: 2627
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020003DB RID: 987
		[BurstCompile]
		[DOTSCompilerGenerated]
		[NoAlias]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob2 : IJobChunk
		{
			// Token: 0x06000ACB RID: 2763 RVA: 0x0002C464 File Offset: 0x0002A664
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in CHasItemCollectionIndicator indicator)
			{
				if (this._ComponentDataFromEntity_CGroupAwaitingOrder_0.HasComponent(e) || this._ComponentDataFromEntity_CGroupAwaitingExtra_1.HasComponent(e))
				{
					return;
				}
				if (this._ComponentDataFromEntity_CGroupEating_2.HasComponent(e))
				{
					return;
				}
				this.ecb.DestroyEntity(indicator);
				this.ecb.RemoveComponent<CHasItemCollectionIndicator>(e);
			}

			// Token: 0x06000ACC RID: 2764 RVA: 0x0002C4C2 File Offset: 0x0002A6C2
			public void ReadFromDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000ACD RID: 2765 RVA: 0x0002C4D0 File Offset: 0x0002A6D0
			public void WriteToDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000ACE RID: 2766 RVA: 0x0002C4E0 File Offset: 0x0002A6E0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000ACF RID: 2767 RVA: 0x0002C524 File Offset: 0x0002A724
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_indicator.For(i));
				}
			}

			// Token: 0x06000AD0 RID: 2768 RVA: 0x0002C588 File Offset: 0x0002A788
			public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem, ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CGroupAwaitingOrder_0 = componentSystem.GetComponentDataFromEntity<CGroupAwaitingOrder>(true);
				this._ComponentDataFromEntity_CGroupAwaitingExtra_1 = componentSystem.GetComponentDataFromEntity<CGroupAwaitingExtra>(true);
				this._ComponentDataFromEntity_CGroupEating_2 = componentSystem.GetComponentDataFromEntity<CGroupEating>(true);
			}

			// Token: 0x06000AD1 RID: 2769 RVA: 0x0002C5C7 File Offset: 0x0002A7C7
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000AD2 RID: 2770 RVA: 0x0002C5D0 File Offset: 0x0002A7D0
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2 ptr = ref UnsafeUtility.AsRef<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A44 RID: 2628
			public EntityCommandBuffer ecb;

			// Token: 0x04000A45 RID: 2629
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupAwaitingOrder> _ComponentDataFromEntity_CGroupAwaitingOrder_0;

			// Token: 0x04000A46 RID: 2630
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CGroupAwaitingExtra> _ComponentDataFromEntity_CGroupAwaitingExtra_1;

			// Token: 0x04000A47 RID: 2631
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CGroupEating> _ComponentDataFromEntity_CGroupEating_2;

			// Token: 0x04000A48 RID: 2632
			private GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A49 RID: 2633
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A4A RID: 2634
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000A4B RID: 2635
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020003DC RID: 988
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000AD3 RID: 2771 RVA: 0x0002C5F1 File Offset: 0x0002A7F1
				public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000AD4 RID: 2772 RVA: 0x0002C610 File Offset: 0x0002A810
				public GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A4C RID: 2636
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A4D RID: 2637
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHasItemCollectionIndicator> forParameter_indicator;

				// Token: 0x020003DD RID: 989
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000A4E RID: 2638
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A4F RID: 2639
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHasItemCollectionIndicator>.Runtime runtime_indicator;
				}
			}

			// Token: 0x020003DE RID: 990
			// (Invoke) Token: 0x06000AD6 RID: 2774
			public unsafe delegate void RunWithoutJobSystem_00000877$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020003DF RID: 991
			internal static class RunWithoutJobSystem_00000877$BurstDirectCall
			{
				// Token: 0x06000AD9 RID: 2777 RVA: 0x0002C655 File Offset: 0x0002A855
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.Pointer == 0)
					{
						GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.DeferredCompilation, methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.Pointer;
				}

				// Token: 0x06000ADA RID: 2778 RVA: 0x0002C684 File Offset: 0x0002A884
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000ADB RID: 2779 RVA: 0x0002C69C File Offset: 0x0002A89C
				public unsafe static void Constructor()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000ADC RID: 2780 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000ADD RID: 2781 RVA: 0x0002C6AD File Offset: 0x0002A8AD
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000877$BurstDirectCall()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.Constructor();
				}

				// Token: 0x06000ADE RID: 2782 RVA: 0x0002C6B4 File Offset: 0x0002A8B4
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem_00000877$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000A50 RID: 2640
				private static IntPtr Pointer;

				// Token: 0x04000A51 RID: 2641
				private static IntPtr DeferredCompilation;
			}
		}

		// Token: 0x020003E0 RID: 992
		[NoAlias]
		[BurstCompile]
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob3 : IJobChunk
		{
			// Token: 0x06000ADF RID: 2783 RVA: 0x0002C6E8 File Offset: 0x0002A8E8
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CWaitingForItem> order, in DynamicBuffer<CGroupMember> group, in CHasItemCollectionIndicator indicator)
			{
				this.ecb.SetBuffer<CDisplayedItem>(indicator);
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CWaitingForItem> dynamicBuffer = order;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					DynamicBuffer<CGroupMember> dynamicBuffer2 = group;
					dynamicBuffer = order;
					CCustomerTablePlacement ccustomerTablePlacement = this._ComponentDataFromEntity_CCustomerTablePlacement_0[dynamicBuffer2[dynamicBuffer[num].MemberIndex]];
					Entity entity = indicator;
					CDisplayedItem cdisplayedItem = default(CDisplayedItem);
					dynamicBuffer = order;
					cdisplayedItem.IsComplete = dynamicBuffer[num].Satisfied;
					dynamicBuffer = order;
					cdisplayedItem.Item = dynamicBuffer[num].Item;
					dynamicBuffer = order;
					cdisplayedItem.ItemID = dynamicBuffer[num].ItemID;
					cdisplayedItem.SeatPosition = ccustomerTablePlacement.SeatPosition;
					cdisplayedItem.TablePosition = ccustomerTablePlacement.TablePosition;
					dynamicBuffer = order;
					cdisplayedItem.IsSide = dynamicBuffer[num].IsSide;
					dynamicBuffer = order;
					bool flag;
					if (dynamicBuffer[num].ExtraRequested)
					{
						dynamicBuffer = order;
						flag = !dynamicBuffer[num].ExtraSatisfied;
					}
					else
					{
						flag = false;
					}
					cdisplayedItem.ShowExtra = flag;
					dynamicBuffer = order;
					cdisplayedItem.ExtraID = dynamicBuffer[num].Extra;
					dynamicBuffer = order;
					cdisplayedItem.IsSatisfiedBySharer = dynamicBuffer[num].SatisfiedBySharer;
					this.ecb.AppendToBuffer<CDisplayedItem>(entity, cdisplayedItem);
					num++;
				}
			}

			// Token: 0x06000AE0 RID: 2784 RVA: 0x0002C874 File Offset: 0x0002AA74
			public void ReadFromDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000AE1 RID: 2785 RVA: 0x0002C882 File Offset: 0x0002AA82
			public void WriteToDisplayClass(ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000AE2 RID: 2786 RVA: 0x0002C890 File Offset: 0x0002AA90
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000AE3 RID: 2787 RVA: 0x0002C8D4 File Offset: 0x0002AAD4
			[MethodImpl(MethodImplOptions.NoInlining)]
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CWaitingForItem> dynamicBuffer = runtimes.runtime_order.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer2 = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, in dynamicBuffer2, runtimes.runtime_indicator.For(i));
				}
			}

			// Token: 0x06000AE4 RID: 2788 RVA: 0x0002C966 File Offset: 0x0002AB66
			public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem, ref GroupOrderIndicator.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CCustomerTablePlacement_0 = componentSystem.GetComponentDataFromEntity<CCustomerTablePlacement>(true);
			}

			// Token: 0x06000AE5 RID: 2789 RVA: 0x0002C98B File Offset: 0x0002AB8B
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
			}

			// Token: 0x06000AE6 RID: 2790 RVA: 0x0002C994 File Offset: 0x0002AB94
			[BurstCompile]
			[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3 ptr = ref UnsafeUtility.AsRef<GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A52 RID: 2642
			public EntityCommandBuffer ecb;

			// Token: 0x04000A53 RID: 2643
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CCustomerTablePlacement> _ComponentDataFromEntity_CCustomerTablePlacement_0;

			// Token: 0x04000A54 RID: 2644
			private GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A55 RID: 2645
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A56 RID: 2646
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x04000A57 RID: 2647
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

			// Token: 0x020003E1 RID: 993
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000AE7 RID: 2791 RVA: 0x0002C9B5 File Offset: 0x0002ABB5
				public void ScheduleTimeInitialize(GroupOrderIndicator componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_order.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000AE8 RID: 2792 RVA: 0x0002C9EC File Offset: 0x0002ABEC
				public GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_order = this.forParameter_order.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A58 RID: 2648
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A59 RID: 2649
				[ReadOnly]
				[NoAlias]
				private LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem> forParameter_order;

				// Token: 0x04000A5A RID: 2650
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x04000A5B RID: 2651
				[NoAlias]
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHasItemCollectionIndicator> forParameter_indicator;

				// Token: 0x020003E2 RID: 994
				[NoAlias]
				public struct Runtimes
				{
					// Token: 0x04000A5C RID: 2652
					[NoAlias]
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A5D RID: 2653
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CWaitingForItem>.Runtime runtime_order;

					// Token: 0x04000A5E RID: 2654
					[NoAlias]
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;

					// Token: 0x04000A5F RID: 2655
					[NoAlias]
					public LambdaParameterValueProvider_IComponentData<CHasItemCollectionIndicator>.Runtime runtime_indicator;
				}
			}

			// Token: 0x020003E3 RID: 995
			// (Invoke) Token: 0x06000AEA RID: 2794
			public unsafe delegate void RunWithoutJobSystem_00000880$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

			// Token: 0x020003E4 RID: 996
			internal static class RunWithoutJobSystem_00000880$BurstDirectCall
			{
				// Token: 0x06000AED RID: 2797 RVA: 0x0002CA5B File Offset: 0x0002AC5B
				[BurstDiscard]
				private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
				{
					if (GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.Pointer == 0)
					{
						GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.DeferredCompilation, methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$PostfixBurstDelegate).TypeHandle);
					}
					A_0 = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.Pointer;
				}

				// Token: 0x06000AEE RID: 2798 RVA: 0x0002CA88 File Offset: 0x0002AC88
				private static IntPtr GetFunctionPointer()
				{
					IntPtr intPtr = (IntPtr)0;
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
					return intPtr;
				}

				// Token: 0x06000AEF RID: 2799 RVA: 0x0002CAA0 File Offset: 0x0002ACA0
				public unsafe static void Constructor()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
				}

				// Token: 0x06000AF0 RID: 2800 RVA: 0x0000224F File Offset: 0x0000044F
				public static void Initialize()
				{
				}

				// Token: 0x06000AF1 RID: 2801 RVA: 0x0002CAB1 File Offset: 0x0002ACB1
				// Note: this type is marked as 'beforefieldinit'.
				static RunWithoutJobSystem_00000880$BurstDirectCall()
				{
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.Constructor();
				}

				// Token: 0x06000AF2 RID: 2802 RVA: 0x0002CAB8 File Offset: 0x0002ACB8
				public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					if (BurstCompiler.IsEnabled)
					{
						IntPtr functionPointer = GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem_00000880$BurstDirectCall.GetFunctionPointer();
						if (functionPointer != 0)
						{
							calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
							return;
						}
					}
					GroupOrderIndicator.<>c__DisplayClass_OnUpdate_LambdaJob3.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
				}

				// Token: 0x04000A60 RID: 2656
				private static IntPtr Pointer;

				// Token: 0x04000A61 RID: 2657
				private static IntPtr DeferredCompilation;
			}
		}
	}
}
