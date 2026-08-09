using System;
using System.Runtime.InteropServices;
using Kitchen.Modules;
using KitchenData;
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
	// Token: 0x020005EB RID: 1515
	[Serializable]
	public class TableIndicatorView : UpdatableObjectView<TableIndicatorView.ViewData>
	{
		// Token: 0x06001142 RID: 4418 RVA: 0x00049EA7 File Offset: 0x000480A7
		public override void Initialise()
		{
			base.Initialise();
			this.Animator.Update(0f);
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x00049EC0 File Offset: 0x000480C0
		private void Update()
		{
			bool flag = !ViewStateCommunicator.Main.HasPopup();
			if (this.Container.activeSelf != flag)
			{
				this.Container.SetActive(flag);
			}
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00049EF8 File Offset: 0x000480F8
		protected override void UpdateData(TableIndicatorView.ViewData view_data)
		{
			TableIndicatorView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.Count != data.Count)
			{
				this.CountText.text = string.Format("{0}", this.Data.Count);
			}
			if (view_data.IsBeingLookedAt != data.IsBeingLookedAt || !view_data.Effectors.IsEquivalent(data.Effectors, false))
			{
				this.IconsExpanded.Clear();
				this.Icons.Clear();
				IconSetElement iconSetElement = (view_data.IsBeingLookedAt ? this.IconsExpanded : this.Icons);
				int[] array = view_data.Effectors.AsArray();
				Array.Sort<int>(array);
				foreach (int num in array)
				{
					EffectRepresentation effectRepresentation;
					if (GameData.Main.TryGet<EffectRepresentation>(num, out effectRepresentation, false))
					{
						if (effectRepresentation.Name != "")
						{
							iconSetElement.Add(effectRepresentation.Icon, effectRepresentation.Name + ": " + effectRepresentation.Description);
						}
						else
						{
							iconSetElement.Add(effectRepresentation.Icon, effectRepresentation.Description ?? "");
						}
					}
				}
				if (!view_data.IsBeingLookedAt)
				{
					iconSetElement.Centre();
				}
			}
		}

		// Token: 0x040010CA RID: 4298
		[SerializeField]
		[Header("References")]
		private GameObject Container;

		// Token: 0x040010CB RID: 4299
		[SerializeField]
		private Animator Animator;

		// Token: 0x040010CC RID: 4300
		[SerializeField]
		private TextMeshPro CountText;

		// Token: 0x040010CD RID: 4301
		[SerializeField]
		private IconSetElement Icons;

		// Token: 0x040010CE RID: 4302
		[SerializeField]
		private IconSetElement IconsExpanded;

		// Token: 0x040010CF RID: 4303
		[Header("State")]
		private TableIndicatorView.ViewData Data;

		// Token: 0x020005EC RID: 1516
		public class UpdateView : IncrementalViewSystemBase<TableIndicatorView.ViewData>
		{
			// Token: 0x06001146 RID: 4422 RVA: 0x0004A044 File Offset: 0x00048244
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06001149 RID: 4425 RVA: 0x0004A190 File Offset: 0x00048390
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = TableIndicatorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600114A RID: 4426 RVA: 0x0004A1C8 File Offset: 0x000483C8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CTableSetIndicator>(),
					ComponentType.ReadOnly<CIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040010D0 RID: 4304
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040010D1 RID: 4305
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020005ED RID: 1517
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600114B RID: 4427 RVA: 0x0004A24B File Offset: 0x0004844B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CTableSetIndicator indicator, [In] ref CIndicator table_set)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in indicator, in table_set);
				}

				// Token: 0x0600114C RID: 4428 RVA: 0x0004A26C File Offset: 0x0004846C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600114D RID: 4429 RVA: 0x0004A2B0 File Offset: 0x000484B0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_indicator.For(i), runtimes.runtime_table_set.For(i));
					}
				}

				// Token: 0x0600114E RID: 4430 RVA: 0x0004A341 File Offset: 0x00048541
				public void ScheduleTimeInitialize(TableIndicatorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600114F RID: 4431 RVA: 0x0004A35C File Offset: 0x0004855C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040010D2 RID: 4306
				public TableIndicatorView.UpdateView hostInstance;

				// Token: 0x040010D3 RID: 4307
				private TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040010D4 RID: 4308
				[NativeDisableUnsafePtrRestriction]
				private unsafe TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040010D5 RID: 4309
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020005EE RID: 1518
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06001150 RID: 4432 RVA: 0x0004A380 File Offset: 0x00048580
					public void ScheduleTimeInitialize(TableIndicatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_table_set.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06001151 RID: 4433 RVA: 0x0004A3D0 File Offset: 0x000485D0
					public TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new TableIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_table_set = this.forParameter_table_set.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040010D6 RID: 4310
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040010D7 RID: 4311
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040010D8 RID: 4312
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040010D9 RID: 4313
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CTableSetIndicator> forParameter_indicator;

					// Token: 0x040010DA RID: 4314
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CIndicator> forParameter_table_set;

					// Token: 0x020005EF RID: 1519
					public struct Runtimes
					{
						// Token: 0x040010DB RID: 4315
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040010DC RID: 4316
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040010DD RID: 4317
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040010DE RID: 4318
						public LambdaParameterValueProvider_IComponentData<CTableSetIndicator>.Runtime runtime_indicator;

						// Token: 0x040010DF RID: 4319
						public LambdaParameterValueProvider_IComponentData<CIndicator>.Runtime runtime_table_set;
					}
				}
			}
		}

		// Token: 0x020005F0 RID: 1520
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<TableIndicatorView.ViewData>
		{
			// Token: 0x06001152 RID: 4434 RVA: 0x0004A458 File Offset: 0x00048658
			public bool IsChangedFrom(TableIndicatorView.ViewData check)
			{
				return this.Count != check.Count || this.Decorations.IsChangedFrom(check.Decorations) || this.IsBeingLookedAt != check.IsBeingLookedAt || !this.Effectors.IsEquivalent(check.Effectors, false);
			}

			// Token: 0x040010E0 RID: 4320
			[Key(0)]
			public int Count;

			// Token: 0x040010E1 RID: 4321
			[Key(1)]
			public DecorationValues Decorations;

			// Token: 0x040010E2 RID: 4322
			[Key(2)]
			public bool IsBeingLookedAt;

			// Token: 0x040010E3 RID: 4323
			[Key(3)]
			public ItemList Effectors;
		}
	}
}
