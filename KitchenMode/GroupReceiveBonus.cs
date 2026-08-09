using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003E7 RID: 999
	public class GroupReceiveBonus : GameSystemBase
	{
		// Token: 0x06000AFF RID: 2815 RVA: 0x0002CCDC File Offset: 0x0002AEDC
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
			{
				typeof(CAtTable),
				typeof(CAssignedTable)
			}));
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0002CD30 File Offset: 0x0002AF30
		protected override void OnUpdate()
		{
			GroupReceiveBonus.<>c__DisplayClass1_0 CS$<>8__locals1 = default(GroupReceiveBonus.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			try
			{
				CS$<>8__locals1.has_found_item = false;
				ForEachLambdaJobDescription entities = base.Entities;
				GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.ecb.Playback(base.EntityManager);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ecb).Dispose();
			}
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0002CE30 File Offset: 0x0002B030
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupReceiveBonus.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0002CE68 File Offset: 0x0002B068
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CAssignedTable>()
			};
			entityQueryDesc.Any = new ComponentType[] { ComponentType.ReadWrite<CAtTable>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000A63 RID: 2659
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000A64 RID: 2660
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003E9 RID: 1001
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B06 RID: 2822 RVA: 0x0002CF34 File Offset: 0x0002B134
			internal void OriginalLambdaBody(Entity e, ref CPatience patience, in CCustomerSettings settings, in DynamicBuffer<CGroupMember> group, in CAssignedTable table_set)
			{
				if (this.has_found_item)
				{
					return;
				}
				DynamicBuffer<CTableSetGrabPoints> dynamicBuffer = this._BufferFromEntity_CTableSetGrabPoints_0[table_set];
				int num = 0;
				while (num < dynamicBuffer.Length && !this.has_found_item)
				{
					CTableSetGrabPoints ctableSetGrabPoints = dynamicBuffer[num];
					CItemHolder citemHolder = this._ComponentDataFromEntity_CItemHolder_1[ctableSetGrabPoints];
					if (!(citemHolder.HeldItem == default(Entity)))
					{
						bool flag = false;
						if (this._ComponentDataFromEntity_CTriggerOrderReset_2.HasComponent(citemHolder.HeldItem) && this._ComponentDataFromEntity_CGroupAwaitingOrder_3.HasComponent(e))
						{
							flag = true;
							this.ecb.AddComponent<CGroupForceChangedMind>(e);
						}
						if (this._ComponentDataFromEntity_CTriggerPatienceReset_4.HasComponent(citemHolder.HeldItem) && !this.<>4__this.Has<CGroupEating>(e))
						{
							patience.RemainingTime = patience.StartTime;
							flag = true;
						}
						if (this._ComponentDataFromEntity_CTriggerLeaveHappy_5.HasComponent(citemHolder.HeldItem) && !this.<>4__this.Has<CGroupStartLeaving>(e))
						{
							this.ecb.AddComponent<CGroupStartLeaving>(e);
							this.ecb.AddComponent<CGroupStateChanged>(e);
							flag = true;
						}
						if (this.<>4__this.Has<CTriggerLeftoverCurrentMeal>(citemHolder.HeldItem) && this.<>4__this.Has<CGroupEating>(e))
						{
							bool flag2 = true;
							DynamicBuffer<CGroupMember> dynamicBuffer2 = group;
							foreach (CGroupMember cgroupMember in dynamicBuffer2)
							{
								if (!this.<>4__this.Has<CCustomerHasLeftoversBag>(cgroupMember))
								{
									flag2 = false;
									break;
								}
							}
							if (!flag2)
							{
								this.ecb.SetComponent<CGroupEating>(e, new CGroupEating
								{
									RemainingTime = 0f
								});
								dynamicBuffer2 = group;
								foreach (CGroupMember cgroupMember2 in dynamicBuffer2)
								{
									this.ecb.AddComponent<CCustomerHasLeftoversBag>(cgroupMember2);
								}
								flag = true;
							}
						}
						if (flag)
						{
							settings.AddPatience(ref patience, settings.Patience.ItemDeliverBonus, false);
							this.ecb.SetComponent<CItemHolder>(ctableSetGrabPoints, default(CItemHolder));
							this.ecb.DestroyEntity(citemHolder.HeldItem);
							this.has_found_item = true;
							return;
						}
					}
					num++;
				}
			}

			// Token: 0x06000B07 RID: 2823 RVA: 0x0002D1B0 File Offset: 0x0002B3B0
			public void ReadFromDisplayClass(ref GroupReceiveBonus.<>c__DisplayClass1_0 displayClass)
			{
				this.has_found_item = displayClass.has_found_item;
				this.ecb = displayClass.ecb;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x06000B08 RID: 2824 RVA: 0x0002D1D6 File Offset: 0x0002B3D6
			public void WriteToDisplayClass(ref GroupReceiveBonus.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.has_found_item = this.has_found_item;
				displayClass.ecb = this.ecb;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x06000B09 RID: 2825 RVA: 0x0002D1FC File Offset: 0x0002B3FC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B0A RID: 2826 RVA: 0x0002D240 File Offset: 0x0002B440
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPatience ptr = ref runtimes.runtime_patience.For(i);
					ref CCustomerSettings ptr2 = ref runtimes.runtime_settings.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in dynamicBuffer, runtimes.runtime_table_set.For(i));
				}
			}

			// Token: 0x06000B0B RID: 2827 RVA: 0x0002D2DC File Offset: 0x0002B4DC
			public void ScheduleTimeInitialize(GroupReceiveBonus componentSystem, ref GroupReceiveBonus.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._BufferFromEntity_CTableSetGrabPoints_0 = componentSystem.GetBufferFromEntity<CTableSetGrabPoints>(false);
				this._ComponentDataFromEntity_CItemHolder_1 = componentSystem.GetComponentDataFromEntity<CItemHolder>(true);
				this._ComponentDataFromEntity_CTriggerOrderReset_2 = componentSystem.GetComponentDataFromEntity<CTriggerOrderReset>(true);
				this._ComponentDataFromEntity_CGroupAwaitingOrder_3 = componentSystem.GetComponentDataFromEntity<CGroupAwaitingOrder>(true);
				this._ComponentDataFromEntity_CTriggerPatienceReset_4 = componentSystem.GetComponentDataFromEntity<CTriggerPatienceReset>(true);
				this._ComponentDataFromEntity_CTriggerLeaveHappy_5 = componentSystem.GetComponentDataFromEntity<CTriggerLeaveHappy>(true);
			}

			// Token: 0x06000B0C RID: 2828 RVA: 0x0002D350 File Offset: 0x0002B550
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A68 RID: 2664
			public bool has_found_item;

			// Token: 0x04000A69 RID: 2665
			public EntityCommandBuffer ecb;

			// Token: 0x04000A6A RID: 2666
			public GroupReceiveBonus <>4__this;

			// Token: 0x04000A6B RID: 2667
			[NoAlias]
			private BufferFromEntity<CTableSetGrabPoints> _BufferFromEntity_CTableSetGrabPoints_0;

			// Token: 0x04000A6C RID: 2668
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CItemHolder> _ComponentDataFromEntity_CItemHolder_1;

			// Token: 0x04000A6D RID: 2669
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CTriggerOrderReset> _ComponentDataFromEntity_CTriggerOrderReset_2;

			// Token: 0x04000A6E RID: 2670
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupAwaitingOrder> _ComponentDataFromEntity_CGroupAwaitingOrder_3;

			// Token: 0x04000A6F RID: 2671
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CTriggerPatienceReset> _ComponentDataFromEntity_CTriggerPatienceReset_4;

			// Token: 0x04000A70 RID: 2672
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CTriggerLeaveHappy> _ComponentDataFromEntity_CTriggerLeaveHappy_5;

			// Token: 0x04000A71 RID: 2673
			private GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A72 RID: 2674
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A73 RID: 2675
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003EA RID: 1002
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B0D RID: 2829 RVA: 0x0002D374 File Offset: 0x0002B574
				public void ScheduleTimeInitialize(GroupReceiveBonus componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table_set.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000B0E RID: 2830 RVA: 0x0002D3C4 File Offset: 0x0002B5C4
				public GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupReceiveBonus.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table_set = this.forParameter_table_set.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A74 RID: 2676
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A75 RID: 2677
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000A76 RID: 2678
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000A77 RID: 2679
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x04000A78 RID: 2680
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table_set;

				// Token: 0x020003EB RID: 1003
				public struct Runtimes
				{
					// Token: 0x04000A79 RID: 2681
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A7A RID: 2682
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000A7B RID: 2683
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000A7C RID: 2684
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;

					// Token: 0x04000A7D RID: 2685
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table_set;
				}
			}
		}
	}
}
