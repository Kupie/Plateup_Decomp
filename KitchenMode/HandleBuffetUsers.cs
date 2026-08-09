using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000409 RID: 1033
	[UpdateInGroup(typeof(ItemTransferLatePrune))]
	public class HandleBuffetUsers : GenericSystemBase
	{
		// Token: 0x06000B56 RID: 2902 RVA: 0x0002F08C File Offset: 0x0002D28C
		protected override void OnUpdate()
		{
			HandleBuffetUsers.<>c__DisplayClass0_0 CS$<>8__locals1 = default(HandleBuffetUsers.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0002F16C File Offset: 0x0002D36C
		private bool IsWithinDistance(Entity a, Entity buffet, float distance)
		{
			CPosition cposition;
			CPosition cposition2;
			return base.Require<CPosition>(a, out cposition) && base.Require<CPosition>(buffet, out cposition2) && (cposition.Position - cposition2.ForwardPosition).sqrMagnitude < distance * distance;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0002F1B2 File Offset: 0x0002D3B2
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HandleBuffetUsers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0002F1E8 File Offset: 0x0002D3E8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferAccept>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000ADF RID: 2783
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000AE0 RID: 2784
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200040B RID: 1035
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B5D RID: 2909 RVA: 0x0002F260 File Offset: 0x0002D460
			internal void OriginalLambdaBody(Entity e, ref CItemTransferAccept acceptance)
			{
				if (acceptance.Status == ItemAcceptStatus.Pruned)
				{
					return;
				}
				CItemTransferProposal citemTransferProposal;
				if (!this.<>4__this.Require<CItemTransferProposal>(acceptance.Proposal, out citemTransferProposal))
				{
					return;
				}
				if ((citemTransferProposal.Flags & TransferFlags.Buffet) == TransferFlags.Null)
				{
					return;
				}
				Entity source = citemTransferProposal.Source;
				Entity entity = default(Entity);
				COrderAcceptance corderAcceptance;
				CPartialOrderAcceptance cpartialOrderAcceptance;
				if (this.<>4__this.Require<COrderAcceptance>(e, out corderAcceptance))
				{
					DynamicBuffer<CGroupMember> dynamicBuffer;
					if (!this.<>4__this.RequireBuffer<CGroupMember>(corderAcceptance.Group, out dynamicBuffer))
					{
						return;
					}
					if (corderAcceptance.MemberIndex < 0 || corderAcceptance.MemberIndex >= dynamicBuffer.Length)
					{
						return;
					}
					entity = dynamicBuffer[corderAcceptance.MemberIndex].Customer;
				}
				else if (this.<>4__this.Require<CPartialOrderAcceptance>(e, out cpartialOrderAcceptance))
				{
					DynamicBuffer<CGroupMember> dynamicBuffer2;
					if (!this.<>4__this.RequireBuffer<CGroupMember>(cpartialOrderAcceptance.Group, out dynamicBuffer2))
					{
						return;
					}
					if (cpartialOrderAcceptance.MemberIndex < 0 || cpartialOrderAcceptance.MemberIndex >= dynamicBuffer2.Length)
					{
						return;
					}
					entity = dynamicBuffer2[cpartialOrderAcceptance.MemberIndex].Customer;
				}
				if (!this.<>4__this.IsWithinDistance(entity, source, 0.2f))
				{
					acceptance.PrunedBy = this.<>4__this;
					acceptance.Status = ItemAcceptStatus.Pruned;
					CGoingToBuffet cgoingToBuffet;
					if (this.<>4__this.Require<CGoingToBuffet>(entity, out cgoingToBuffet) && !this.<>4__this.Has<CUnconfirmedBuffet>(entity))
					{
						if (cgoingToBuffet.Buffet == source)
						{
							cgoingToBuffet.IsConfirmed = true;
							this.<>4__this.Set<CGoingToBuffet>(entity, cgoingToBuffet);
						}
						return;
					}
					CGoingToBuffet cgoingToBuffet2;
					CMoveToLocation cmoveToLocation;
					this.ctx.Set<CGoingToBuffet>(entity, new CGoingToBuffet
					{
						PreviousInstruction = (this.<>4__this.Require<CGoingToBuffet>(entity, out cgoingToBuffet2) ? cgoingToBuffet2.PreviousInstruction : (this.<>4__this.Require<CMoveToLocation>(entity, out cmoveToLocation) ? cmoveToLocation : default(CMoveToLocation))),
						Buffet = source,
						IsConfirmed = true
					});
					CPosition orDefault = this.<>4__this.GetOrDefault<CPosition>(source);
					this.ctx.Set<CMoveToLocation>(entity, new CMoveToLocation
					{
						StoppingDistance = 0.25f,
						Location = orDefault.ForwardPosition,
						DesiredFacing = orDefault - orDefault.ForwardPosition
					});
				}
			}

			// Token: 0x06000B5E RID: 2910 RVA: 0x0002F484 File Offset: 0x0002D684
			public void ReadFromDisplayClass(ref HandleBuffetUsers.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000B5F RID: 2911 RVA: 0x0002F49E File Offset: 0x0002D69E
			public void WriteToDisplayClass(ref HandleBuffetUsers.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000B60 RID: 2912 RVA: 0x0002F4B8 File Offset: 0x0002D6B8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B61 RID: 2913 RVA: 0x0002F4FC File Offset: 0x0002D6FC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_acceptance.For(i));
				}
			}

			// Token: 0x06000B62 RID: 2914 RVA: 0x0002F560 File Offset: 0x0002D760
			public void ScheduleTimeInitialize(HandleBuffetUsers componentSystem, ref HandleBuffetUsers.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000B63 RID: 2915 RVA: 0x0002F578 File Offset: 0x0002D778
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000AE3 RID: 2787
			public HandleBuffetUsers <>4__this;

			// Token: 0x04000AE4 RID: 2788
			public EntityContext ctx;

			// Token: 0x04000AE5 RID: 2789
			private HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000AE6 RID: 2790
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000AE7 RID: 2791
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200040C RID: 1036
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B64 RID: 2916 RVA: 0x0002F599 File Offset: 0x0002D799
				public void ScheduleTimeInitialize(HandleBuffetUsers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_acceptance.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000B65 RID: 2917 RVA: 0x0002F5B8 File Offset: 0x0002D7B8
				public HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_acceptance = this.forParameter_acceptance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000AE8 RID: 2792
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000AE9 RID: 2793
				private LambdaParameterValueProvider_IComponentData<CItemTransferAccept> forParameter_acceptance;

				// Token: 0x0200040D RID: 1037
				public struct Runtimes
				{
					// Token: 0x04000AEA RID: 2794
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000AEB RID: 2795
					public LambdaParameterValueProvider_IComponentData<CItemTransferAccept>.Runtime runtime_acceptance;
				}
			}
		}
	}
}
