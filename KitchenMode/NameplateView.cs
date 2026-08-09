using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Controllers;
using KitchenData;
using MessagePack;
using Platforms;
using Sirenix.Utilities;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200034E RID: 846
	[Serializable]
	public class NameplateView : UpdatableObjectView<NameplateView.ViewData>, ISpecificViewResponse
	{
		// Token: 0x060009C1 RID: 2497 RVA: 0x00027718 File Offset: 0x00025918
		private static List<string> GetSafeNames()
		{
			if (NameplateView._SafeNames == null)
			{
				NameplateView._SafeNames = new List<string>();
			}
			NameplateView._SafeNames.Clear();
			List<Dish> currentlyAvailableDishes = GameInfo.CurrentlyAvailableDishes;
			if (currentlyAvailableDishes.IsNullOrEmpty<Dish>())
			{
				return NameplateView._SafeNames;
			}
			foreach (Dish dish in currentlyAvailableDishes)
			{
				if (!dish.StartingNameSet.IsNullOrEmpty<string>())
				{
					NameplateView._SafeNames.AddRange(dish.StartingNameSet);
				}
			}
			NameplateView._SafeNames.Sort();
			return NameplateView._SafeNames;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000277BC File Offset: 0x000259BC
		protected override void UpdateData(NameplateView.ViewData view_data)
		{
			this.Nameplate.text = (PlatformSettings.AllowUGC ? view_data.RestaurantName : view_data.StartingRestaurantName);
			if (view_data.RequestingInputSource == InputSourceIdentifier.Identifier)
			{
				if (PlatformSettings.AllowUGC)
				{
					TextInputView.RequestTextInput(base.Localisation["INPUT_TITLE_RENAME_RESTAURANT"], "", 24, new Action<TextInputView.TextInputState, string>(this.HandleNewName));
					return;
				}
				this.RequestNewPredefinedName(view_data.RestaurantName);
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002783C File Offset: 0x00025A3C
		private void RequestNewPredefinedName(string current_name)
		{
			List<string> safeNames = NameplateView.GetSafeNames();
			if (!safeNames.Any<string>())
			{
				return;
			}
			int num = safeNames.IndexOf(current_name);
			if (num == -1)
			{
				num = global::UnityEngine.Random.Range(0, safeNames.Count);
			}
			string text = safeNames[(num + 1) % safeNames.Count];
			Action<IResponseData, Type> callback = this.Callback;
			if (callback == null)
			{
				return;
			}
			callback(new NameplateView.ResponseData
			{
				NewName = text
			}, typeof(NameplateView.ResponseData));
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000278B4 File Offset: 0x00025AB4
		private void HandleNewName(TextInputView.TextInputState state, string result)
		{
			if (state == TextInputView.TextInputState.TextEntryComplete)
			{
				if (result == "")
				{
					result = this.Nameplate.text;
				}
				Action<IResponseData, Type> callback = this.Callback;
				if (callback == null)
				{
					return;
				}
				callback(new NameplateView.ResponseData
				{
					NewName = result
				}, typeof(NameplateView.ResponseData));
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0002790F File Offset: 0x00025B0F
		public void SetCallback(Action<IResponseData, Type> callback)
		{
			this.Callback = callback;
		}

		// Token: 0x040008FD RID: 2301
		private static List<string> _SafeNames = new List<string>();

		// Token: 0x040008FE RID: 2302
		private string safeRestaurantName;

		// Token: 0x040008FF RID: 2303
		[Header("References")]
		[SerializeField]
		private TextMeshPro Nameplate;

		// Token: 0x04000900 RID: 2304
		public Action<IResponseData, Type> Callback;

		// Token: 0x0200034F RID: 847
		public class UpdateView : ResponsiveViewSystemBase<NameplateView.ViewData, NameplateView.ResponseData>
		{
			// Token: 0x060009C8 RID: 2504 RVA: 0x0002792C File Offset: 0x00025B2C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060009CB RID: 2507 RVA: 0x00027AEE File Offset: 0x00025CEE
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = NameplateView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060009CC RID: 2508 RVA: 0x00027B14 File Offset: 0x00025D14
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadWrite<CRenameRestaurant>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000901 RID: 2305
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000902 RID: 2306
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000351 RID: 849
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0
			{
				// Token: 0x060009CF RID: 2511 RVA: 0x00027B90 File Offset: 0x00025D90
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CRenameRestaurant name, [In] ref CLinkedView linked_view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, ref name, in linked_view);
				}

				// Token: 0x060009D1 RID: 2513 RVA: 0x00027BC0 File Offset: 0x00025DC0
				public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
				{
					ref NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
					Entity entity2 = ptr.runtime_entity.For(entity);
					int num = ptr.runtime_entityInQueryIndex.For(entity);
					CRenameRestaurant crenameRestaurant2;
					CRenameRestaurant crenameRestaurant = ptr.runtime_name.For(entity, out crenameRestaurant2);
					CLinkedView clinkedView2;
					CLinkedView clinkedView = ptr.runtime_linked_view.For(entity, out clinkedView2);
					UnsafeUtility.AsRef<NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, num, ref crenameRestaurant, ref clinkedView);
					ptr.runtime_name.WriteBack(entity, ref crenameRestaurant, ref crenameRestaurant2);
				}

				// Token: 0x060009D2 RID: 2514 RVA: 0x00027C64 File Offset: 0x00025E64
				public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
				{
					NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
					this._runtimes = &runtimes;
					runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
				}

				// Token: 0x060009D3 RID: 2515 RVA: 0x00027CAD File Offset: 0x00025EAD
				public void ScheduleTimeInitialize(NameplateView.UpdateView componentSystem)
				{
					this.hostInstance = componentSystem;
				}

				// Token: 0x04000904 RID: 2308
				public NameplateView.UpdateView hostInstance;

				// Token: 0x04000905 RID: 2309
				private NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000906 RID: 2310
				[NativeDisableUnsafePtrRestriction]
				private unsafe NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000907 RID: 2311
				public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

				// Token: 0x02000352 RID: 850
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060009D4 RID: 2516 RVA: 0x00027CB6 File Offset: 0x00025EB6
					public void ScheduleTimeInitialize(NameplateView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_name.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060009D5 RID: 2517 RVA: 0x00027CEC File Offset: 0x00025EEC
					public NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
					{
						NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(NameplateView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
						runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
						runtimes.runtime_entity = this.forParameter_entity.PrepareToExecuteWithStructuralChanges(p0, p1);
						runtimes.runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteWithStructuralChanges(p0, p1);
						runtimes.runtime_name = this.forParameter_name.PrepareToExecuteWithStructuralChanges(p0, p1);
						runtimes.runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteWithStructuralChanges(p0, p1);
						return runtimes;
					}

					// Token: 0x04000908 RID: 2312
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000909 RID: 2313
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400090A RID: 2314
					private LambdaParameterValueProvider_IComponentData<CRenameRestaurant> forParameter_name;

					// Token: 0x0400090B RID: 2315
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x02000353 RID: 851
					public struct Runtimes
					{
						// Token: 0x0400090C RID: 2316
						public StructuralChangeEntityProvider _entityProvider;

						// Token: 0x0400090D RID: 2317
						public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_entity;

						// Token: 0x0400090E RID: 2318
						public LambdaParameterValueProvider_EntityInQueryIndex.StructuralChangeRuntime runtime_entityInQueryIndex;

						// Token: 0x0400090F RID: 2319
						public LambdaParameterValueProvider_IComponentData<CRenameRestaurant>.StructuralChangeRuntime runtime_name;

						// Token: 0x04000910 RID: 2320
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.StructuralChangeRuntime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x02000354 RID: 852
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<NameplateView.ViewData>
		{
			// Token: 0x060009D6 RID: 2518 RVA: 0x00027D6F File Offset: 0x00025F6F
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<NameplateView>(false);
			}

			// Token: 0x060009D7 RID: 2519 RVA: 0x00027D78 File Offset: 0x00025F78
			public bool IsChangedFrom(NameplateView.ViewData check)
			{
				return this.RequestingInputSource != check.RequestingInputSource || this.RestaurantName != check.RestaurantName || this.StartingRestaurantName != check.StartingRestaurantName;
			}

			// Token: 0x04000911 RID: 2321
			[Key(0)]
			public int RequestingInputSource;

			// Token: 0x04000912 RID: 2322
			[Key(1)]
			public string RestaurantName;

			// Token: 0x04000913 RID: 2323
			[Key(2)]
			public string StartingRestaurantName;
		}

		// Token: 0x02000355 RID: 853
		[MessagePackObject(false)]
		[Serializable]
		public struct ResponseData : IResponseData, IViewResponseData
		{
			// Token: 0x04000914 RID: 2324
			[Key(0)]
			public string NewName;
		}
	}
}
