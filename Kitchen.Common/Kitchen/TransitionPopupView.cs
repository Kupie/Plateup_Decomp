using System;
using System.Runtime.InteropServices;
using JetBrains.Annotations;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001F4 RID: 500
	public class TransitionPopupView : BaseDismissableView<TransitionPopupView.ViewData, TransitionPopupView.ResponseData>
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x0001A49E File Offset: 0x0001869E
		private void Start()
		{
			ScreenshotCamera.PrimaryCamera.RequestScreenshot();
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001A4AA File Offset: 0x000186AA
		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void UpdateData(TransitionPopupView.ViewData view_data)
		{
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001A4B2 File Offset: 0x000186B2
		public override void Remove()
		{
			this.Animator.Play("Fade Out");
			this.Animator.updateMode = AnimatorUpdateMode.Normal;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001A4D0 File Offset: 0x000186D0
		[UsedImplicitly]
		public void FadeOutComplete()
		{
			this.ShouldRemove = true;
			this.Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001A4E5 File Offset: 0x000186E5
		[UsedImplicitly]
		public void FadeInComplete()
		{
			this.IsComplete = true;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001A4E5 File Offset: 0x000186E5
		[UsedImplicitly]
		public void FadeOutStart()
		{
			this.IsComplete = true;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001A4EE File Offset: 0x000186EE
		private void Update()
		{
			if (this.ShouldRemove)
			{
				base.Remove();
			}
		}

		// Token: 0x04000568 RID: 1384
		[SerializeField]
		[Header("References")]
		private Animator Animator;

		// Token: 0x04000569 RID: 1385
		[Header("State")]
		private bool ShouldRemove;

		// Token: 0x020001F5 RID: 501
		public class UpdateView : ResponsiveViewSystemBase<TransitionPopupView.ViewData, TransitionPopupView.ResponseData>
		{
			// Token: 0x06000673 RID: 1651 RVA: 0x0001A508 File Offset: 0x00018708
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000676 RID: 1654 RVA: 0x0001A5D7 File Offset: 0x000187D7
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = TransitionPopupView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000677 RID: 1655 RVA: 0x0001A60C File Offset: 0x0001880C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<ManageTransitions.STransitionPopup>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400056A RID: 1386
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400056B RID: 1387
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020001F7 RID: 503
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600067A RID: 1658 RVA: 0x0001A688 File Offset: 0x00018888
				public void OriginalLambdaBody(Entity entity, ref ManageTransitions.STransitionPopup info, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, ref info, in linked_view);
				}

				// Token: 0x0600067B RID: 1659 RVA: 0x0001A6A4 File Offset: 0x000188A4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600067C RID: 1660 RVA: 0x0001A6E8 File Offset: 0x000188E8
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_info.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x0600067D RID: 1661 RVA: 0x0001A75B File Offset: 0x0001895B
				public void ScheduleTimeInitialize(TransitionPopupView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600067E RID: 1662 RVA: 0x0001A774 File Offset: 0x00018974
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400056D RID: 1389
				public TransitionPopupView.UpdateView hostInstance;

				// Token: 0x0400056E RID: 1390
				private TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400056F RID: 1391
				[NativeDisableUnsafePtrRestriction]
				private unsafe TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000570 RID: 1392
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020001F8 RID: 504
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600067F RID: 1663 RVA: 0x0001A795 File Offset: 0x00018995
					public void ScheduleTimeInitialize(TransitionPopupView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000680 RID: 1664 RVA: 0x0001A7C0 File Offset: 0x000189C0
					public TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new TransitionPopupView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000571 RID: 1393
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000572 RID: 1394
					private LambdaParameterValueProvider_IComponentData<ManageTransitions.STransitionPopup> forParameter_info;

					// Token: 0x04000573 RID: 1395
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x020001F9 RID: 505
					public struct Runtimes
					{
						// Token: 0x04000574 RID: 1396
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000575 RID: 1397
						public LambdaParameterValueProvider_IComponentData<ManageTransitions.STransitionPopup>.Runtime runtime_info;

						// Token: 0x04000576 RID: 1398
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x020001FA RID: 506
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<TransitionPopupView.ViewData>
		{
			// Token: 0x06000681 RID: 1665 RVA: 0x000031ED File Offset: 0x000013ED
			public bool IsChangedFrom(TransitionPopupView.ViewData check)
			{
				return true;
			}
		}

		// Token: 0x020001FB RID: 507
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData, IDismissableResponse
		{
			// Token: 0x1700004F RID: 79
			// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001A81A File Offset: 0x00018A1A
			// (set) Token: 0x06000683 RID: 1667 RVA: 0x0001A822 File Offset: 0x00018A22
			[Key(0)]
			public bool IsComplete { readonly get; set; }
		}
	}
}
