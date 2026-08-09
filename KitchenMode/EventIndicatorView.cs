using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using JetBrains.Annotations;
using Kitchen.Components;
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
	// Token: 0x020005CD RID: 1485
	[Serializable]
	public class EventIndicatorView : UpdatableObjectView<EventIndicatorView.ViewData>
	{
		// Token: 0x060010DB RID: 4315 RVA: 0x00047B58 File Offset: 0x00045D58
		public override void Initialise()
		{
			base.Initialise();
			this.Animator.Update(0f);
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00047B70 File Offset: 0x00045D70
		private void Update()
		{
			if (this.MarkForDeletion)
			{
				base.Remove();
			}
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00047B80 File Offset: 0x00045D80
		[UsedImplicitly]
		private void Delete()
		{
			this.MarkForDeletion = true;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00047B8C File Offset: 0x00045D8C
		protected override void UpdateData(EventIndicatorView.ViewData view_data)
		{
			ref EventIndicatorView.ViewData data = this.Data;
			this.Data = view_data;
			if (data.Event != this.Data.Event)
			{
				int num = Animator.StringToHash(view_data.Event.ToString());
				if (this.Animator.HasState(0, num))
				{
					this.Animator.Play(num);
				}
			}
			foreach (EventIndicatorView.EventSoundClip eventSoundClip in this.Sounds)
			{
				if (eventSoundClip.Event == view_data.Event)
				{
					this.Sound.Configure(SoundCategory.Effects, eventSoundClip.Audio.GetClip);
					this.Sound.Play();
					break;
				}
			}
		}

		// Token: 0x04001046 RID: 4166
		[Header("References")]
		[SerializeField]
		private SingleSoundSource Sound;

		// Token: 0x04001047 RID: 4167
		[SerializeField]
		private Animator Animator;

		// Token: 0x04001048 RID: 4168
		[SerializeField]
		private List<EventIndicatorView.EventSoundClip> Sounds = new List<EventIndicatorView.EventSoundClip>();

		// Token: 0x04001049 RID: 4169
		[Header("State")]
		private EventIndicatorView.ViewData Data;

		// Token: 0x0400104A RID: 4170
		private bool MarkForDeletion;

		// Token: 0x020005CE RID: 1486
		public class UpdateView : IncrementalViewSystemBase<EventIndicatorView.ViewData>
		{
			// Token: 0x060010E0 RID: 4320 RVA: 0x00047C70 File Offset: 0x00045E70
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060010E3 RID: 4323 RVA: 0x00047D2B File Offset: 0x00045F2B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = EventIndicatorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060010E4 RID: 4324 RVA: 0x00047D60 File Offset: 0x00045F60
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CEventIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400104B RID: 4171
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400104C RID: 4172
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020005CF RID: 1487
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060010E5 RID: 4325 RVA: 0x00047DD3 File Offset: 0x00045FD3
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CEventIndicator event_indicator)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in event_indicator);
				}

				// Token: 0x060010E6 RID: 4326 RVA: 0x00047DF0 File Offset: 0x00045FF0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060010E7 RID: 4327 RVA: 0x00047E34 File Offset: 0x00046034
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_event_indicator.For(i));
					}
				}

				// Token: 0x060010E8 RID: 4328 RVA: 0x00047EB6 File Offset: 0x000460B6
				public void ScheduleTimeInitialize(EventIndicatorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060010E9 RID: 4329 RVA: 0x00047ED0 File Offset: 0x000460D0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400104D RID: 4173
				public EventIndicatorView.UpdateView hostInstance;

				// Token: 0x0400104E RID: 4174
				private EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400104F RID: 4175
				[NativeDisableUnsafePtrRestriction]
				private unsafe EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04001050 RID: 4176
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020005D0 RID: 1488
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060010EA RID: 4330 RVA: 0x00047EF1 File Offset: 0x000460F1
					public void ScheduleTimeInitialize(EventIndicatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_event_indicator.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060010EB RID: 4331 RVA: 0x00047F28 File Offset: 0x00046128
					public EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new EventIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_event_indicator = this.forParameter_event_indicator.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04001051 RID: 4177
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04001052 RID: 4178
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04001053 RID: 4179
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04001054 RID: 4180
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CEventIndicator> forParameter_event_indicator;

					// Token: 0x020005D1 RID: 1489
					public struct Runtimes
					{
						// Token: 0x04001055 RID: 4181
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04001056 RID: 4182
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04001057 RID: 4183
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04001058 RID: 4184
						public LambdaParameterValueProvider_IComponentData<CEventIndicator>.Runtime runtime_event_indicator;
					}
				}
			}
		}

		// Token: 0x020005D2 RID: 1490
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<EventIndicatorView.ViewData>
		{
			// Token: 0x060010EC RID: 4332 RVA: 0x00047F99 File Offset: 0x00046199
			public bool IsChangedFrom(EventIndicatorView.ViewData check)
			{
				return this.Event != check.Event;
			}

			// Token: 0x04001059 RID: 4185
			[Key(0)]
			public EventType Event;
		}

		// Token: 0x020005D3 RID: 1491
		public struct EventSoundClip
		{
			// Token: 0x0400105A RID: 4186
			public EventType Event;

			// Token: 0x0400105B RID: 4187
			public IAudioAsset Audio;
		}
	}
}
