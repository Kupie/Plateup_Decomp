using System;
using System.Collections.Generic;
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
	// Token: 0x02000186 RID: 390
	[Serializable]
	public class WorkshopMachineView : UpdatableObjectView<WorkshopMachineView.ViewData>
	{
		// Token: 0x06000478 RID: 1144 RVA: 0x000199A0 File Offset: 0x00017BA0
		protected override void UpdateData(WorkshopMachineView.ViewData view_data)
		{
			if (WorkshopMachineView.LastNonce == view_data.Nonce)
			{
				return;
			}
			WorkshopMachineView.LastNonce = view_data.Nonce;
			this.SetItem(0, view_data.Item1);
			this.SetItem(1, view_data.Item2);
			this.SetItem(2, view_data.Item3);
			this.Animator.Play("Craft");
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00019A00 File Offset: 0x00017C00
		protected void SetItem(int index, int id)
		{
			if (index < 0 || index > 2)
			{
				return;
			}
			this.Containers[index].transform.RemoveChildren();
			if (id == 0)
			{
				return;
			}
			CrateView crateView = global::UnityEngine.Object.Instantiate<CrateView>(this.Prefab);
			crateView.transform.ParentTo(this.Containers[index]);
			crateView.UpdateData(new CrateView.ViewData
			{
				Prefab = id
			});
			this.Items[index] = crateView;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00019A7C File Offset: 0x00017C7C
		[UsedImplicitly]
		public void OnAnimationComplete()
		{
			this.SetItem(0, 0);
			this.SetItem(1, 0);
			this.SetItem(2, 0);
		}

		// Token: 0x0400044E RID: 1102
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x0400044F RID: 1103
		[SerializeField]
		private List<GameObject> Containers = new List<GameObject>();

		// Token: 0x04000450 RID: 1104
		[SerializeField]
		private CrateView Prefab;

		// Token: 0x04000451 RID: 1105
		[Header("State")]
		private static int LastNonce;

		// Token: 0x04000452 RID: 1106
		private List<CrateView> Items = new List<CrateView> { null, null, null };

		// Token: 0x02000187 RID: 391
		public class UpdateView : IncrementalViewSystemBase<WorkshopMachineView.ViewData>
		{
			// Token: 0x0600047C RID: 1148 RVA: 0x00019ACC File Offset: 0x00017CCC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600047F RID: 1151 RVA: 0x00019BAD File Offset: 0x00017DAD
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = WorkshopMachineView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000480 RID: 1152 RVA: 0x00019BE4 File Offset: 0x00017DE4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CWorkshopMachine>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000453 RID: 1107
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000454 RID: 1108
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000188 RID: 392
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000481 RID: 1153 RVA: 0x00019C57 File Offset: 0x00017E57
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CWorkshopMachine machine)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in machine);
				}

				// Token: 0x06000482 RID: 1154 RVA: 0x00019C74 File Offset: 0x00017E74
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000483 RID: 1155 RVA: 0x00019CB8 File Offset: 0x00017EB8
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_machine.For(i));
					}
				}

				// Token: 0x06000484 RID: 1156 RVA: 0x00019D3A File Offset: 0x00017F3A
				public void ScheduleTimeInitialize(WorkshopMachineView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000485 RID: 1157 RVA: 0x00019D54 File Offset: 0x00017F54
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000455 RID: 1109
				public WorkshopMachineView.UpdateView hostInstance;

				// Token: 0x04000456 RID: 1110
				private WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000457 RID: 1111
				[NativeDisableUnsafePtrRestriction]
				private unsafe WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000458 RID: 1112
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000189 RID: 393
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000486 RID: 1158 RVA: 0x00019D75 File Offset: 0x00017F75
					public void ScheduleTimeInitialize(WorkshopMachineView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_machine.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000487 RID: 1159 RVA: 0x00019DAC File Offset: 0x00017FAC
					public WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new WorkshopMachineView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_machine = this.forParameter_machine.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000459 RID: 1113
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400045A RID: 1114
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400045B RID: 1115
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400045C RID: 1116
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CWorkshopMachine> forParameter_machine;

					// Token: 0x0200018A RID: 394
					public struct Runtimes
					{
						// Token: 0x0400045D RID: 1117
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400045E RID: 1118
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400045F RID: 1119
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000460 RID: 1120
						public LambdaParameterValueProvider_IComponentData<CWorkshopMachine>.Runtime runtime_machine;
					}
				}
			}
		}

		// Token: 0x0200018B RID: 395
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<WorkshopMachineView.ViewData>
		{
			// Token: 0x06000488 RID: 1160 RVA: 0x00019E1D File Offset: 0x0001801D
			public bool IsChangedFrom(WorkshopMachineView.ViewData check)
			{
				return this.Nonce != check.Nonce;
			}

			// Token: 0x06000489 RID: 1161 RVA: 0x00019E30 File Offset: 0x00018030
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<WorkshopMachineView>(false);
			}

			// Token: 0x04000461 RID: 1121
			[Key(0)]
			public int Item1;

			// Token: 0x04000462 RID: 1122
			[Key(1)]
			public int Item2;

			// Token: 0x04000463 RID: 1123
			[Key(2)]
			public int Item3;

			// Token: 0x04000464 RID: 1124
			[Key(3)]
			public int Nonce;
		}
	}
}
