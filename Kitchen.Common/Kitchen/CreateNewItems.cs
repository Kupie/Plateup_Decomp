using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200023C RID: 572
	[UpdateInGroup(typeof(CreationGroup))]
	public class CreateNewItems : GenericSystemBase
	{
		// Token: 0x060006D9 RID: 1753 RVA: 0x0001C01A File Offset: 0x0001A21A
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CCreateItem) }));
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001C388 File Offset: 0x0001A588
		protected override void OnUpdate()
		{
			CreateNewItems.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CreateNewItems.<>c__DisplayClass1_0);
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.PostCreation);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			ForEachLambdaJobDescription entities = base.Entities;
			CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001C44C File Offset: 0x0001A64C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateNewItems.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001C484 File Offset: 0x0001A684
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCreateItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040005F8 RID: 1528
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040005F9 RID: 1529
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200023E RID: 574
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006E0 RID: 1760 RVA: 0x0001C4FC File Offset: 0x0001A6FC
			internal void OriginalLambdaBody(Entity e, in CCreateItem instruction)
			{
				Entity holder = instruction.Holder;
				this.ctx.CreateItem(e, instruction.ID);
				if (holder != default(Entity))
				{
					this.ctx.UpdateHolder(e, holder);
				}
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x0001C541 File Offset: 0x0001A741
			public void ReadFromDisplayClass(ref CreateNewItems.<>c__DisplayClass1_0 displayClass)
			{
				this.ctx = displayClass.ctx;
			}

			// Token: 0x060006E2 RID: 1762 RVA: 0x0001C54F File Offset: 0x0001A74F
			public void WriteToDisplayClass(ref CreateNewItems.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ctx = this.ctx;
			}

			// Token: 0x060006E3 RID: 1763 RVA: 0x0001C560 File Offset: 0x0001A760
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006E4 RID: 1764 RVA: 0x0001C5A4 File Offset: 0x0001A7A4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_instruction.For(i));
				}
			}

			// Token: 0x060006E5 RID: 1765 RVA: 0x0001C608 File Offset: 0x0001A808
			public void ScheduleTimeInitialize(CreateNewItems componentSystem, ref CreateNewItems.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006E6 RID: 1766 RVA: 0x0001C620 File Offset: 0x0001A820
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040005FB RID: 1531
			public EntityContext ctx;

			// Token: 0x040005FC RID: 1532
			private CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040005FD RID: 1533
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040005FE RID: 1534
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200023F RID: 575
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006E7 RID: 1767 RVA: 0x0001C641 File Offset: 0x0001A841
				public void ScheduleTimeInitialize(CreateNewItems componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_instruction.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006E8 RID: 1768 RVA: 0x0001C660 File Offset: 0x0001A860
				public CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateNewItems.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_instruction = this.forParameter_instruction.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040005FF RID: 1535
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000600 RID: 1536
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreateItem> forParameter_instruction;

				// Token: 0x02000240 RID: 576
				public struct Runtimes
				{
					// Token: 0x04000601 RID: 1537
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000602 RID: 1538
					public LambdaParameterValueProvider_IComponentData<CCreateItem>.Runtime runtime_instruction;
				}
			}
		}
	}
}
