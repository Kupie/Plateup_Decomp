using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200029A RID: 666
	public class AssignHalloweenStates : GameSystemBase
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x0002728F File Offset: 0x0002548F
		public override void PostInitialisation()
		{
			base.PostInitialisation();
			this.TwitchNameList = base.World.GetExistingSystem<TwitchNameList>();
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000272A8 File Offset: 0x000254A8
		protected override void OnUpdate()
		{
			AssignHalloweenStates.<>c__DisplayClass2_0 CS$<>8__locals1 = default(AssignHalloweenStates.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (this.TwitchNameList == null)
			{
				return;
			}
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00027418 File Offset: 0x00025618
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AssignHalloweenStates.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = AssignHalloweenStates.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00027488 File Offset: 0x00025688
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCustomer>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x000274EC File Offset: 0x000256EC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCustomerGroup>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000698 RID: 1688
		private TwitchNameList TwitchNameList;

		// Token: 0x04000699 RID: 1689
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400069A RID: 1690
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0400069B RID: 1691
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x0400069C RID: 1692
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x0200029C RID: 668
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000803 RID: 2051 RVA: 0x00027588 File Offset: 0x00025788
			internal void OriginalLambdaBody(Entity e, in CCustomer customer)
			{
				if (this.<>4__this.TwitchNameList.IsTreat(e))
				{
					CHalloweenOrder challoweenOrder;
					if (!this.<>4__this.Require<CHalloweenOrder>(e, out challoweenOrder))
					{
						this.ecb.AddComponent<CHalloweenOrder>(e, CHalloweenOrder.Treat);
						return;
					}
					if (!challoweenOrder.IsTreat)
					{
						this.ecb.SetComponent<CHalloweenOrder>(e, CHalloweenOrder.Treat);
						return;
					}
				}
				else if (this.<>4__this.TwitchNameList.IsTrick(e))
				{
					CHalloweenOrder challoweenOrder2;
					if (this.<>4__this.Require<CHalloweenOrder>(e, out challoweenOrder2))
					{
						if (!challoweenOrder2.IsTrick)
						{
							this.ecb.SetComponent<CHalloweenOrder>(e, CHalloweenOrder.Trick);
							return;
						}
					}
					else
					{
						this.ecb.AddComponent<CHalloweenOrder>(e, CHalloweenOrder.Trick);
					}
				}
			}

			// Token: 0x06000804 RID: 2052 RVA: 0x00027633 File Offset: 0x00025833
			public void ReadFromDisplayClass(ref AssignHalloweenStates.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000805 RID: 2053 RVA: 0x0002764D File Offset: 0x0002584D
			public void WriteToDisplayClass(ref AssignHalloweenStates.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000806 RID: 2054 RVA: 0x00027668 File Offset: 0x00025868
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000807 RID: 2055 RVA: 0x000276AC File Offset: 0x000258AC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_customer.For(i));
				}
			}

			// Token: 0x06000808 RID: 2056 RVA: 0x00027710 File Offset: 0x00025910
			public void ScheduleTimeInitialize(AssignHalloweenStates componentSystem, ref AssignHalloweenStates.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000809 RID: 2057 RVA: 0x00027728 File Offset: 0x00025928
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400069F RID: 1695
			public AssignHalloweenStates <>4__this;

			// Token: 0x040006A0 RID: 1696
			public EntityCommandBuffer ecb;

			// Token: 0x040006A1 RID: 1697
			private AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006A2 RID: 1698
			[NativeDisableUnsafePtrRestriction]
			private unsafe AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006A3 RID: 1699
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200029D RID: 669
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600080A RID: 2058 RVA: 0x00027749 File Offset: 0x00025949
				public void ScheduleTimeInitialize(AssignHalloweenStates componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_customer.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600080B RID: 2059 RVA: 0x00027768 File Offset: 0x00025968
				public AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_customer = this.forParameter_customer.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006A4 RID: 1700
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006A5 RID: 1701
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomer> forParameter_customer;

				// Token: 0x0200029E RID: 670
				public struct Runtimes
				{
					// Token: 0x040006A6 RID: 1702
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006A7 RID: 1703
					public LambdaParameterValueProvider_IComponentData<CCustomer>.Runtime runtime_customer;
				}
			}
		}

		// Token: 0x0200029F RID: 671
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x0600080C RID: 2060 RVA: 0x000277B0 File Offset: 0x000259B0
			internal void OriginalLambdaBody(Entity e, in CCustomerGroup customer, in DynamicBuffer<CGroupMember> members)
			{
				DynamicBuffer<CGroupMember> dynamicBuffer = members;
				foreach (CGroupMember cgroupMember in dynamicBuffer)
				{
					CHalloweenOrder challoweenOrder;
					if (this.<>4__this.Require<CHalloweenOrder>(cgroupMember, out challoweenOrder))
					{
						if (this.<>4__this.Has<CHalloweenOrder>(e))
						{
							this.ecb.SetComponent<CHalloweenOrder>(e, challoweenOrder);
							break;
						}
						this.ecb.AddComponent<CHalloweenOrder>(e, challoweenOrder);
						break;
					}
				}
			}

			// Token: 0x0600080D RID: 2061 RVA: 0x00027840 File Offset: 0x00025A40
			public void ReadFromDisplayClass(ref AssignHalloweenStates.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600080E RID: 2062 RVA: 0x0002785A File Offset: 0x00025A5A
			public void WriteToDisplayClass(ref AssignHalloweenStates.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600080F RID: 2063 RVA: 0x00027874 File Offset: 0x00025A74
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000810 RID: 2064 RVA: 0x000278B8 File Offset: 0x00025AB8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					CCustomerGroup ccustomerGroup = runtimes.runtime_customer.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, in ccustomerGroup, in dynamicBuffer);
				}
			}

			// Token: 0x06000811 RID: 2065 RVA: 0x0002793B File Offset: 0x00025B3B
			public void ScheduleTimeInitialize(AssignHalloweenStates componentSystem, ref AssignHalloweenStates.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000812 RID: 2066 RVA: 0x00027954 File Offset: 0x00025B54
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006A8 RID: 1704
			public AssignHalloweenStates <>4__this;

			// Token: 0x040006A9 RID: 1705
			public EntityCommandBuffer ecb;

			// Token: 0x040006AA RID: 1706
			private AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006AB RID: 1707
			[NativeDisableUnsafePtrRestriction]
			private unsafe AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006AC RID: 1708
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002A0 RID: 672
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000813 RID: 2067 RVA: 0x00027975 File Offset: 0x00025B75
				public void ScheduleTimeInitialize(AssignHalloweenStates componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_customer.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000814 RID: 2068 RVA: 0x000279A0 File Offset: 0x00025BA0
				public AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AssignHalloweenStates.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_customer = this.forParameter_customer.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006AD RID: 1709
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006AE RID: 1710
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CCustomerGroup> forParameter_customer;

				// Token: 0x040006AF RID: 1711
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x020002A1 RID: 673
				public struct Runtimes
				{
					// Token: 0x040006B0 RID: 1712
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006B1 RID: 1713
					public LambdaParameterValueProvider_IComponentData_Tag<CCustomerGroup>.Runtime runtime_customer;

					// Token: 0x040006B2 RID: 1714
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;
				}
			}
		}
	}
}
