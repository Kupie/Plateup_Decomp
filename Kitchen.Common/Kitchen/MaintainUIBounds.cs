using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000578 RID: 1400
	[FilterModes(AllowedModes = GameSetupMode.All)]
	public class MaintainUIBounds : GenericSystemBase
	{
		// Token: 0x060010B8 RID: 4280 RVA: 0x00046414 File Offset: 0x00044614
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SAssetDirectory>();
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00046424 File Offset: 0x00044624
		protected override void OnUpdate()
		{
			Entity singletonEntity = this._SingletonEntityQuery_SAssetDirectory_14.GetSingletonEntity();
			CViewDirectory sharedComponentData = base.EntityManager.GetSharedComponentData<CViewDirectory>(singletonEntity);
			sharedComponentData.UIBounds = ViewHelpers.GetOrthoCameraBounds(sharedComponentData.UICamera);
			base.EntityManager.SetSharedComponentData<CViewDirectory>(singletonEntity, sharedComponentData);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x00046496 File Offset: 0x00044696
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SAssetDirectory_14 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SAssetDirectory>() });
		}

		// Token: 0x04000E0F RID: 3599
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SAssetDirectory_14;
	}
}
