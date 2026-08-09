using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class NewsItemView : UpdatableObjectView<NewsItemView.ViewData>
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00004E70 File Offset: 0x00003070
		public override void SetPosition(UpdateViewPositionData pos)
		{
			Transform transform = base.transform;
			this.BasePosition = transform.localPosition;
			this.TargetPosition = pos.Position;
			this.MovementTransitionTime = Time.unscaledTime;
			transform.localRotation = pos.Rotation;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004EB3 File Offset: 0x000030B3
		protected override void UpdatePosition()
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004EB8 File Offset: 0x000030B8
		private void Update()
		{
			float num = Time.unscaledTime - this.MovementTransitionTime;
			if (num <= 1f)
			{
				base.transform.localPosition = this.BasePosition + this.MovementCurve.Evaluate(Mathf.Clamp01(num)) * (this.TargetPosition - this.BasePosition);
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004F18 File Offset: 0x00003118
		protected override void UpdateData(NewsItemView.ViewData view_data)
		{
			this.RewardItem = view_data.RewardID;
			if (this.ActiveContainer == null)
			{
				this.ActiveContainer = global::UnityEngine.Object.Instantiate<GameObject>(this.Containers.First((NewsItemView.EffectLookup e) => e.Type == view_data.Type).Prefab);
				this.ActiveContainer.transform.parent = this.Container;
				this.ActiveContainer.transform.localPosition = Vector3.zero;
				base.PurgeComponentCache();
			}
			if (this.ActiveContainer != null)
			{
				INewsItemSubview newsItemSubview;
				if (this.ActiveContainer.TryGetComponent<INewsItemSubview>(out newsItemSubview))
				{
					LevelProgressSubview levelProgressSubview = newsItemSubview as LevelProgressSubview;
					if (levelProgressSubview != null && view_data.Active)
					{
						levelProgressSubview.SetChange(view_data.ExpChange, false);
					}
					NewspaperSubview newspaperSubview = newsItemSubview as NewspaperSubview;
					if (newspaperSubview != null)
					{
						newspaperSubview.SetLossReason(view_data.Reason);
					}
					GarageUpgradeSubview garageUpgradeSubview = newsItemSubview as GarageUpgradeSubview;
					if (garageUpgradeSubview != null)
					{
						garageUpgradeSubview.SetItem(view_data.RewardID, view_data.Strength, view_data.Modifier);
					}
					else
					{
						newsItemSubview.SetItem(view_data.RewardID);
					}
				}
				Animator animator;
				if (this.ActiveContainer.TryGetComponent<Animator>(out animator))
				{
					animator.SetBool(NewsItemView.IsActive, view_data.Active);
				}
			}
			if (this.Animator)
			{
				this.Animator.SetBool(NewsItemView.IsActive, view_data.Active);
			}
		}

		// Token: 0x0400004B RID: 75
		[SerializeField]
		[Header("References")]
		private AnimationCurve MovementCurve;

		// Token: 0x0400004C RID: 76
		[SerializeField]
		private Transform Container;

		// Token: 0x0400004D RID: 77
		[SerializeField]
		private List<NewsItemView.EffectLookup> Containers = new List<NewsItemView.EffectLookup>();

		// Token: 0x0400004E RID: 78
		[SerializeField]
		private Animator Animator;

		// Token: 0x0400004F RID: 79
		[Header("State")]
		private int RewardItem;

		// Token: 0x04000050 RID: 80
		private Vector3 TargetPosition;

		// Token: 0x04000051 RID: 81
		private Vector3 BasePosition;

		// Token: 0x04000052 RID: 82
		private float MovementTransitionTime;

		// Token: 0x04000053 RID: 83
		private GameObject ActiveContainer;

		// Token: 0x04000054 RID: 84
		private static readonly int IsActive = Animator.StringToHash("IsActive");

		// Token: 0x0200002B RID: 43
		public class UpdateView : IncrementalViewSystemBase<NewsItemView.ViewData>
		{
			// Token: 0x06000062 RID: 98 RVA: 0x000050CC File Offset: 0x000032CC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000065 RID: 101 RVA: 0x0000520B File Offset: 0x0000340B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = NewsItemView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000066 RID: 102 RVA: 0x00005240 File Offset: 0x00003440
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CNewsItem>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000055 RID: 85
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000056 RID: 86
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200002C RID: 44
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000067 RID: 103 RVA: 0x000052B3 File Offset: 0x000034B3
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CNewsItem selector)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in selector);
				}

				// Token: 0x06000068 RID: 104 RVA: 0x000052D0 File Offset: 0x000034D0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000069 RID: 105 RVA: 0x00005314 File Offset: 0x00003514
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_selector.For(i));
					}
				}

				// Token: 0x0600006A RID: 106 RVA: 0x00005396 File Offset: 0x00003596
				public void ScheduleTimeInitialize(NewsItemView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600006B RID: 107 RVA: 0x000053B0 File Offset: 0x000035B0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000057 RID: 87
				public NewsItemView.UpdateView hostInstance;

				// Token: 0x04000058 RID: 88
				private NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000059 RID: 89
				[NativeDisableUnsafePtrRestriction]
				private unsafe NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400005A RID: 90
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200002D RID: 45
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600006C RID: 108 RVA: 0x000053D1 File Offset: 0x000035D1
					public void ScheduleTimeInitialize(NewsItemView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600006D RID: 109 RVA: 0x00005408 File Offset: 0x00003608
					public NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new NewsItemView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400005B RID: 91
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400005C RID: 92
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400005D RID: 93
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400005E RID: 94
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CNewsItem> forParameter_selector;

					// Token: 0x0200002E RID: 46
					public struct Runtimes
					{
						// Token: 0x0400005F RID: 95
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000060 RID: 96
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000061 RID: 97
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000062 RID: 98
						public LambdaParameterValueProvider_IComponentData<CNewsItem>.Runtime runtime_selector;
					}
				}
			}
		}

		// Token: 0x0200002F RID: 47
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<NewsItemView.ViewData>
		{
			// Token: 0x0600006E RID: 110 RVA: 0x0000547C File Offset: 0x0000367C
			public bool IsChangedFrom(NewsItemView.ViewData check)
			{
				return this.RewardID != check.RewardID || this.Type != check.Type || this.Active != check.Active || this.Reason != check.Reason || !Mathf.Approximately(this.Strength.Power, check.Strength.Power) || this.Modifier != check.Modifier;
			}

			// Token: 0x04000063 RID: 99
			[Key(0)]
			public int RewardID;

			// Token: 0x04000064 RID: 100
			[Key(1)]
			public NewsItemType Type;

			// Token: 0x04000065 RID: 101
			[Key(2)]
			public bool Active;

			// Token: 0x04000066 RID: 102
			[Key(3)]
			public CExpChange ExpChange;

			// Token: 0x04000067 RID: 103
			[Key(4)]
			public LossReason Reason;

			// Token: 0x04000068 RID: 104
			[Key(5)]
			public PlantStrength Strength;

			// Token: 0x04000069 RID: 105
			[Key(6)]
			public int Modifier;
		}

		// Token: 0x02000030 RID: 48
		[Serializable]
		public struct EffectLookup
		{
			// Token: 0x0400006A RID: 106
			public NewsItemType Type;

			// Token: 0x0400006B RID: 107
			public GameObject Prefab;
		}
	}
}
