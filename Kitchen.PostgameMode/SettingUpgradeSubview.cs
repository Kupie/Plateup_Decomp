using System;
using KitchenData;
using KitchenData.Localisations;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200004D RID: 77
	public class SettingUpgradeSubview : SerializedMonoBehaviour, INewsItemSubview
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00006F79 File Offset: 0x00005179
		private void Awake()
		{
			this.Text.text = this.Localisation.Name;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00006F94 File Offset: 0x00005194
		public void SetItem(int id)
		{
			if (this.CurrentID == id)
			{
				return;
			}
			this.CurrentID = id;
			if (this.CurrentID == 0)
			{
				return;
			}
			RestaurantSetting restaurantSetting;
			if (!GameData.Main.TryGet<RestaurantSetting>(id, out restaurantSetting, false))
			{
				return;
			}
			if (this.SnowGlobe != null)
			{
				global::UnityEngine.Object.Destroy(this.SnowGlobe);
			}
			if (restaurantSetting.Prefab == null)
			{
				return;
			}
			this.SnowGlobe = global::UnityEngine.Object.Instantiate<GameObject>(restaurantSetting.Prefab);
			this.SnowGlobe.transform.parent = this.Container.transform;
			this.SnowGlobe.transform.Reset();
		}

		// Token: 0x040000EA RID: 234
		[SerializeField]
		private GameObject Container;

		// Token: 0x040000EB RID: 235
		private GameObject SnowGlobe;

		// Token: 0x040000EC RID: 236
		public GenericLocalisation Localisation;

		// Token: 0x040000ED RID: 237
		public TextMeshPro Text;

		// Token: 0x040000EE RID: 238
		private int CurrentID;
	}
}
