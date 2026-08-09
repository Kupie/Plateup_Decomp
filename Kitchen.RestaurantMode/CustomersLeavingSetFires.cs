using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000245 RID: 581
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class CustomersLeavingSetFires : GameSystemBase
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x000228B0 File Offset: 0x00020AB0
		protected override void OnUpdate()
		{
			CustomersLeavingSetFires.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CustomersLeavingSetFires.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.HasStatus(RestaurantStatus.HalloweenTrickCustomersStartFiresWhenLeaving))
			{
				return;
			}
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			ForEachLambdaJobDescription entities = base.Entities;
			CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00022980 File Offset: 0x00020B80
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CustomersLeavingSetFires.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000229B8 File Offset: 0x00020BB8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupStartLeaving>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CAssignedTable>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400058B RID: 1419
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400058C RID: 1420
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000247 RID: 583
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000702 RID: 1794 RVA: 0x00022A60 File Offset: 0x00020C60
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> members, in CCustomerSettings settings, in CAssignedTable table)
			{
				DynamicBuffer<CTableSetParts> dynamicBuffer;
				if (!this.<>4__this.RequireBuffer<CTableSetParts>(table.Table, out dynamicBuffer))
				{
					return;
				}
				foreach (CTableSetParts ctableSetParts in dynamicBuffer)
				{
					if (this.<>4__this.Has<CAppliance>(ctableSetParts))
					{
						this.ecb.AddComponent<CIsOnFire>(ctableSetParts);
					}
				}
			}

			// Token: 0x06000703 RID: 1795 RVA: 0x00022AE4 File Offset: 0x00020CE4
			public void ReadFromDisplayClass(ref CustomersLeavingSetFires.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000704 RID: 1796 RVA: 0x00022AFE File Offset: 0x00020CFE
			public void WriteToDisplayClass(ref CustomersLeavingSetFires.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x00022B18 File Offset: 0x00020D18
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000706 RID: 1798 RVA: 0x00022B5C File Offset: 0x00020D5C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, runtimes.runtime_settings.For(i), runtimes.runtime_table.For(i));
				}
			}

			// Token: 0x06000707 RID: 1799 RVA: 0x00022BE6 File Offset: 0x00020DE6
			public void ScheduleTimeInitialize(CustomersLeavingSetFires componentSystem, ref CustomersLeavingSetFires.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000708 RID: 1800 RVA: 0x00022C00 File Offset: 0x00020E00
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400058F RID: 1423
			public CustomersLeavingSetFires <>4__this;

			// Token: 0x04000590 RID: 1424
			public EntityCommandBuffer ecb;

			// Token: 0x04000591 RID: 1425
			private CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000592 RID: 1426
			[NativeDisableUnsafePtrRestriction]
			private unsafe CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000593 RID: 1427
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000248 RID: 584
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000709 RID: 1801 RVA: 0x00022C21 File Offset: 0x00020E21
				public void ScheduleTimeInitialize(CustomersLeavingSetFires componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600070A RID: 1802 RVA: 0x00022C58 File Offset: 0x00020E58
				public CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CustomersLeavingSetFires.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000594 RID: 1428
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000595 RID: 1429
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x04000596 RID: 1430
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000597 RID: 1431
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table;

				// Token: 0x02000249 RID: 585
				public struct Runtimes
				{
					// Token: 0x04000598 RID: 1432
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000599 RID: 1433
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;

					// Token: 0x0400059A RID: 1434
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x0400059B RID: 1435
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table;
				}
			}
		}
	}
}
