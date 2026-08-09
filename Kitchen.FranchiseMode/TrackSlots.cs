using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000F6 RID: 246
	public class TrackSlots : FranchiseSystem
	{
		// Token: 0x060002B1 RID: 689 RVA: 0x000110E0 File Offset: 0x0000F2E0
		protected override void OnUpdate()
		{
			TrackSlots.<>c__DisplayClass0_0 CS$<>8__locals1 = default(TrackSlots.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.made_changes = false;
			ForEachLambdaJobDescription entities = base.Entities;
			TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.made_changes)
			{
				base.Set<CRequestSave>(base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequestSave) }), new CRequestSave
				{
					SaveType = SaveType.Auto
				});
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00011284 File Offset: 0x0000F484
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = TrackSlots.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = TrackSlots.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x000112E0 File Offset: 0x0000F4E0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CPersistentItem>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CPersistentItemSlot>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00011378 File Offset: 0x0000F578
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPersistentItemSlot>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000288 RID: 648
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000289 RID: 649
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0400028A RID: 650
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x0400028B RID: 651
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x020000F8 RID: 248
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060002B9 RID: 697 RVA: 0x00011414 File Offset: 0x0000F614
			internal void OriginalLambdaBody(Entity e, in CItem item, in CPersistentItem slot)
			{
				this.<>4__this.EntityManager.AddComponentData<CPersistentItemSlot>(e, new CPersistentItemSlot
				{
					SlotID = 0
				});
			}

			// Token: 0x060002BA RID: 698 RVA: 0x00011447 File Offset: 0x0000F647
			public void ReadFromDisplayClass(ref TrackSlots.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x060002BB RID: 699 RVA: 0x00011455 File Offset: 0x0000F655
			public void WriteToDisplayClass(ref TrackSlots.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x060002BD RID: 701 RVA: 0x00011478 File Offset: 0x0000F678
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItem citem2;
				CItem citem = ptr.runtime_item.For(entity, out citem2);
				CPersistentItem cpersistentItem2;
				CPersistentItem cpersistentItem = ptr.runtime_slot.For(entity, out cpersistentItem2);
				UnsafeUtility.AsRef<TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, in citem, in cpersistentItem);
			}

			// Token: 0x060002BE RID: 702 RVA: 0x000114F0 File Offset: 0x0000F6F0
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060002BF RID: 703 RVA: 0x00011539 File Offset: 0x0000F739
			public void ScheduleTimeInitialize(TrackSlots componentSystem, ref TrackSlots.<>c__DisplayClass0_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0400028E RID: 654
			public TrackSlots <>4__this;

			// Token: 0x0400028F RID: 655
			private TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000290 RID: 656
			[NativeDisableUnsafePtrRestriction]
			private unsafe TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000291 RID: 657
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x020000F9 RID: 249
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002C0 RID: 704 RVA: 0x00011542 File Offset: 0x0000F742
				public void ScheduleTimeInitialize(TrackSlots componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_slot.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002C1 RID: 705 RVA: 0x0001156C File Offset: 0x0000F76C
				public TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_item = this.forParameter_item.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_slot = this.forParameter_slot.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000292 RID: 658
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000293 RID: 659
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item;

				// Token: 0x04000294 RID: 660
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPersistentItem> forParameter_slot;

				// Token: 0x020000FA RID: 250
				public struct Runtimes
				{
					// Token: 0x04000295 RID: 661
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000296 RID: 662
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000297 RID: 663
					public LambdaParameterValueProvider_IComponentData<CItem>.StructuralChangeRuntime runtime_item;

					// Token: 0x04000298 RID: 664
					public LambdaParameterValueProvider_IComponentData<CPersistentItem>.StructuralChangeRuntime runtime_slot;
				}
			}
		}

		// Token: 0x020000FB RID: 251
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060002C2 RID: 706 RVA: 0x000115DC File Offset: 0x0000F7DC
			internal void OriginalLambdaBody(Entity e, ref CPersistentItemSlot slot, in CHeldBy holder)
			{
				CPersistentItemSlot cpersistentItemSlot;
				if (!this.<>4__this.Require<CPersistentItemSlot>(holder, out cpersistentItemSlot))
				{
					return;
				}
				if (slot.SlotID != cpersistentItemSlot.SlotID)
				{
					this.made_changes = true;
					slot.SlotID = cpersistentItemSlot.SlotID;
				}
			}

			// Token: 0x060002C3 RID: 707 RVA: 0x00011625 File Offset: 0x0000F825
			public void ReadFromDisplayClass(ref TrackSlots.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.made_changes = displayClass.made_changes;
			}

			// Token: 0x060002C4 RID: 708 RVA: 0x0001163F File Offset: 0x0000F83F
			public void WriteToDisplayClass(ref TrackSlots.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.made_changes = this.made_changes;
			}

			// Token: 0x060002C5 RID: 709 RVA: 0x0001165C File Offset: 0x0000F85C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060002C6 RID: 710 RVA: 0x000116A0 File Offset: 0x0000F8A0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_slot.For(i), runtimes.runtime_holder.For(i));
				}
			}

			// Token: 0x060002C7 RID: 711 RVA: 0x00011713 File Offset: 0x0000F913
			public void ScheduleTimeInitialize(TrackSlots componentSystem, ref TrackSlots.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060002C8 RID: 712 RVA: 0x0001172C File Offset: 0x0000F92C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000299 RID: 665
			public TrackSlots <>4__this;

			// Token: 0x0400029A RID: 666
			public bool made_changes;

			// Token: 0x0400029B RID: 667
			private TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400029C RID: 668
			[NativeDisableUnsafePtrRestriction]
			private unsafe TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400029D RID: 669
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000FC RID: 252
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060002C9 RID: 713 RVA: 0x0001174D File Offset: 0x0000F94D
				public void ScheduleTimeInitialize(TrackSlots componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_slot.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060002CA RID: 714 RVA: 0x00011778 File Offset: 0x0000F978
				public TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TrackSlots.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_slot = this.forParameter_slot.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400029E RID: 670
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400029F RID: 671
				private LambdaParameterValueProvider_IComponentData<CPersistentItemSlot> forParameter_slot;

				// Token: 0x040002A0 RID: 672
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x020000FD RID: 253
				public struct Runtimes
				{
					// Token: 0x040002A1 RID: 673
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002A2 RID: 674
					public LambdaParameterValueProvider_IComponentData<CPersistentItemSlot>.Runtime runtime_slot;

					// Token: 0x040002A3 RID: 675
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.Runtime runtime_holder;
				}
			}
		}
	}
}
