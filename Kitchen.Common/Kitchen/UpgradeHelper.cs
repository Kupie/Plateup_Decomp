using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000446 RID: 1094
	public static class UpgradeHelper
	{
		// Token: 0x06000C39 RID: 3129 RVA: 0x000378A0 File Offset: 0x00035AA0
		public static void AddUpgrades(IFranchiseUpgrade upg, Entity ent, EntityContext ctx)
		{
			if (upg is CUpgradeExtraDish)
			{
				CUpgradeExtraDish cupgradeExtraDish = (CUpgradeExtraDish)upg;
				ctx.Set<CUpgradeExtraDish>(ent, cupgradeExtraDish);
				return;
			}
			if (upg is CUpgradeExtraLayout)
			{
				CUpgradeExtraLayout cupgradeExtraLayout = (CUpgradeExtraLayout)upg;
				ctx.Set<CUpgradeExtraLayout>(ent, cupgradeExtraLayout);
				return;
			}
			if (upg is CUpgradeHasGarage)
			{
				CUpgradeHasGarage cupgradeHasGarage = (CUpgradeHasGarage)upg;
				ctx.Set<CUpgradeHasGarage>(ent, cupgradeHasGarage);
				return;
			}
			if (upg is CUpgradeAdvancedBuildMode)
			{
				CUpgradeAdvancedBuildMode cupgradeAdvancedBuildMode = (CUpgradeAdvancedBuildMode)upg;
				ctx.Set<CUpgradeAdvancedBuildMode>(ent, cupgradeAdvancedBuildMode);
				return;
			}
			if (upg is CUpgradeDishCabinet)
			{
				CUpgradeDishCabinet cupgradeDishCabinet = (CUpgradeDishCabinet)upg;
				ctx.Set<CUpgradeDishCabinet>(ent, cupgradeDishCabinet);
				return;
			}
			Debug.LogWarning(string.Format("Unhandled upgrade ${0}", upg));
		}
	}
}
