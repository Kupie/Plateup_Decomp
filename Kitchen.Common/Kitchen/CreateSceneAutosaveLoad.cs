using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000365 RID: 869
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateSceneAutosaveLoad : GenericSystemBase
	{
		// Token: 0x06000A36 RID: 2614 RVA: 0x0002D2C2 File Offset: 0x0002B4C2
		protected override void Initialise()
		{
			base.Initialise();
			this.Views = base.GetEntityQuery(new ComponentType[] { typeof(CLinkedView) });
			base.RequireSingletonForUpdate<SCreateScene>();
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0002D2F8 File Offset: 0x0002B4F8
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SCreateScene_5.GetSingleton<SCreateScene>().Type != SceneType.LoadFullAutosave)
			{
				return;
			}
			try
			{
				NativeArray<CLinkedView> nativeArray = this.Views.ToComponentDataArray<CLinkedView>(Allocator.Temp);
				foreach (CLinkedView clinkedView in nativeArray)
				{
					base.Router.BroadcastUpdate<DestroyViewData>(clinkedView.Identifier, default(DestroyViewData), MessageType.DestroyView);
				}
				nativeArray.Dispose();
				SSelectedLocation sselectedLocation;
				if (!base.TryGetSingleton<SSelectedLocation>(out sselectedLocation) || !sselectedLocation.Valid || !Persistence.FullWorld.Load(base.World.EntityManager, sselectedLocation.Selected.Slot))
				{
					Debug.LogWarning("Failed to load disc backup, returning to lobby");
					Session.ResetGame();
				}
				else
				{
					base.Set<SSelectedLocation>(sselectedLocation);
					base.MarkTransitionStageCompleted();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				Session.ResetGame();
			}
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002D470 File Offset: 0x0002B670
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateScene_5 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateScene>() });
		}

		// Token: 0x04000934 RID: 2356
		private EntityQuery Views;

		// Token: 0x04000935 RID: 2357
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateScene_5;
	}
}
