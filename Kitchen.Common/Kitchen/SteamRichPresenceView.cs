using System;
using MessagePack;
using Platforms;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000346 RID: 838
	public class SteamRichPresenceView : UpdatableObjectView<SteamRichPresenceView.ViewData>
	{
		// Token: 0x060009E6 RID: 2534 RVA: 0x0002C05C File Offset: 0x0002A25C
		protected override void UpdateData(SteamRichPresenceView.ViewData view_data)
		{
			RichPresenceData richPresenceData = view_data.Data.Convert();
			richPresenceData.Heat = view_data.HeatLevel;
			Platform.Current.ReceiveRichPresenceData(richPresenceData);
		}

		// Token: 0x02000347 RID: 839
		public class UpdateView : IncrementalViewSystemBase<SteamRichPresenceView.ViewData>
		{
			// Token: 0x060009E8 RID: 2536 RVA: 0x0002C098 File Offset: 0x0002A298
			protected override void OnUpdate()
			{
				SteamRichPresenceView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(SteamRichPresenceView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.heat = base.GetOrDefault<SRunHeat>().Level;
				ForEachLambdaJobDescription entities = base.Entities;
				SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x060009EA RID: 2538 RVA: 0x0002C15C File Offset: 0x0002A35C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = SteamRichPresenceView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060009EB RID: 2539 RVA: 0x0002C194 File Offset: 0x0002A394
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CRichPresenceData>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040008E6 RID: 2278
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040008E7 RID: 2279
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000349 RID: 841
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060009EE RID: 2542 RVA: 0x0002C21C File Offset: 0x0002A41C
				internal void OriginalLambdaBody(Entity entity, in CLinkedView linked_view, in CRichPresenceData data)
				{
					this.<>4__this.SendUpdate(linked_view, new SteamRichPresenceView.ViewData
					{
						Data = data,
						HeatLevel = this.heat
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x060009EF RID: 2543 RVA: 0x0002C264 File Offset: 0x0002A464
				public void ReadFromDisplayClass(ref SteamRichPresenceView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.heat = displayClass.heat;
				}

				// Token: 0x060009F0 RID: 2544 RVA: 0x0002C27E File Offset: 0x0002A47E
				public void WriteToDisplayClass(ref SteamRichPresenceView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.heat = this.heat;
				}

				// Token: 0x060009F1 RID: 2545 RVA: 0x0002C298 File Offset: 0x0002A498
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060009F2 RID: 2546 RVA: 0x0002C2DC File Offset: 0x0002A4DC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_data.For(i));
					}
				}

				// Token: 0x060009F3 RID: 2547 RVA: 0x0002C34F File Offset: 0x0002A54F
				public void ScheduleTimeInitialize(SteamRichPresenceView.UpdateView componentSystem, ref SteamRichPresenceView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x060009F4 RID: 2548 RVA: 0x0002C368 File Offset: 0x0002A568
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040008EA RID: 2282
				public SteamRichPresenceView.UpdateView <>4__this;

				// Token: 0x040008EB RID: 2283
				public int heat;

				// Token: 0x040008EC RID: 2284
				private SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040008ED RID: 2285
				[NativeDisableUnsafePtrRestriction]
				private unsafe SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040008EE RID: 2286
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200034A RID: 842
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060009F5 RID: 2549 RVA: 0x0002C389 File Offset: 0x0002A589
					public void ScheduleTimeInitialize(SteamRichPresenceView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_data.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060009F6 RID: 2550 RVA: 0x0002C3B4 File Offset: 0x0002A5B4
					public SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new SteamRichPresenceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_data = this.forParameter_data.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040008EF RID: 2287
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040008F0 RID: 2288
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040008F1 RID: 2289
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CRichPresenceData> forParameter_data;

					// Token: 0x0200034B RID: 843
					public struct Runtimes
					{
						// Token: 0x040008F2 RID: 2290
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040008F3 RID: 2291
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040008F4 RID: 2292
						public LambdaParameterValueProvider_IComponentData<CRichPresenceData>.Runtime runtime_data;
					}
				}
			}
		}

		// Token: 0x0200034C RID: 844
		[MessagePackObject(false)]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<SteamRichPresenceView.ViewData>
		{
			// Token: 0x060009F7 RID: 2551 RVA: 0x0002C410 File Offset: 0x0002A610
			public bool IsChangedFrom(SteamRichPresenceView.ViewData check)
			{
				return this.Data.IsInGame != check.Data.IsInGame || this.Data.Day != check.Data.Day || this.Data.IsMultiplayer != check.Data.IsMultiplayer || this.Data.Players != check.Data.Players || this.HeatLevel != check.HeatLevel;
			}

			// Token: 0x040008F5 RID: 2293
			[Key(0)]
			public CRichPresenceData Data;

			// Token: 0x040008F6 RID: 2294
			[Key(1)]
			public int HeatLevel;
		}
	}
}
