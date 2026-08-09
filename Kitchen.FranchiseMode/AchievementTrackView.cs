using System;
using System.Collections.Generic;
using System.Diagnostics;
using MessagePack;
using Platforms;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000123 RID: 291
	[Serializable]
	public class AchievementTrackView : UpdatableObjectView<AchievementTrackView.ViewData>
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000351 RID: 849 RVA: 0x000143B8 File Offset: 0x000125B8
		public static string ACHIEVEMENTS_LOC_KEY
		{
			get
			{
				if (!PlatformSettings.IsPlayStation)
				{
					return "LABEL_ACHIEVEMENTS";
				}
				return "LABEL_ACHIEVEMENTS_PS";
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000143CC File Offset: 0x000125CC
		protected override void UpdateData(AchievementTrackView.ViewData data)
		{
			if (this.Label != null)
			{
				this.Label.text = string.Format("<size=150%>{0}/{1}</size>\n{2}", Math.Min(data.Current, data.Total), data.Total, base.Localisation[AchievementTrackView.ACHIEVEMENTS_LOC_KEY]);
			}
			foreach (AchievementTrackView.Indicator indicator in this.Indicators)
			{
				indicator.GameObject.SetActive(false);
			}
			if (this.Indicators.Count > 0)
			{
				this.FindHighestIndicator((float)data.Current / (float)data.Total).SetActive(true);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000144A0 File Offset: 0x000126A0
		protected GameObject FindHighestIndicator(float progress)
		{
			GameObject gameObject = this.Indicators[0].GameObject;
			foreach (AchievementTrackView.Indicator indicator in this.Indicators)
			{
				if (indicator.OnlyMax && progress > 0.999f)
				{
					return indicator.GameObject;
				}
				if (indicator.ProgressRequired > progress)
				{
					return gameObject;
				}
				gameObject = indicator.GameObject;
			}
			return gameObject;
		}

		// Token: 0x040002FF RID: 767
		[Header("References")]
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x04000300 RID: 768
		[SerializeField]
		private List<AchievementTrackView.Indicator> Indicators = new List<AchievementTrackView.Indicator>();

		// Token: 0x02000124 RID: 292
		public class UpdateView : IncrementalViewSystemBase<AchievementTrackView.ViewData>
		{
			// Token: 0x06000355 RID: 853 RVA: 0x00014544 File Offset: 0x00012744
			protected override void OnUpdate()
			{
				AchievementTrackView.UpdateView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AchievementTrackView.UpdateView.<>c__DisplayClass1_0);
				CS$<>8__locals1.<>4__this = this;
				if (!this.UpdateTimer.IsRunning)
				{
					this.UpdateTimer.Start();
				}
				if (this.UpdateTimer.Elapsed > TimeSpan.FromSeconds(2.0))
				{
					Achievements.CopyRemoteUnlocks();
					this.UpdateTimer.Restart();
				}
				CS$<>8__locals1.total_achievements = Achievements.Total;
				CS$<>8__locals1.progress = Achievements.Unlocked.Count;
				ForEachLambdaJobDescription entities = base.Entities;
				AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000357 RID: 855 RVA: 0x00014677 File Offset: 0x00012877
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = AchievementTrackView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000358 RID: 856 RVA: 0x000146AC File Offset: 0x000128AC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAchievementTracker>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000301 RID: 769
			private Stopwatch UpdateTimer = new Stopwatch();

			// Token: 0x04000302 RID: 770
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000303 RID: 771
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000126 RID: 294
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600035B RID: 859 RVA: 0x00014734 File Offset: 0x00012934
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView view, in CAchievementTracker xp)
				{
					this.<>4__this.SendUpdate(view.Identifier, new AchievementTrackView.ViewData
					{
						Current = this.progress,
						Total = this.total_achievements
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x0600035C RID: 860 RVA: 0x00014777 File Offset: 0x00012977
				public void ReadFromDisplayClass(ref AchievementTrackView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.progress = displayClass.progress;
					this.total_achievements = displayClass.total_achievements;
				}

				// Token: 0x0600035D RID: 861 RVA: 0x0001479D File Offset: 0x0001299D
				public void WriteToDisplayClass(ref AchievementTrackView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.progress = this.progress;
					displayClass.total_achievements = this.total_achievements;
				}

				// Token: 0x0600035E RID: 862 RVA: 0x000147C4 File Offset: 0x000129C4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600035F RID: 863 RVA: 0x00014808 File Offset: 0x00012A08
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_view.For(i);
						CAchievementTracker cachievementTracker = runtimes.runtime_xp.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in cachievementTracker);
					}
				}

				// Token: 0x06000360 RID: 864 RVA: 0x00014892 File Offset: 0x00012A92
				public void ScheduleTimeInitialize(AchievementTrackView.UpdateView componentSystem, ref AchievementTrackView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000361 RID: 865 RVA: 0x000148AC File Offset: 0x00012AAC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000307 RID: 775
				public AchievementTrackView.UpdateView <>4__this;

				// Token: 0x04000308 RID: 776
				public int progress;

				// Token: 0x04000309 RID: 777
				public int total_achievements;

				// Token: 0x0400030A RID: 778
				private AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400030B RID: 779
				[NativeDisableUnsafePtrRestriction]
				private unsafe AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400030C RID: 780
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000127 RID: 295
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000362 RID: 866 RVA: 0x000148CD File Offset: 0x00012ACD
					public void ScheduleTimeInitialize(AchievementTrackView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_xp.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000363 RID: 867 RVA: 0x00014904 File Offset: 0x00012B04
					public AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new AchievementTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_xp = this.forParameter_xp.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400030D RID: 781
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400030E RID: 782
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400030F RID: 783
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x04000310 RID: 784
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CAchievementTracker> forParameter_xp;

					// Token: 0x02000128 RID: 296
					public struct Runtimes
					{
						// Token: 0x04000311 RID: 785
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000312 RID: 786
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000313 RID: 787
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x04000314 RID: 788
						public LambdaParameterValueProvider_IComponentData_Tag<CAchievementTracker>.Runtime runtime_xp;
					}
				}
			}
		}

		// Token: 0x02000129 RID: 297
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<AchievementTrackView.ViewData>
		{
			// Token: 0x06000364 RID: 868 RVA: 0x00014975 File Offset: 0x00012B75
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<AchievementTrackView>(false);
			}

			// Token: 0x06000365 RID: 869 RVA: 0x0001497E File Offset: 0x00012B7E
			public bool IsChangedFrom(AchievementTrackView.ViewData check)
			{
				return this.Current != check.Current || this.Total != check.Total;
			}

			// Token: 0x04000315 RID: 789
			[Key(0)]
			public int Current;

			// Token: 0x04000316 RID: 790
			[Key(1)]
			public int Total;
		}

		// Token: 0x0200012A RID: 298
		[Serializable]
		public struct Indicator
		{
			// Token: 0x04000317 RID: 791
			public float ProgressRequired;

			// Token: 0x04000318 RID: 792
			public bool OnlyMax;

			// Token: 0x04000319 RID: 793
			public GameObject GameObject;
		}
	}
}
