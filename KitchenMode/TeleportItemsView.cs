using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000356 RID: 854
	[Serializable]
	public class TeleportItemsView : UpdatableObjectView<TeleportItemsView.ViewData>
	{
		// Token: 0x060009D8 RID: 2520 RVA: 0x00027DB0 File Offset: 0x00025FB0
		protected override void UpdateData(TeleportItemsView.ViewData view_data)
		{
			TeleportItemsView.ViewData data = this.Data;
			this.Data = view_data;
			if (data.GroupID != view_data.GroupID && this.GroupIdentifiers != null)
			{
				foreach (TextMeshPro textMeshPro in this.GroupIdentifiers)
				{
					if (textMeshPro != null)
					{
						textMeshPro.gameObject.SetActive(view_data.GroupID != 0);
						textMeshPro.text = view_data.GroupID.ToString();
					}
				}
			}
			if (!data.HasReceivedTeleport && view_data.HasReceivedTeleport && this.Animator != null)
			{
				this.Animator.SetTrigger(TeleportItemsView.TeleportReceive);
			}
			if (!data.HasSentTeleport && view_data.HasSentTeleport && this.Animator != null)
			{
				this.Animator.SetTrigger(TeleportItemsView.TeleportSend);
			}
		}

		// Token: 0x04000915 RID: 2325
		[Header("References")]
		[SerializeField]
		private List<TextMeshPro> GroupIdentifiers;

		// Token: 0x04000916 RID: 2326
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000917 RID: 2327
		[Header("State")]
		private TeleportItemsView.ViewData Data;

		// Token: 0x04000918 RID: 2328
		private static readonly int TeleportReceive = Animator.StringToHash("TeleportReceive");

		// Token: 0x04000919 RID: 2329
		private static readonly int TeleportSend = Animator.StringToHash("TeleportSend");

		// Token: 0x02000357 RID: 855
		public class UpdateView : IncrementalViewSystemBase<TeleportItemsView.ViewData>
		{
			// Token: 0x060009DB RID: 2523 RVA: 0x00027ED4 File Offset: 0x000260D4
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060009DE RID: 2526 RVA: 0x00027FBA File Offset: 0x000261BA
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = TeleportItemsView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060009DF RID: 2527 RVA: 0x00027FF0 File Offset: 0x000261F0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CConveyTeleport>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400091A RID: 2330
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400091B RID: 2331
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000358 RID: 856
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060009E0 RID: 2528 RVA: 0x00028063 File Offset: 0x00026263
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CConveyTeleport teleport, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in teleport, in linked_view);
				}

				// Token: 0x060009E1 RID: 2529 RVA: 0x00028080 File Offset: 0x00026280
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060009E2 RID: 2530 RVA: 0x000280C4 File Offset: 0x000262C4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_teleport.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x060009E3 RID: 2531 RVA: 0x00028146 File Offset: 0x00026346
				public void ScheduleTimeInitialize(TeleportItemsView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060009E4 RID: 2532 RVA: 0x00028160 File Offset: 0x00026360
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400091C RID: 2332
				public TeleportItemsView.UpdateView hostInstance;

				// Token: 0x0400091D RID: 2333
				private TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400091E RID: 2334
				[NativeDisableUnsafePtrRestriction]
				private unsafe TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400091F RID: 2335
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000359 RID: 857
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060009E5 RID: 2533 RVA: 0x00028181 File Offset: 0x00026381
					public void ScheduleTimeInitialize(TeleportItemsView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_teleport.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060009E6 RID: 2534 RVA: 0x000281B8 File Offset: 0x000263B8
					public TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new TeleportItemsView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_teleport = this.forParameter_teleport.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000920 RID: 2336
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000921 RID: 2337
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000922 RID: 2338
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CConveyTeleport> forParameter_teleport;

					// Token: 0x04000923 RID: 2339
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0200035A RID: 858
					public struct Runtimes
					{
						// Token: 0x04000924 RID: 2340
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000925 RID: 2341
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000926 RID: 2342
						public LambdaParameterValueProvider_IComponentData<CConveyTeleport>.Runtime runtime_teleport;

						// Token: 0x04000927 RID: 2343
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x0200035B RID: 859
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<TeleportItemsView.ViewData>
		{
			// Token: 0x060009E7 RID: 2535 RVA: 0x00028229 File Offset: 0x00026429
			public bool IsChangedFrom(TeleportItemsView.ViewData check)
			{
				return this.HasReceivedTeleport != check.HasReceivedTeleport || this.HasSentTeleport != check.HasSentTeleport || this.GroupID != check.GroupID;
			}

			// Token: 0x060009E8 RID: 2536 RVA: 0x0002825A File Offset: 0x0002645A
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<TeleportItemsView>(false);
			}

			// Token: 0x04000928 RID: 2344
			[Key(0)]
			public bool HasReceivedTeleport;

			// Token: 0x04000929 RID: 2345
			[Key(1)]
			public bool HasSentTeleport;

			// Token: 0x0400092A RID: 2346
			[Key(2)]
			public int GroupID;
		}
	}
}
