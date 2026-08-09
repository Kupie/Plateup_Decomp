using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Kitchen.Modules;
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
	// Token: 0x020005AE RID: 1454
	[Serializable]
	public class CustomerIndicatorView : UpdatableObjectView<CustomerIndicatorView.ViewData>
	{
		// Token: 0x06001070 RID: 4208 RVA: 0x00045644 File Offset: 0x00043844
		public override void Initialise()
		{
			base.Initialise();
			this.BarFullY = this.Patience.transform.localPosition.y;
			this.BarFullHeight = this.Patience.Height;
			this.Animator.Update(0f);
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00045694 File Offset: 0x00043894
		private void SetBar(float fraction)
		{
			float num = fraction * this.BarFullHeight;
			Vector3 localPosition = this.Patience.transform.localPosition;
			localPosition.y = this.BarFullY - (this.BarFullHeight - num) / 2f;
			this.Patience.transform.localPosition = localPosition;
			this.Patience.Height = num;
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x000456F4 File Offset: 0x000438F4
		private void Update()
		{
			if (this.Data.IsObfuscated)
			{
				float num = 0.5f;
				this.ProgressBarHiddenTop.DashOffset = Time.time * num;
				this.ProgressBarHiddenBottom.DashOffset = Time.time * num;
			}
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x00045738 File Offset: 0x00043938
		protected override void UpdateData(CustomerIndicatorView.ViewData view_data)
		{
			CustomerIndicatorView.ViewData data = this.Data;
			this.Data = view_data;
			this.Icons.transform.localPosition = new Vector3(this.Data.HasPatience ? 0.4f : 0f, 0f, 0.21f);
			if (this.Data.PatienceFactors != data.PatienceFactors)
			{
				this.Icons.Clear();
				foreach (DisplayedPatienceFactor displayedPatienceFactor in Enum.GetValues(typeof(DisplayedPatienceFactor)).Cast<DisplayedPatienceFactor>())
				{
					if (this.Data.PatienceFactors.HasFlagFast(displayedPatienceFactor))
					{
						this.Icons.Add(GameData.Main.GlobalLocalisation.GetIcon(displayedPatienceFactor), "");
					}
				}
			}
			if (this.Data.IsObfuscated != data.IsObfuscated || this.Data.IsHidden != data.IsHidden || this.Data.HasPatience != data.HasPatience)
			{
				base.gameObject.SetActive(!this.Data.IsHidden);
				this.ProgressBarHiddenTop.gameObject.SetActive(!this.Data.IsHidden && this.Data.IsObfuscated && this.Data.HasPatience);
				this.ProgressBarHiddenBottom.gameObject.SetActive(!this.Data.IsHidden && this.Data.IsObfuscated && this.Data.HasPatience);
				this.Patience.gameObject.SetActive(!this.Data.IsHidden && !this.Data.IsObfuscated);
				if (!this.Data.IsHidden)
				{
					this.Animator.Update(0f);
				}
			}
			if (Math.Abs(this.Data.Patience - data.Patience) > 1E-05f || !this.HasPerformedUpdate)
			{
				float num = this.Data.Patience * this.Data.Patience;
				float num2 = Mathf.Clamp01(num * 1.01f - 0.01f);
				this.SetBar(num2);
				if (this.Data.Patience < 0.5f && this.Data.IsActivelyDecreasing)
				{
					float num3 = 1f - num;
					float num4 = num3 * num3 * num3;
					float num5 = 50f * (1f - this.Data.Patience / 0.5f);
					Color color = Color.Lerp(new Color(0.27f, 0.27f, 0.35f), new Color(0.93f, 0.27f, 0.12f) * Mathf.Pow(2f, 0.5f), Mathf.Abs(Mathf.Sin(num5)) * num4);
					this.PatienceBacking.Color = color;
					this.Animator.SetBool(CustomerIndicatorView.IsWarning, true);
				}
				else
				{
					this.PatienceBacking.Color = new Color(0.27f, 0.27f, 0.35f);
					this.Animator.SetBool(CustomerIndicatorView.IsWarning, false);
				}
			}
			if (this.Data.PatienceReason != data.PatienceReason || !this.HasPerformedUpdate)
			{
				if (this.HasPerformedUpdate && base.gameObject.activeInHierarchy && this.Animator.isActiveAndEnabled)
				{
					this.Animator.Play("Swap Phase");
				}
				this.Icon.text = base.Localisation.GetIcon(this.Data.PatienceReason);
			}
			if (this.Data.HasPatience != data.HasPatience || !this.HasPerformedUpdate)
			{
				this.PatienceContainer.SetActive(this.Data.HasPatience);
			}
			if (this.Data.WantsDrink == data.WantsDrink)
			{
				bool hasPerformedUpdate = this.HasPerformedUpdate;
			}
			if (this.Data.Drink != data.Drink || !this.HasPerformedUpdate)
			{
				this.DrinkComponent1.Color = DrinkData.GetColour(this.Data.Drink.Component1);
				this.DrinkComponent2.Color = DrinkData.GetColour(this.Data.Drink.Component2);
				this.DrinkComponent3.Color = DrinkData.GetColour(this.Data.Drink.Component3);
			}
			this.HasPerformedUpdate = true;
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x00045BCC File Offset: 0x00043DCC
		private void UpdateBar(Disc bar, Vector2 range, float value, float old_value)
		{
			if (value != old_value)
			{
				float num = value * (range.y - range.x) + range.x;
				bar.AngRadiansStart = range.x;
				bar.AngRadiansEnd = num;
			}
		}

		// Token: 0x04000F98 RID: 3992
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000F99 RID: 3993
		[SerializeField]
		private Rectangle Patience;

		// Token: 0x04000F9A RID: 3994
		[SerializeField]
		private GameObject PatienceContainer;

		// Token: 0x04000F9B RID: 3995
		[SerializeField]
		private Rectangle PatienceBacking;

		// Token: 0x04000F9C RID: 3996
		[SerializeField]
		private TextMeshPro Icon;

		// Token: 0x04000F9D RID: 3997
		[SerializeField]
		private IconSetElement Icons;

		// Token: 0x04000F9E RID: 3998
		[SerializeField]
		private Line ProgressBarHiddenBottom;

		// Token: 0x04000F9F RID: 3999
		[SerializeField]
		private Line ProgressBarHiddenTop;

		// Token: 0x04000FA0 RID: 4000
		[SerializeField]
		private GameObject DrinkContainer;

		// Token: 0x04000FA1 RID: 4001
		[SerializeField]
		private Disc DrinkComponent1;

		// Token: 0x04000FA2 RID: 4002
		[SerializeField]
		private Disc DrinkComponent2;

		// Token: 0x04000FA3 RID: 4003
		[SerializeField]
		private Disc DrinkComponent3;

		// Token: 0x04000FA4 RID: 4004
		[Header("State")]
		private bool HasPerformedUpdate;

		// Token: 0x04000FA5 RID: 4005
		private CustomerIndicatorView.ViewData Data;

		// Token: 0x04000FA6 RID: 4006
		private float BarFullY;

		// Token: 0x04000FA7 RID: 4007
		private float BarFullHeight;

		// Token: 0x04000FA8 RID: 4008
		private static readonly int IsWarning = Animator.StringToHash("IsWarning");

		// Token: 0x020005AF RID: 1455
		public class UpdateView : BurstIncrementalViewSystemBase<CustomerIndicatorView.ViewData>
		{
			// Token: 0x06001077 RID: 4215 RVA: 0x00045C24 File Offset: 0x00043E24
			protected bool HasStatus(RestaurantStatus status)
			{
				return base.GetOrCreate<SGlobalStatusList>().Has(status);
			}

			// Token: 0x06001078 RID: 4216 RVA: 0x00045C40 File Offset: 0x00043E40
			protected override void PopulateNewViewUpdates(BurstIncrementalViewSystemBase<CustomerIndicatorView.ViewData>.BurstContext bctx)
			{
				CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0);
				CS$<>8__locals1.bctx = bctx;
				CS$<>8__locals1.is_hidden = this.HasStatus(RestaurantStatus.HiddenPatienceBars);
				CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
				ForEachLambdaJobDescription entities = base.Entities;
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob = default(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate = (JobsUtility.JobCompilerEnabled ? CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst : CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob, entityQuery, jobChunkRunWithoutJobSystemDelegate);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				CS$<>8__locals1.patience_reason = PatienceReason.Queue;
				if (base.HasSingleton<SWeatherDarkness>())
				{
					CS$<>8__locals1.patience_reason = PatienceReason.QueueInDarkness;
				}
				else if (base.HasSingleton<SWeatherPrecipitation>())
				{
					SWeatherPrecipitation singleton = this._SingletonEntityQuery_SWeatherPrecipitation_15.GetSingleton<SWeatherPrecipitation>();
					if (singleton.IsActive)
					{
						PatienceReason patienceReason;
						switch (singleton.Mode)
						{
						case WeatherMode.None:
							patienceReason = CS$<>8__locals1.patience_reason;
							break;
						case WeatherMode.Rain:
							patienceReason = PatienceReason.QueueInRain;
							break;
						case WeatherMode.Snow:
							patienceReason = PatienceReason.QueueInSnow;
							break;
						default:
							patienceReason = CS$<>8__locals1.patience_reason;
							break;
						}
						CS$<>8__locals1.patience_reason = patienceReason;
					}
				}
				ForEachLambdaJobDescription entities2 = base.Entities;
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2 = default(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1);
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate jobChunkRunWithoutJobSystemDelegate2 = (JobsUtility.JobCompilerEnabled ? CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst : CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(ref <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2, entityQuery2, jobChunkRunWithoutJobSystemDelegate2);
				}
				finally
				{
					this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker.End();
				}
				<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600107A RID: 4218 RVA: 0x00045EA4 File Offset: 0x000440A4
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>PopulateNewViewUpdates_LambdaJob0_entityQuery = CustomerIndicatorView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(this);
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem);
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob0_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob0");
				this.<>PopulateNewViewUpdates_LambdaJob1_entityQuery = CustomerIndicatorView.UpdateView.<>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(this);
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem);
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldBurst = InternalCompilerInterface.BurstCompile(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst);
				this.<>PopulateNewViewUpdates_LambdaJob1_profilerMarker = new ProfilerMarker("PopulateNewViewUpdates_LambdaJob1");
				this._SingletonEntityQuery_SWeatherPrecipitation_15 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SWeatherPrecipitation>() });
			}

			// Token: 0x0600107B RID: 4219 RVA: 0x00045F58 File Offset: 0x00044158
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCustomerIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600107C RID: 4220 RVA: 0x00045FCC File Offset: 0x000441CC
			public static EntityQuery <>GetEntityQuery_ForPopulateNewViewUpdates_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<SQueueMarker>(),
					ComponentType.ReadOnly<CHasIndicator>(),
					ComponentType.ReadOnly<CPatience>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0600107D RID: 4221 RVA: 0x0004604F File Offset: 0x0004424F
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0_RunWithoutJobSystem_00000D56$BurstDirectCall()
			{
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.Initialize();
			}

			// Token: 0x0600107E RID: 4222 RVA: 0x00046056 File Offset: 0x00044256
			public static void Initialize$<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1_RunWithoutJobSystem_00000D5F$BurstDirectCall()
			{
				CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.Initialize();
			}

			// Token: 0x04000FA9 RID: 4009
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob0_entityQuery;

			// Token: 0x04000FAA RID: 4010
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob0_profilerMarker;

			// Token: 0x04000FAB RID: 4011
			private EntityQuery <>PopulateNewViewUpdates_LambdaJob1_entityQuery;

			// Token: 0x04000FAC RID: 4012
			private ProfilerMarker <>PopulateNewViewUpdates_LambdaJob1_profilerMarker;

			// Token: 0x04000FAD RID: 4013
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SWeatherPrecipitation_15;

			// Token: 0x020005B1 RID: 1457
			[NoAlias]
			[BurstCompile]
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 : IJobChunk
			{
				// Token: 0x06001082 RID: 4226 RVA: 0x00046088 File Offset: 0x00044288
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CCustomerIndicator indicator)
				{
					this.bctx.ProposeUpdate(linked_view, new CustomerIndicatorView.ViewData
					{
						HasPatience = indicator.HasPatience,
						Patience = indicator.Patience,
						PatienceReason = indicator.PatienceReason,
						PatienceFactors = indicator.PatienceFactors,
						Drink = indicator.Drink,
						WantsDrink = indicator.WantsDrink,
						IsObfuscated = this.is_hidden,
						IsActivelyDecreasing = true
					}, 0);
				}

				// Token: 0x06001083 RID: 4227 RVA: 0x0004611E File Offset: 0x0004431E
				public void ReadFromDisplayClass(ref CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.bctx = displayClass.bctx;
					this.is_hidden = displayClass.is_hidden;
				}

				// Token: 0x06001084 RID: 4228 RVA: 0x00046138 File Offset: 0x00044338
				public void WriteToDisplayClass(ref CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.bctx = this.bctx;
					displayClass.is_hidden = this.is_hidden;
				}

				// Token: 0x06001085 RID: 4229 RVA: 0x00046154 File Offset: 0x00044354
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06001086 RID: 4230 RVA: 0x00046198 File Offset: 0x00044398
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_indicator.For(i));
					}
				}

				// Token: 0x06001087 RID: 4231 RVA: 0x0004621A File Offset: 0x0004441A
				public void ScheduleTimeInitialize(CustomerIndicatorView.UpdateView componentSystem, ref CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06001088 RID: 4232 RVA: 0x00046232 File Offset: 0x00044432
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x06001089 RID: 4233 RVA: 0x0004623C File Offset: 0x0004443C
				[BurstCompile]
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000FB2 RID: 4018
				public BurstIncrementalViewSystemBase<CustomerIndicatorView.ViewData>.BurstContext bctx;

				// Token: 0x04000FB3 RID: 4019
				public bool is_hidden;

				// Token: 0x04000FB4 RID: 4020
				private CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000FB5 RID: 4021
				[NativeDisableUnsafePtrRestriction]
				private unsafe CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000FB6 RID: 4022
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000FB7 RID: 4023
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020005B2 RID: 1458
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600108A RID: 4234 RVA: 0x0004625D File Offset: 0x0004445D
					public void ScheduleTimeInitialize(CustomerIndicatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600108B RID: 4235 RVA: 0x00046294 File Offset: 0x00044494
					public CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000FB8 RID: 4024
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000FB9 RID: 4025
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000FBA RID: 4026
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000FBB RID: 4027
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCustomerIndicator> forParameter_indicator;

					// Token: 0x020005B3 RID: 1459
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000FBC RID: 4028
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000FBD RID: 4029
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000FBE RID: 4030
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000FBF RID: 4031
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CCustomerIndicator>.Runtime runtime_indicator;
					}
				}

				// Token: 0x020005B4 RID: 1460
				// (Invoke) Token: 0x0600108D RID: 4237
				public unsafe delegate void RunWithoutJobSystem_00000D56$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020005B5 RID: 1461
				internal static class RunWithoutJobSystem_00000D56$BurstDirectCall
				{
					// Token: 0x06001090 RID: 4240 RVA: 0x00046305 File Offset: 0x00044505
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.Pointer == 0)
						{
							CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.DeferredCompilation, methodof(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.Pointer;
					}

					// Token: 0x06001091 RID: 4241 RVA: 0x00046334 File Offset: 0x00044534
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x06001092 RID: 4242 RVA: 0x0004634C File Offset: 0x0004454C
					public unsafe static void Constructor()
					{
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x06001093 RID: 4243 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x06001094 RID: 4244 RVA: 0x0004635D File Offset: 0x0004455D
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000D56$BurstDirectCall()
					{
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.Constructor();
					}

					// Token: 0x06001095 RID: 4245 RVA: 0x00046364 File Offset: 0x00044564
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem_00000D56$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob0.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000FC0 RID: 4032
					private static IntPtr Pointer;

					// Token: 0x04000FC1 RID: 4033
					private static IntPtr DeferredCompilation;
				}
			}

			// Token: 0x020005B6 RID: 1462
			[NoAlias]
			[DOTSCompilerGenerated]
			[BurstCompile]
			private struct <>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 : IJobChunk
			{
				// Token: 0x06001096 RID: 4246 RVA: 0x00046398 File Offset: 0x00044598
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CHasIndicator indicator, in CPatience patience)
				{
					CLinkedView clinkedView;
					if (!this.ctx.Require<CLinkedView>(indicator.Indicator, out clinkedView))
					{
						return;
					}
					this.bctx.ProposeUpdate(clinkedView, new CustomerIndicatorView.ViewData
					{
						HasPatience = patience.Active,
						Patience = ((patience.StartTime > 0f) ? patience.RemainingTime : 1f),
						PatienceReason = this.patience_reason,
						IsHidden = !patience.Active,
						IsActivelyDecreasing = (patience.LastUpdateRate != 0f)
					}, 0);
				}

				// Token: 0x06001097 RID: 4247 RVA: 0x0004643D File Offset: 0x0004463D
				public void ReadFromDisplayClass(ref CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.ctx = displayClass.ctx;
					this.bctx = displayClass.bctx;
					this.patience_reason = displayClass.patience_reason;
				}

				// Token: 0x06001098 RID: 4248 RVA: 0x00046463 File Offset: 0x00044663
				public void WriteToDisplayClass(ref CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.ctx = this.ctx;
					displayClass.bctx = this.bctx;
					displayClass.patience_reason = this.patience_reason;
				}

				// Token: 0x06001099 RID: 4249 RVA: 0x0004648C File Offset: 0x0004468C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600109A RID: 4250 RVA: 0x000464D0 File Offset: 0x000446D0
				[MethodImpl(MethodImplOptions.NoInlining)]
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, [NoAlias] ref CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_indicator.For(i), runtimes.runtime_patience.For(i));
					}
				}

				// Token: 0x0600109B RID: 4251 RVA: 0x00046552 File Offset: 0x00044752
				public void ScheduleTimeInitialize(CustomerIndicatorView.UpdateView componentSystem, ref CustomerIndicatorView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600109C RID: 4252 RVA: 0x0004656A File Offset: 0x0004476A
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.Invoke(archetypeChunkIterator, jobData);
				}

				// Token: 0x0600109D RID: 4253 RVA: 0x00046574 File Offset: 0x00044774
				[MonoPInvokeCallback(typeof(InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate))]
				[BurstCompile]
				[MethodImpl(MethodImplOptions.AggressiveInlining)]
				public unsafe static void RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1 ptr = ref UnsafeUtility.AsRef<CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000FC2 RID: 4034
				public EntityContext ctx;

				// Token: 0x04000FC3 RID: 4035
				public BurstIncrementalViewSystemBase<CustomerIndicatorView.ViewData>.BurstContext bctx;

				// Token: 0x04000FC4 RID: 4036
				public PatienceReason patience_reason;

				// Token: 0x04000FC5 RID: 4037
				private CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000FC6 RID: 4038
				[NativeDisableUnsafePtrRestriction]
				private unsafe CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000FC7 RID: 4039
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x04000FC8 RID: 4040
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldBurst;

				// Token: 0x020005B7 RID: 1463
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600109E RID: 4254 RVA: 0x00046595 File Offset: 0x00044795
					public void ScheduleTimeInitialize(CustomerIndicatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_indicator.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_patience.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600109F RID: 4255 RVA: 0x000465CC File Offset: 0x000447CC
					public CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_indicator = this.forParameter_indicator.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000FC9 RID: 4041
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000FCA RID: 4042
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000FCB RID: 4043
					[NoAlias]
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CHasIndicator> forParameter_indicator;

					// Token: 0x04000FCC RID: 4044
					[ReadOnly]
					[NoAlias]
					private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

					// Token: 0x020005B8 RID: 1464
					[NoAlias]
					public struct Runtimes
					{
						// Token: 0x04000FCD RID: 4045
						[NoAlias]
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000FCE RID: 4046
						[NoAlias]
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000FCF RID: 4047
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CHasIndicator>.Runtime runtime_indicator;

						// Token: 0x04000FD0 RID: 4048
						[NoAlias]
						public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;
					}
				}

				// Token: 0x020005B9 RID: 1465
				// (Invoke) Token: 0x060010A1 RID: 4257
				public unsafe delegate void RunWithoutJobSystem_00000D5F$PostfixBurstDelegate(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData);

				// Token: 0x020005BA RID: 1466
				internal static class RunWithoutJobSystem_00000D5F$BurstDirectCall
				{
					// Token: 0x060010A4 RID: 4260 RVA: 0x0004663D File Offset: 0x0004483D
					[BurstDiscard]
					private unsafe static void GetFunctionPointerDiscard(ref IntPtr A_0)
					{
						if (CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.Pointer == 0)
						{
							CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.Pointer = BurstCompiler.GetILPPMethodFunctionPointer2(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.DeferredCompilation, methodof(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(ArchetypeChunkIterator*, void*)).MethodHandle, typeof(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$PostfixBurstDelegate).TypeHandle);
						}
						A_0 = CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.Pointer;
					}

					// Token: 0x060010A5 RID: 4261 RVA: 0x0004666C File Offset: 0x0004486C
					private static IntPtr GetFunctionPointer()
					{
						IntPtr intPtr = (IntPtr)0;
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.GetFunctionPointerDiscard(ref intPtr);
						return intPtr;
					}

					// Token: 0x060010A6 RID: 4262 RVA: 0x00046684 File Offset: 0x00044884
					public unsafe static void Constructor()
					{
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.DeferredCompilation = BurstCompiler.CompileILPPMethod2(methodof(CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem(ArchetypeChunkIterator*, void*)).MethodHandle);
					}

					// Token: 0x060010A7 RID: 4263 RVA: 0x0000224F File Offset: 0x0000044F
					public static void Initialize()
					{
					}

					// Token: 0x060010A8 RID: 4264 RVA: 0x00046695 File Offset: 0x00044895
					// Note: this type is marked as 'beforefieldinit'.
					static RunWithoutJobSystem_00000D5F$BurstDirectCall()
					{
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.Constructor();
					}

					// Token: 0x060010A9 RID: 4265 RVA: 0x0004669C File Offset: 0x0004489C
					public unsafe static void Invoke(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
					{
						if (BurstCompiler.IsEnabled)
						{
							IntPtr functionPointer = CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem_00000D5F$BurstDirectCall.GetFunctionPointer();
							if (functionPointer != 0)
							{
								calli(System.Void(Unity.Entities.ArchetypeChunkIterator*,System.Void*), archetypeChunkIterator, jobData, functionPointer);
								return;
							}
						}
						CustomerIndicatorView.UpdateView.<>c__DisplayClass_PopulateNewViewUpdates_LambdaJob1.RunWithoutJobSystem$BurstManaged(archetypeChunkIterator, jobData);
					}

					// Token: 0x04000FD1 RID: 4049
					private static IntPtr Pointer;

					// Token: 0x04000FD2 RID: 4050
					private static IntPtr DeferredCompilation;
				}
			}
		}

		// Token: 0x020005BB RID: 1467
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<CustomerIndicatorView.ViewData>
		{
			// Token: 0x060010AA RID: 4266 RVA: 0x000466D0 File Offset: 0x000448D0
			public bool IsChangedFrom(CustomerIndicatorView.ViewData check)
			{
				return this.HasPatience != check.HasPatience || this.Patience != check.Patience || this.PatienceReason != check.PatienceReason || this.Drink != check.Drink || this.WantsDrink != check.WantsDrink || this.IsHidden != check.IsHidden || this.IsObfuscated != check.IsObfuscated || this.PatienceFactors != check.PatienceFactors || this.IsActivelyDecreasing != check.IsActivelyDecreasing;
			}

			// Token: 0x04000FD3 RID: 4051
			[Key(0)]
			public bool HasPatience;

			// Token: 0x04000FD4 RID: 4052
			[Key(1)]
			public float Patience;

			// Token: 0x04000FD5 RID: 4053
			[Key(2)]
			public PatienceReason PatienceReason;

			// Token: 0x04000FD6 RID: 4054
			[Key(3)]
			public DrinkData Drink;

			// Token: 0x04000FD7 RID: 4055
			[Key(4)]
			public bool WantsDrink;

			// Token: 0x04000FD8 RID: 4056
			[Key(5)]
			public bool IsHidden;

			// Token: 0x04000FD9 RID: 4057
			[Key(6)]
			public DisplayedPatienceFactor PatienceFactors;

			// Token: 0x04000FDA RID: 4058
			[Key(7)]
			public bool IsObfuscated;

			// Token: 0x04000FDB RID: 4059
			[Key(8)]
			public bool IsActivelyDecreasing;
		}
	}
}
