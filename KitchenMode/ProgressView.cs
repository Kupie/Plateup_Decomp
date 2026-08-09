using System;
using System.Runtime.CompilerServices;
using KitchenData;
using MessagePack;
using Shapes;
using TMPro;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005DD RID: 1501
	[Serializable]
	public class ProgressView : UpdatableObjectView<ProgressView.ViewData>
	{
		// Token: 0x06001106 RID: 4358 RVA: 0x000490A0 File Offset: 0x000472A0
		public override void Initialise()
		{
			base.Initialise();
			this.ProgressBar.Color = new Color(0.6f, 1f, 0.4f);
			this.BarFullX = this.ProgressBar.transform.localPosition.x;
			this.BarFullWidth = this.ProgressBar.Width;
			this.ProgressBar.Width = 0f;
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x0004910E File Offset: 0x0004730E
		public override void SetPosition(UpdateViewPositionData pos)
		{
			this.PositionInterpolator.Report(pos.Position, pos.GameTime, pos.Force);
			this.UpdatePosition();
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x00049138 File Offset: 0x00047338
		private void SetBar(float fraction)
		{
			float num = fraction * this.BarFullWidth;
			Vector3 localPosition = this.ProgressBar.transform.localPosition;
			localPosition.x = this.BarFullX - (this.BarFullWidth - num) / 2f;
			this.ProgressBar.transform.localPosition = localPosition;
			this.ProgressBar.Width = num;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x00049198 File Offset: 0x00047398
		private void Update()
		{
			if (this.Data.CurrentChange != 0f)
			{
				float deltaTime = Time.deltaTime;
				if (this.Data.UnknownLength && this.AllowObfuscation)
				{
					this.ProgressBarHiddenTop.DashOffset += deltaTime;
					this.ProgressBarHiddenBottom.DashOffset += deltaTime;
				}
			}
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x000491F8 File Offset: 0x000473F8
		protected override void UpdateData(ProgressView.ViewData view_data)
		{
			ProgressView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.Process != data.Process)
			{
				Process process;
				if (this.Data.Process != -1 && GameData.Main.TryGet<Process>(this.Data.Process, out process, true))
				{
					this.AllowObfuscation = process.CanObfuscateProgress;
					this.Icon.text = process.Icon;
					this.GoBackwards = process.ReverseProgressBar;
					this.Colour = process.OverrideProgressColour;
				}
				else
				{
					this.Icon.text = GameData.Main.Parse("$split$");
				}
			}
			if (this.Data.Process != data.Process || this.Data.UnknownLength != data.UnknownLength)
			{
				bool flag = this.Data.UnknownLength && this.AllowObfuscation;
				this.ProgressBarHiddenTop.gameObject.SetActive(flag);
				this.ProgressBarHiddenBottom.gameObject.SetActive(flag);
				this.ProgressBar.gameObject.SetActive(!flag);
			}
			if (this.Data.IsBad != data.IsBad || this.Data.Process != data.Process)
			{
				Process process2;
				bool flag2 = GameData.Main.TryGet<Process>(this.Data.Process, out process2, false) && process2.DrawBadProcessAsMinor;
				this.WarningIndicator.SetActive(this.Data.IsBad && !flag2);
			}
			if (Math.Abs(this.Data.Progress - data.Progress) > 0.001f)
			{
				if (this.GoBackwards)
				{
					this.EstimatedProgress = 1f - this.Data.Progress;
				}
				else
				{
					this.EstimatedProgress = this.Data.Progress;
				}
				this.SetProgress(this.EstimatedProgress, this.GoBackwards);
			}
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x000493E0 File Offset: 0x000475E0
		private void SetProgress(float amount, bool is_backwards)
		{
			if (!this.ProgressIndicator.activeSelf)
			{
				this.ProgressIndicator.SetActive(true);
			}
			amount = Mathf.Clamp01(amount);
			this.SetBar(amount);
			float num = (is_backwards ? (1f - amount) : amount);
			Color color;
			if (this.Data.IsBad)
			{
				float num2 = num * num * num;
				float num3 = Mathf.Abs(Mathf.Cos(31f * num2)) * num2;
				color = Color.Lerp((this.Colour == ProcessColourSet.CoolOff) ? new Color(0.19f, 0.87f, 0.94f) : new Color(1f, 0.93f, 0.07f), (this.Colour == ProcessColourSet.CoolOff) ? new Color(0.24f, 0.69f, 0.94f) : new Color(0.93f, 0.27f, 0.12f), num3);
			}
			else if (num > 0.9f && (!this.Data.UnknownLength || !this.AllowObfuscation))
			{
				color = Color.Lerp(new Color(0.6f, 1f, 0.4f), new Color(0.75f, 1f, 0.69f), (this.Data.Progress - 0.9f) * 20f);
			}
			else
			{
				color = new Color(0.6f, 1f, 0.4f);
			}
			this.ProgressBarHiddenTop.Color = color;
			this.ProgressBarHiddenBottom.Color = color;
			this.ProgressBar.Color = color;
		}

		// Token: 0x04001092 RID: 4242
		[SerializeField]
		[Header("References")]
		private GameObject ProgressIndicator;

		// Token: 0x04001093 RID: 4243
		[SerializeField]
		private Rectangle ProgressBar;

		// Token: 0x04001094 RID: 4244
		[SerializeField]
		private Line ProgressBarHiddenBottom;

		// Token: 0x04001095 RID: 4245
		[SerializeField]
		private Line ProgressBarHiddenTop;

		// Token: 0x04001096 RID: 4246
		[SerializeField]
		private TextMeshPro Icon;

		// Token: 0x04001097 RID: 4247
		[SerializeField]
		private GameObject WarningIndicator;

		// Token: 0x04001098 RID: 4248
		[Header("State")]
		private ProgressView.ViewData Data;

		// Token: 0x04001099 RID: 4249
		private float BarFullX;

		// Token: 0x0400109A RID: 4250
		private float BarFullWidth;

		// Token: 0x0400109B RID: 4251
		private bool AllowObfuscation = true;

		// Token: 0x0400109C RID: 4252
		private float EstimatedProgress;

		// Token: 0x0400109D RID: 4253
		private bool GoBackwards;

		// Token: 0x0400109E RID: 4254
		private ProcessColourSet Colour;

		// Token: 0x020005DE RID: 1502
		public class UpdateProgressView : BurstIncrementalViewSystemBase<ProgressView.ViewData>
		{
			// Token: 0x0600110D RID: 4365 RVA: 0x0004956C File Offset: 0x0004776C
			protected bool HasStatus(RestaurantStatus status)
			{
				return base.GetOrCreate<SGlobalStatusList>().Has(status);
			}

			// Token: 0x0600110E RID: 4366 RVA: 0x00049588 File Offset: 0x00047788
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CProgressIndicator) }));
			}

			// Token: 0x0600110F RID: 4367 RVA: 0x000495B8 File Offset: 0x000477B8
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<ProgressView.ViewData>.BurstContext bctx)
			{
				ProgressView.UpdateProgressView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ProgressView.UpdateProgressView.<>c__DisplayClass2_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.is_hidden = this.HasStatus(RestaurantStatus.HiddenProgressBars);
				ForEachLambdaJobDescription entities = base.Entities;
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
				ForEachLambdaJobDescription entities2 = base.Entities;
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06001111 RID: 4369 RVA: 0x0004974C File Offset: 0x0004794C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = ProgressView.UpdateProgressView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = ProgressView.UpdateProgressView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
			}

			// Token: 0x06001112 RID: 4370 RVA: 0x000497D8 File Offset: 0x000479D8
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CProgressIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06001113 RID: 4371 RVA: 0x0004984C File Offset: 0x00047A4C
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CProgressIndicator>(),
					ComponentType.ReadOnly<CInterfaceOf>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06001114 RID: 4372 RVA: 0x000498BF File Offset: 0x00047ABF
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000DC9$BurstDirectCall()
			{
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.Initialize();
			}

			// Token: 0x06001115 RID: 4373 RVA: 0x000498C6 File Offset: 0x00047AC6
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_00000DD2$BurstDirectCall()
			{
				ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.Initialize();
			}

			// Token: 0x0400109F RID: 4255
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x040010A0 RID: 4256
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x040010A1 RID: 4257
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

			// Token: 0x040010A2 RID: 4258
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

			// Token: 0x020005E0 RID: 1504
			[DOTSCompilerGenerated]
			[BurstCompile]
			[NoAlias]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06001119 RID: 4377 RVA: 0x000498E4 File Offset: 0x00047AE4
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CProgressIndicator progress)
				{
					this.bctx.ProposeUpdate(linked_view, new ProgressView.ViewData
					{
						IsBad = progress.IsBad,
						Progress = progress.Progress,
						Process = progress.Process,
						UnknownLength = (progress.IsUnknownLength | this.is_hidden),
						CurrentChange = progress.CurrentChange
					}, 0);
				}

				// Token: 0x0600111A RID: 4378 RVA: 0x0004995E File Offset: 0x00047B5E
				public void ReadFromDisplayClass(ref ProgressView.UpdateProgressView.<>c__DisplayClass2_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.is_hidden = displayClass.is_hidden;
				}

				// Token: 0x0600111B RID: 4379 RVA: 0x00049978 File Offset: 0x00047B78
				public void WriteToDisplayClass(ref ProgressView.UpdateProgressView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.is_hidden = this.is_hidden;
				}

				// Token: 0x0600111C RID: 4380 RVA: 0x00049994 File Offset: 0x00047B94
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600111D RID: 4381 RVA: 0x000499D8 File Offset: 0x00047BD8
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_progress.For(i));
					}
				}

				// Token: 0x0600111E RID: 4382 RVA: 0x00049A5A File Offset: 0x00047C5A
				public void ScheduleTimeInitialize(ProgressView.UpdateProgressView componentSystem, ref ProgressView.UpdateProgressView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600111F RID: 4383 RVA: 0x00049A72 File Offset: 0x00047C72
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06001120 RID: 4384 RVA: 0x00049A7C File Offset: 0x00047C7C
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040010A7 RID: 4263
				public BurstIncrementalViewSystemBase<ProgressView.ViewData>.BurstContext bctx;

				// Token: 0x040010A8 RID: 4264
				public bool is_hidden;

				// Token: 0x040010A9 RID: 4265
				private ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040010AA RID: 4266
				[NativeDisableUnsafePtrRestriction]
				private unsafe ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040010AB RID: 4267
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040010AC RID: 4268
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020005E1 RID: 1505
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06001121 RID: 4385 RVA: 0x00049A9D File Offset: 0x00047C9D
					public void ScheduleTimeInitialize(ProgressView.UpdateProgressView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_progress.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06001122 RID: 4386 RVA: 0x00049AD4 File Offset: 0x00047CD4
					public ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_progress = this.forParameter_progress.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040010AD RID: 4269
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040010AE RID: 4270
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040010AF RID: 4271
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040010B0 RID: 4272
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CProgressIndicator> forParameter_progress;

					// Token: 0x020005E2 RID: 1506
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040010B1 RID: 4273
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040010B2 RID: 4274
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040010B3 RID: 4275
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040010B4 RID: 4276
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CProgressIndicator>.Runtime runtime_progress;
					}
				}

				// Token: 0x020005E3 RID: 1507
				// (Invoke) Token: 0x06001124 RID: 4388
				public unsafe delegate void RunWithoutJobSystem_00000DC9$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020005E4 RID: 1508
				internal static class RunWithoutJobSystem_00000DC9$BurstDirectCall
				{
					// Token: 0x06001127 RID: 4391 RVA: 0x00049B45 File Offset: 0x00047D45
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.Pointer == 0)
						{
							ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.DeferredCompilation, methodof(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.Pointer;
					}

					// Token: 0x06001128 RID: 4392 RVA: 0x00049B74 File Offset: 0x00047D74
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06001129 RID: 4393 RVA: 0x00049B8C File Offset: 0x00047D8C
					public unsafe static void Constructor()
					{
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x0600112A RID: 4394 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x0600112B RID: 4395 RVA: 0x00049B9D File Offset: 0x00047D9D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000DC9$BurstDirectCall()
					{
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.Constructor();
					}

					// Token: 0x0600112C RID: 4396 RVA: 0x00049BA4 File Offset: 0x00047DA4
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000DC9$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040010B5 RID: 4277
					private static IntPtr Pointer;

					// Token: 0x040010B6 RID: 4278
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020005E5 RID: 1509
			[DOTSCompilerGenerated]
			[NoAlias]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
			{
				// Token: 0x0600112D RID: 4397 RVA: 0x00049BD7 File Offset: 0x00047DD7
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity e, in CProgressIndicator indicator, in CInterfaceOf relates)
				{
					if (!this._ComponentDataFromEntity_CHasProgressIndicator_0.HasComponent(relates))
					{
						this.ecb.DestroyEntity(e);
					}
				}

				// Token: 0x0600112E RID: 4398 RVA: 0x00049BFE File Offset: 0x00047DFE
				public void ReadFromDisplayClass(ref ProgressView.UpdateProgressView.<>c__DisplayClass2_0 displayClass)
				{
					this.ecb = displayClass.ecb;
				}

				// Token: 0x0600112F RID: 4399 RVA: 0x00049C0C File Offset: 0x00047E0C
				public void WriteToDisplayClass(ref ProgressView.UpdateProgressView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.ecb = this.ecb;
				}

				// Token: 0x06001130 RID: 4400 RVA: 0x00049C1C File Offset: 0x00047E1C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06001131 RID: 4401 RVA: 0x00049C60 File Offset: 0x00047E60
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_indicator.For(i), runtimes.runtime_relates.For(i));
					}
				}

				// Token: 0x06001132 RID: 4402 RVA: 0x00049CD3 File Offset: 0x00047ED3
				public void ScheduleTimeInitialize(ProgressView.UpdateProgressView componentSystem, ref ProgressView.UpdateProgressView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CHasProgressIndicator_0 = componentSystem.GetComponentDataFromEntity<CHasProgressIndicator>(true);
				}

				// Token: 0x06001133 RID: 4403 RVA: 0x00049CF8 File Offset: 0x00047EF8
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06001134 RID: 4404 RVA: 0x00049D04 File Offset: 0x00047F04
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040010B7 RID: 4279
				public EntityCommandBuffer ecb;

				// Token: 0x040010B8 RID: 4280
				[ReadOnly]
				[NoAlias]
				private ComponentDataFromEntity<CHasProgressIndicator> _ComponentDataFromEntity_CHasProgressIndicator_0;

				// Token: 0x040010B9 RID: 4281
				private ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040010BA RID: 4282
				[NativeDisableUnsafePtrRestriction]
				private unsafe ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040010BB RID: 4283
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x040010BC RID: 4284
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020005E6 RID: 1510
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06001135 RID: 4405 RVA: 0x00049D25 File Offset: 0x00047F25
					public void ScheduleTimeInitialize(ProgressView.UpdateProgressView componentSystem)
					{
						this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_relates.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06001136 RID: 4406 RVA: 0x00049D50 File Offset: 0x00047F50
					public ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_relates = this.forParameter_relates.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040010BD RID: 4285
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_e;

					// Token: 0x040010BE RID: 4286
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CProgressIndicator> forParameter_indicator;

					// Token: 0x040010BF RID: 4287
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CInterfaceOf> forParameter_relates;

					// Token: 0x020005E7 RID: 1511
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x040010C0 RID: 4288
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_e;

						// Token: 0x040010C1 RID: 4289
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CProgressIndicator>.Runtime runtime_indicator;

						// Token: 0x040010C2 RID: 4290
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CInterfaceOf>.Runtime runtime_relates;
					}
				}

				// Token: 0x020005E8 RID: 1512
				// (Invoke) Token: 0x06001138 RID: 4408
				public unsafe delegate void RunWithoutJobSystem_00000DD2$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020005E9 RID: 1513
				internal static class RunWithoutJobSystem_00000DD2$BurstDirectCall
				{
					// Token: 0x0600113B RID: 4411 RVA: 0x00049DAA File Offset: 0x00047FAA
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.Pointer == 0)
						{
							ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.DeferredCompilation, methodof(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.Pointer;
					}

					// Token: 0x0600113C RID: 4412 RVA: 0x00049DD8 File Offset: 0x00047FD8
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x0600113D RID: 4413 RVA: 0x00049DF0 File Offset: 0x00047FF0
					public unsafe static void Constructor()
					{
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x0600113E RID: 4414 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x0600113F RID: 4415 RVA: 0x00049E01 File Offset: 0x00048001
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000DD2$BurstDirectCall()
					{
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.Constructor();
					}

					// Token: 0x06001140 RID: 4416 RVA: 0x00049E08 File Offset: 0x00048008
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000DD2$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						ProgressView.UpdateProgressView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x040010C3 RID: 4291
					private static IntPtr Pointer;

					// Token: 0x040010C4 RID: 4292
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020005EA RID: 1514
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ProgressView.ViewData>
		{
			// Token: 0x06001141 RID: 4417 RVA: 0x00049E3C File Offset: 0x0004803C
			public bool IsChangedFrom(ProgressView.ViewData check)
			{
				return this.IsBad != check.IsBad || Math.Abs(this.Progress - check.Progress) > 0.001f || this.Process != check.Process || this.UnknownLength != check.UnknownLength || Math.Abs(this.CurrentChange - check.CurrentChange) > 0.001f;
			}

			// Token: 0x040010C5 RID: 4293
			[Key(0)]
			public bool IsBad;

			// Token: 0x040010C6 RID: 4294
			[Key(1)]
			public float Progress;

			// Token: 0x040010C7 RID: 4295
			[Key(2)]
			public int Process;

			// Token: 0x040010C8 RID: 4296
			[Key(3)]
			public bool UnknownLength;

			// Token: 0x040010C9 RID: 4297
			[Key(4)]
			public float CurrentChange;
		}
	}
}
