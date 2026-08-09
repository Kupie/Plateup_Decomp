using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200026C RID: 620
	[UpdateInGroup(typeof(ApplianceProcessReactionGroup))]
	public class BreakOnFailure : GameSystemBase
	{
		// Token: 0x060006B3 RID: 1715 RVA: 0x0001BE30 File Offset: 0x0001A030
		protected override void OnUpdate()
		{
			BreakOnFailure.<>c__DisplayClass0_0 CS$<>8__locals1 = default(BreakOnFailure.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (base.HasStatus(RestaurantStatus.HeatBadProcessesStartFires))
			{
				ForEachLambdaJobDescription entities2 = base.Entities;
				BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1);
				<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			else
			{
				ForEachLambdaJobDescription entities3 = base.Entities;
				BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2 <>c__DisplayClass_OnUpdate_LambdaJob3 = default(BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2);
				<>c__DisplayClass_OnUpdate_LambdaJob3.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery3 = this.<>OnUpdate_LambdaJob2_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst3 = BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob2_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2>(ref <>c__DisplayClass_OnUpdate_LambdaJob3, entityQuery3, s_RunWithoutJobSystemDelegateFieldNoBurst3);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob2_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob3.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0001C034 File Offset: 0x0001A234
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = BreakOnFailure.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = BreakOnFailure.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			this.<>OnUpdate_LambdaJob2_entityQuery = BreakOnFailure.<>GetEntityQuery_ForOnUpdate_LambdaJob2_From(this);
			BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob2_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob2");
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0001C0D0 File Offset: 0x0001A2D0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CCompletedProcess>(),
				ComponentType.ReadOnly<CBreakOnFailure>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0001C154 File Offset: 0x0001A354
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CItemUndergoingProcess>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob2_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CAppliance>(),
				ComponentType.ReadOnly<CCompletedProcess>(),
				ComponentType.ReadOnly<CCatchFireOnFailure>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040005F1 RID: 1521
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040005F2 RID: 1522
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040005F3 RID: 1523
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040005F4 RID: 1524
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x040005F5 RID: 1525
		private EntityQuery <>OnUpdate_LambdaJob2_entityQuery;

		// Token: 0x040005F6 RID: 1526
		private ProfilerMarker <>OnUpdate_LambdaJob2_profilerMarker;

		// Token: 0x0200026E RID: 622
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006BD RID: 1725 RVA: 0x0001C26E File Offset: 0x0001A46E
			internal void OriginalLambdaBody(Entity e, in CCompletedProcess process, in CBreakOnFailure should_break)
			{
				if (process.IsBad)
				{
					this.ecb.AddComponent<CIsBroken>(e);
				}
			}

			// Token: 0x060006BE RID: 1726 RVA: 0x0001C284 File Offset: 0x0001A484
			public void ReadFromDisplayClass(ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060006BF RID: 1727 RVA: 0x0001C292 File Offset: 0x0001A492
			public void WriteToDisplayClass(ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060006C0 RID: 1728 RVA: 0x0001C2A0 File Offset: 0x0001A4A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006C1 RID: 1729 RVA: 0x0001C2E4 File Offset: 0x0001A4E4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CCompletedProcess ptr = ref runtimes.runtime_process.For(i);
					CBreakOnFailure cbreakOnFailure = runtimes.runtime_should_break.For(i);
					this.OriginalLambdaBody(entity, in ptr, in cbreakOnFailure);
				}
			}

			// Token: 0x060006C2 RID: 1730 RVA: 0x0001C35F File Offset: 0x0001A55F
			public void ScheduleTimeInitialize(BreakOnFailure componentSystem, ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006C3 RID: 1731 RVA: 0x0001C378 File Offset: 0x0001A578
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040005F9 RID: 1529
			public EntityCommandBuffer ecb;

			// Token: 0x040005FA RID: 1530
			private BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040005FB RID: 1531
			[NativeDisableUnsafePtrRestriction]
			private unsafe BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040005FC RID: 1532
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200026F RID: 623
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006C4 RID: 1732 RVA: 0x0001C399 File Offset: 0x0001A599
				public void ScheduleTimeInitialize(BreakOnFailure componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_should_break.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006C5 RID: 1733 RVA: 0x0001C3C4 File Offset: 0x0001A5C4
				public BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_should_break = this.forParameter_should_break.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040005FD RID: 1533
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040005FE RID: 1534
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCompletedProcess> forParameter_process;

				// Token: 0x040005FF RID: 1535
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CBreakOnFailure> forParameter_should_break;

				// Token: 0x02000270 RID: 624
				public struct Runtimes
				{
					// Token: 0x04000600 RID: 1536
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000601 RID: 1537
					public LambdaParameterValueProvider_IComponentData<CCompletedProcess>.Runtime runtime_process;

					// Token: 0x04000602 RID: 1538
					public LambdaParameterValueProvider_IComponentData_Tag<CBreakOnFailure>.Runtime runtime_should_break;
				}
			}
		}

		// Token: 0x02000271 RID: 625
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060006C6 RID: 1734 RVA: 0x0001C420 File Offset: 0x0001A620
			internal void OriginalLambdaBody(Entity e, in CItemUndergoingProcess process, in CHeldBy holder)
			{
				if (holder.Holder == default(Entity))
				{
					return;
				}
				if (process.Progress > 0.9f && process.IsBad && AssetReference.ProcessesThatCouldStartFiresWhenBad.Contains(process.Process) && this.<>4__this.Has<CAppliance>(holder))
				{
					this.ecb.AddComponent<CIsOnFire>(holder);
				}
			}

			// Token: 0x060006C7 RID: 1735 RVA: 0x0001C499 File Offset: 0x0001A699
			public void ReadFromDisplayClass(ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060006C8 RID: 1736 RVA: 0x0001C4B3 File Offset: 0x0001A6B3
			public void WriteToDisplayClass(ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060006C9 RID: 1737 RVA: 0x0001C4D0 File Offset: 0x0001A6D0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006CA RID: 1738 RVA: 0x0001C514 File Offset: 0x0001A714
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_process.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x060006CB RID: 1739 RVA: 0x0001C587 File Offset: 0x0001A787
			public void ScheduleTimeInitialize(BreakOnFailure componentSystem, ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006CC RID: 1740 RVA: 0x0001C5A0 File Offset: 0x0001A7A0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000603 RID: 1539
			public BreakOnFailure <>4__this;

			// Token: 0x04000604 RID: 1540
			public EntityCommandBuffer ecb;

			// Token: 0x04000605 RID: 1541
			private BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000606 RID: 1542
			[NativeDisableUnsafePtrRestriction]
			private unsafe BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000607 RID: 1543
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000272 RID: 626
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006CD RID: 1741 RVA: 0x0001C5C1 File Offset: 0x0001A7C1
				public void ScheduleTimeInitialize(BreakOnFailure componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006CE RID: 1742 RVA: 0x0001C5EC File Offset: 0x0001A7EC
				public BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000608 RID: 1544
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000609 RID: 1545
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess> forParameter_process;

				// Token: 0x0400060A RID: 1546
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x02000273 RID: 627
				public struct Runtimes
				{
					// Token: 0x0400060B RID: 1547
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400060C RID: 1548
					public LambdaParameterValueProvider_IComponentData<CItemUndergoingProcess>.Runtime runtime_process;

					// Token: 0x0400060D RID: 1549
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
				}
			}
		}

		// Token: 0x02000274 RID: 628
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob2 : IJobChunk
		{
			// Token: 0x060006CF RID: 1743 RVA: 0x0001C646 File Offset: 0x0001A846
			internal void OriginalLambdaBody(Entity e, in CCompletedProcess process, in CCatchFireOnFailure should_burn)
			{
				if (process.IsBad)
				{
					this.ecb.AddComponent<CIsOnFire>(e);
				}
			}

			// Token: 0x060006D0 RID: 1744 RVA: 0x0001C65C File Offset: 0x0001A85C
			public void ReadFromDisplayClass(ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060006D1 RID: 1745 RVA: 0x0001C66A File Offset: 0x0001A86A
			public void WriteToDisplayClass(ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060006D2 RID: 1746 RVA: 0x0001C678 File Offset: 0x0001A878
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006D3 RID: 1747 RVA: 0x0001C6BC File Offset: 0x0001A8BC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CCompletedProcess ptr = ref runtimes.runtime_process.For(i);
					CCatchFireOnFailure ccatchFireOnFailure = runtimes.runtime_should_burn.For(i);
					this.OriginalLambdaBody(entity, in ptr, in ccatchFireOnFailure);
				}
			}

			// Token: 0x060006D4 RID: 1748 RVA: 0x0001C737 File Offset: 0x0001A937
			public void ScheduleTimeInitialize(BreakOnFailure componentSystem, ref BreakOnFailure.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006D5 RID: 1749 RVA: 0x0001C750 File Offset: 0x0001A950
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2 ptr = ref UnsafeUtility.AsRef<BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400060E RID: 1550
			public EntityCommandBuffer ecb;

			// Token: 0x0400060F RID: 1551
			private BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000610 RID: 1552
			[NativeDisableUnsafePtrRestriction]
			private unsafe BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000611 RID: 1553
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000275 RID: 629
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006D6 RID: 1750 RVA: 0x0001C771 File Offset: 0x0001A971
				public void ScheduleTimeInitialize(BreakOnFailure componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_process.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_should_burn.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006D7 RID: 1751 RVA: 0x0001C79C File Offset: 0x0001A99C
				public BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new BreakOnFailure.<>c__DisplayClass_OnUpdate_LambdaJob2.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_process = this.forParameter_process.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_should_burn = this.forParameter_should_burn.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000612 RID: 1554
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000613 RID: 1555
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCompletedProcess> forParameter_process;

				// Token: 0x04000614 RID: 1556
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CCatchFireOnFailure> forParameter_should_burn;

				// Token: 0x02000276 RID: 630
				public struct Runtimes
				{
					// Token: 0x04000615 RID: 1557
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000616 RID: 1558
					public LambdaParameterValueProvider_IComponentData<CCompletedProcess>.Runtime runtime_process;

					// Token: 0x04000617 RID: 1559
					public LambdaParameterValueProvider_IComponentData_Tag<CCatchFireOnFailure>.Runtime runtime_should_burn;
				}
			}
		}
	}
}
