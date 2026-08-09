using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000414 RID: 1044
	[UpdateAfter(typeof(HandleBuffetUsers))]
	[UpdateInGroup(typeof(ItemTransferLatePrune))]
	public class HandleInvalidBuffetUsers : GameSystemBase
	{
		// Token: 0x06000B74 RID: 2932 RVA: 0x0002F874 File Offset: 0x0002DA74
		protected override void OnUpdate()
		{
			HandleInvalidBuffetUsers.<>c__DisplayClass0_0 CS$<>8__locals1 = default(HandleInvalidBuffetUsers.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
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

		// Token: 0x06000B76 RID: 2934 RVA: 0x0002F954 File Offset: 0x0002DB54
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = HandleInvalidBuffetUsers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0002F98C File Offset: 0x0002DB8C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CGoingToBuffet>(),
				ComponentType.ReadOnly<CBelongsToGroup>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000AF8 RID: 2808
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000AF9 RID: 2809
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000416 RID: 1046
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B7A RID: 2938 RVA: 0x0002FA14 File Offset: 0x0002DC14
			internal void OriginalLambdaBody(Entity e, ref CGoingToBuffet buffet, in CBelongsToGroup group)
			{
				if (!buffet.IsConfirmed)
				{
					CUnconfirmedBuffet cunconfirmedBuffet;
					if (!this.<>4__this.Require<CUnconfirmedBuffet>(e, out cunconfirmedBuffet))
					{
						this.ctx.Set<CUnconfirmedBuffet>(e, new CUnconfirmedBuffet
						{
							ExpiryTime = this.<>4__this.Time.TotalTime + 5f
						});
						return;
					}
					bool flag = cunconfirmedBuffet.ExpiryTime < this.<>4__this.Time.TotalTime;
					if (!flag)
					{
						flag |= this.<>4__this.Has<CGroupEating>(group.Group);
					}
					DynamicBuffer<CWaitingForItem> dynamicBuffer;
					if (!flag && this.<>4__this.Require<CWaitingForItem>(group.Group, out dynamicBuffer))
					{
						bool flag2 = false;
						foreach (CWaitingForItem cwaitingForItem in dynamicBuffer)
						{
							if (!cwaitingForItem.Satisfied && cwaitingForItem.MemberIndex == group.IndexInGroup)
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							flag = true;
						}
					}
					if (flag)
					{
						this.ctx.Set<CMoveToLocation>(e, buffet.PreviousInstruction);
						this.ctx.Remove<CGoingToBuffet>(e);
						this.ctx.Remove<CUnconfirmedBuffet>(e);
						return;
					}
				}
				else
				{
					this.ctx.Remove<CUnconfirmedBuffet>(e);
				}
			}

			// Token: 0x06000B7B RID: 2939 RVA: 0x0002FB54 File Offset: 0x0002DD54
			public void ReadFromDisplayClass(ref HandleInvalidBuffetUsers.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000B7C RID: 2940 RVA: 0x0002FB6E File Offset: 0x0002DD6E
			public void WriteToDisplayClass(ref HandleInvalidBuffetUsers.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000B7D RID: 2941 RVA: 0x0002FB88 File Offset: 0x0002DD88
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B7E RID: 2942 RVA: 0x0002FBCC File Offset: 0x0002DDCC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_buffet.For(i), runtimes.runtime_group.For(i));
				}
			}

			// Token: 0x06000B7F RID: 2943 RVA: 0x0002FC3F File Offset: 0x0002DE3F
			public void ScheduleTimeInitialize(HandleInvalidBuffetUsers componentSystem, ref HandleInvalidBuffetUsers.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000B80 RID: 2944 RVA: 0x0002FC58 File Offset: 0x0002DE58
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000AFC RID: 2812
			public HandleInvalidBuffetUsers <>4__this;

			// Token: 0x04000AFD RID: 2813
			public EntityContext ctx;

			// Token: 0x04000AFE RID: 2814
			private HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000AFF RID: 2815
			[NativeDisableUnsafePtrRestriction]
			private unsafe HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B00 RID: 2816
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000417 RID: 1047
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B81 RID: 2945 RVA: 0x0002FC79 File Offset: 0x0002DE79
				public void ScheduleTimeInitialize(HandleInvalidBuffetUsers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_buffet.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000B82 RID: 2946 RVA: 0x0002FCA4 File Offset: 0x0002DEA4
				public HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new HandleInvalidBuffetUsers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_buffet = this.forParameter_buffet.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000B01 RID: 2817
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B02 RID: 2818
				private LambdaParameterValueProvider_IComponentData<CGoingToBuffet> forParameter_buffet;

				// Token: 0x04000B03 RID: 2819
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CBelongsToGroup> forParameter_group;

				// Token: 0x02000418 RID: 1048
				public struct Runtimes
				{
					// Token: 0x04000B04 RID: 2820
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000B05 RID: 2821
					public LambdaParameterValueProvider_IComponentData<CGoingToBuffet>.Runtime runtime_buffet;

					// Token: 0x04000B06 RID: 2822
					public LambdaParameterValueProvider_IComponentData<CBelongsToGroup>.Runtime runtime_group;
				}
			}
		}
	}
}
