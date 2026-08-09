using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000262 RID: 610
	[UpdateInGroup(typeof(ItemTransferAccept), OrderLast = true)]
	public class MarkAcceptedTransfers : GenericSystemBase
	{
		// Token: 0x06000755 RID: 1877 RVA: 0x0001E85C File Offset: 0x0001CA5C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0001E919 File Offset: 0x0001CB19
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MarkAcceptedTransfers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0001E950 File Offset: 0x0001CB50
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CItemTransferAccept>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400065E RID: 1630
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400065F RID: 1631
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000263 RID: 611
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600075A RID: 1882 RVA: 0x0001E9B3 File Offset: 0x0001CBB3
			public void OriginalLambdaBody(Entity e, [In] ref CItemTransferAccept accept)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, in accept);
			}

			// Token: 0x0600075B RID: 1883 RVA: 0x0001E9C8 File Offset: 0x0001CBC8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600075C RID: 1884 RVA: 0x0001EA0C File Offset: 0x0001CC0C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_accept.For(i));
				}
			}

			// Token: 0x0600075D RID: 1885 RVA: 0x0001EA70 File Offset: 0x0001CC70
			public void ScheduleTimeInitialize(MarkAcceptedTransfers componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600075E RID: 1886 RVA: 0x0001EA88 File Offset: 0x0001CC88
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000660 RID: 1632
			public MarkAcceptedTransfers hostInstance;

			// Token: 0x04000661 RID: 1633
			private MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000662 RID: 1634
			[NativeDisableUnsafePtrRestriction]
			private unsafe MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000663 RID: 1635
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000264 RID: 612
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600075F RID: 1887 RVA: 0x0001EAA9 File Offset: 0x0001CCA9
				public void ScheduleTimeInitialize(MarkAcceptedTransfers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_accept.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000760 RID: 1888 RVA: 0x0001EAC8 File Offset: 0x0001CCC8
				public MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MarkAcceptedTransfers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_accept = this.forParameter_accept.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000664 RID: 1636
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000665 RID: 1637
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemTransferAccept> forParameter_accept;

				// Token: 0x02000265 RID: 613
				public struct Runtimes
				{
					// Token: 0x04000666 RID: 1638
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000667 RID: 1639
					public LambdaParameterValueProvider_IComponentData<CItemTransferAccept>.Runtime runtime_accept;
				}
			}
		}
	}
}
