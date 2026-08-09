using System;
using System.Runtime.InteropServices;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000414 RID: 1044
	[Serializable]
	public class PlayerPingView : UpdatableObjectView<PlayerPingView.ViewData>
	{
		// Token: 0x06000BC1 RID: 3009 RVA: 0x0003559E File Offset: 0x0003379E
		protected override void UpdateData(PlayerPingView.ViewData view_data)
		{
			base.RegisterDisposable<Material>(this.Renderer.material).SetColor(PlayerPingView.PlayerColour, view_data.Colour);
		}

		// Token: 0x04000ADA RID: 2778
		[Header("References")]
		[SerializeField]
		private Renderer Renderer;

		// Token: 0x04000ADB RID: 2779
		private static readonly int PlayerColour = Shader.PropertyToID("_PlayerColour");

		// Token: 0x02000415 RID: 1045
		public class UpdateView : IncrementalViewSystemBase<PlayerPingView.ViewData>
		{
			// Token: 0x06000BC4 RID: 3012 RVA: 0x000355DC File Offset: 0x000337DC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000BC7 RID: 3015 RVA: 0x00035697 File Offset: 0x00033897
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = PlayerPingView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000BC8 RID: 3016 RVA: 0x000356CC File Offset: 0x000338CC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CPlayerPing>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000ADC RID: 2780
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000ADD RID: 2781
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000416 RID: 1046
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000BC9 RID: 3017 RVA: 0x0003573F File Offset: 0x0003393F
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CPlayerPing ping)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in ping);
				}

				// Token: 0x06000BCA RID: 3018 RVA: 0x0003575C File Offset: 0x0003395C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000BCB RID: 3019 RVA: 0x000357A0 File Offset: 0x000339A0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_ping.For(i));
					}
				}

				// Token: 0x06000BCC RID: 3020 RVA: 0x00035822 File Offset: 0x00033A22
				public void ScheduleTimeInitialize(PlayerPingView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000BCD RID: 3021 RVA: 0x0003583C File Offset: 0x00033A3C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000ADE RID: 2782
				public PlayerPingView.UpdateView hostInstance;

				// Token: 0x04000ADF RID: 2783
				private PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000AE0 RID: 2784
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000AE1 RID: 2785
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000417 RID: 1047
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000BCE RID: 3022 RVA: 0x0003585D File Offset: 0x00033A5D
					public void ScheduleTimeInitialize(PlayerPingView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_ping.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000BCF RID: 3023 RVA: 0x00035894 File Offset: 0x00033A94
					public PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlayerPingView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_ping = this.forParameter_ping.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000AE2 RID: 2786
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000AE3 RID: 2787
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000AE4 RID: 2788
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000AE5 RID: 2789
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPlayerPing> forParameter_ping;

					// Token: 0x02000418 RID: 1048
					public struct Runtimes
					{
						// Token: 0x04000AE6 RID: 2790
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000AE7 RID: 2791
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000AE8 RID: 2792
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000AE9 RID: 2793
						public LambdaParameterValueProvider_IComponentData<CPlayerPing>.Runtime runtime_ping;
					}
				}
			}
		}

		// Token: 0x02000419 RID: 1049
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<PlayerPingView.ViewData>
		{
			// Token: 0x06000BD0 RID: 3024 RVA: 0x00035905 File Offset: 0x00033B05
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<PlayerPingView>(false);
			}

			// Token: 0x06000BD1 RID: 3025 RVA: 0x0003590E File Offset: 0x00033B0E
			public bool IsChangedFrom(PlayerPingView.ViewData check)
			{
				return this.Colour != check.Colour;
			}

			// Token: 0x04000AEA RID: 2794
			[Key(0)]
			public Color Colour;
		}
	}
}
