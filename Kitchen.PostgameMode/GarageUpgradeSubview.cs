using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000048 RID: 72
	public class GarageUpgradeSubview : MonoBehaviour, INewsItemSubview
	{
		// Token: 0x060000AC RID: 172 RVA: 0x0000699C File Offset: 0x00004B9C
		public void SetItem(int id, PlantStrength strength, int modifier)
		{
			if (this.CurrentID == id)
			{
				return;
			}
			if (this.Prefab != null)
			{
				global::UnityEngine.Object.Destroy(this.Prefab);
			}
			this.CurrentID = id;
			if (this.CurrentID == 0)
			{
				return;
			}
			Appliance appliance;
			if (!GameData.Main.TryGet<Appliance>(id, out appliance, false))
			{
				return;
			}
			bool flag = appliance is Plant;
			this.CrateRewardContainer.SetActive(!flag);
			this.PlantRewardContainer.SetActive(flag);
			GameObject gameObject = (flag ? this.PlantHolder : this.CrateHolder);
			this.Text.text = GameData.Main.GlobalLocalisation[flag ? "REWARD_NEW_GREENHOUSE" : "REWARD_NEW_GARAGE"];
			GameObject prefab = appliance.Prefab;
			this.Prefab = global::UnityEngine.Object.Instantiate<GameObject>(prefab, gameObject.transform);
			this.Prefab.transform.localPosition = Vector3.zero;
			Appliance appliance2;
			if (modifier != 0 && GameData.Main.TryGet<Appliance>(modifier, out appliance2, false))
			{
				GameObject prefab2 = appliance2.Prefab;
				this.Prefab = global::UnityEngine.Object.Instantiate<GameObject>(prefab2, this.PlantSubHolder.transform);
				this.Prefab.transform.localPosition = Vector3.zero;
			}
			if (flag)
			{
				PlantPotView componentInChildren = prefab.GetComponentInChildren<PlantPotView>();
				if (componentInChildren != null)
				{
					componentInChildren.UpdateData(new PlantPotView.ViewData
					{
						Strength = strength.Power
					});
					return;
				}
			}
			else
			{
				this.Crate.UpdateData(new CrateView.ViewData
				{
					Prefab = this.CurrentID
				});
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006B24 File Offset: 0x00004D24
		public void SetItem(int id)
		{
			this.SetItem(id, default(PlantStrength), 0);
		}

		// Token: 0x040000C4 RID: 196
		public GameObject CrateRewardContainer;

		// Token: 0x040000C5 RID: 197
		public GameObject PlantRewardContainer;

		// Token: 0x040000C6 RID: 198
		public GameObject CrateHolder;

		// Token: 0x040000C7 RID: 199
		public GameObject PlantHolder;

		// Token: 0x040000C8 RID: 200
		public GameObject PlantSubHolder;

		// Token: 0x040000C9 RID: 201
		public CrateView Crate;

		// Token: 0x040000CA RID: 202
		public TextMeshPro Text;

		// Token: 0x040000CB RID: 203
		private int CurrentID;

		// Token: 0x040000CC RID: 204
		private GameObject Prefab;
	}
}
