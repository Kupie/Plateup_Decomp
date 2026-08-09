using System;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200017F RID: 383
	[Serializable]
	public class WorkshopActivatorView : UpdatableObjectView<WorkshopActivatorView.ViewData>
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x00019540 File Offset: 0x00017740
		protected override void UpdateData(WorkshopActivatorView.ViewData data)
		{
			if (this.Button)
			{
				this.Button.sharedMaterial = ((!data.IsReady) ? this.NotReady : (data.IsUnblocked ? this.Ready : this.Blocked));
			}
		}

		// Token: 0x04000439 RID: 1081
		[Header("References")]
		[SerializeField]
		private Material Ready;

		// Token: 0x0400043A RID: 1082
		[SerializeField]
		private Material NotReady;

		// Token: 0x0400043B RID: 1083
		[SerializeField]
		private Material Blocked;

		// Token: 0x0400043C RID: 1084
		[SerializeField]
		private Renderer Button;

		// Token: 0x02000180 RID: 384
		public class UpdateView : IncrementalViewSystemBase<WorkshopActivatorView.ViewData>
		{
			// Token: 0x06000467 RID: 1127 RVA: 0x00019588 File Offset: 0x00017788
			protected override void OnUpdate()
			{
				WorkshopActivatorView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(WorkshopActivatorView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.is_ready = false;
				CS$<>8__locals1.is_unblocked = false;
				Entity entity;
				if (base.TryGetSingletonEntity<SWorkshopOutput>(out entity))
				{
					SWorkshopOutput sworkshopOutput;
					CS$<>8__locals1.is_ready = base.Require<SWorkshopOutput>(entity, out sworkshopOutput) && sworkshopOutput.IsReady;
					CItemHolder citemHolder;
					CS$<>8__locals1.is_unblocked = base.Require<CItemHolder>(entity, out citemHolder) && citemHolder.HeldItem == default(Entity);
				}
				ForEachLambdaJobDescription entities = base.Entities;
				WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000469 RID: 1129 RVA: 0x000196D8 File Offset: 0x000178D8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = WorkshopActivatorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x00019710 File Offset: 0x00017910
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CWorkshopActivateButton>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400043D RID: 1085
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400043E RID: 1086
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000182 RID: 386
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600046D RID: 1133 RVA: 0x00019798 File Offset: 0x00017998
				internal void OriginalLambdaBody(Entity entity, in CLinkedView view)
				{
					this.<>4__this.SendUpdate(view, new WorkshopActivatorView.ViewData
					{
						IsReady = this.is_ready,
						IsUnblocked = this.is_unblocked
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x0600046E RID: 1134 RVA: 0x000197E0 File Offset: 0x000179E0
				public void ReadFromDisplayClass(ref WorkshopActivatorView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.is_ready = displayClass.is_ready;
					this.is_unblocked = displayClass.is_unblocked;
				}

				// Token: 0x0600046F RID: 1135 RVA: 0x00019806 File Offset: 0x00017A06
				public void WriteToDisplayClass(ref WorkshopActivatorView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.is_ready = this.is_ready;
					displayClass.is_unblocked = this.is_unblocked;
				}

				// Token: 0x06000470 RID: 1136 RVA: 0x0001982C File Offset: 0x00017A2C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000471 RID: 1137 RVA: 0x00019870 File Offset: 0x00017A70
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x06000472 RID: 1138 RVA: 0x000198D4 File Offset: 0x00017AD4
				public void ScheduleTimeInitialize(WorkshopActivatorView.UpdateView componentSystem, ref WorkshopActivatorView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000473 RID: 1139 RVA: 0x000198EC File Offset: 0x00017AEC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000442 RID: 1090
				public WorkshopActivatorView.UpdateView <>4__this;

				// Token: 0x04000443 RID: 1091
				public bool is_ready;

				// Token: 0x04000444 RID: 1092
				public bool is_unblocked;

				// Token: 0x04000445 RID: 1093
				private WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000446 RID: 1094
				[NativeDisableUnsafePtrRestriction]
				private unsafe WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000447 RID: 1095
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000183 RID: 387
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000474 RID: 1140 RVA: 0x0001990D File Offset: 0x00017B0D
					public void ScheduleTimeInitialize(WorkshopActivatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000475 RID: 1141 RVA: 0x0001992C File Offset: 0x00017B2C
					public WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new WorkshopActivatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000448 RID: 1096
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000449 RID: 1097
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x02000184 RID: 388
					public struct Runtimes
					{
						// Token: 0x0400044A RID: 1098
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400044B RID: 1099
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x02000185 RID: 389
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<WorkshopActivatorView.ViewData>
		{
			// Token: 0x06000476 RID: 1142 RVA: 0x00019971 File Offset: 0x00017B71
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<WorkshopActivatorView>(false);
			}

			// Token: 0x06000477 RID: 1143 RVA: 0x0001997A File Offset: 0x00017B7A
			public bool IsChangedFrom(WorkshopActivatorView.ViewData check)
			{
				return this.IsReady != check.IsReady || this.IsUnblocked != check.IsUnblocked;
			}

			// Token: 0x0400044C RID: 1100
			[Key(0)]
			public bool IsReady;

			// Token: 0x0400044D RID: 1101
			[Key(1)]
			public bool IsUnblocked;
		}
	}
}
