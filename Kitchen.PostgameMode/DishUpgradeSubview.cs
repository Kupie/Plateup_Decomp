using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000046 RID: 70
	public class DishUpgradeSubview : MonoBehaviour, INewsItemSubview
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x0000683B File Offset: 0x00004A3B
		private void Awake()
		{
			this.Text.text = GameData.Main.GlobalLocalisation["REWARD_NEW_DISH"];
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000685C File Offset: 0x00004A5C
		public void SetItem(int id)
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
			Dish dish;
			if (GameData.Main.TryGet<Dish>(id, out dish, true))
			{
				GameObject gameObject = ((dish.DisplayPrefab == null) ? dish.IconPrefab : dish.DisplayPrefab);
				this.Prefab = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, this.Container.transform);
				this.Prefab.transform.localPosition = Vector3.zero;
			}
		}

		// Token: 0x040000BC RID: 188
		public GameObject Container;

		// Token: 0x040000BD RID: 189
		public TextMeshPro Text;

		// Token: 0x040000BE RID: 190
		private int CurrentID;

		// Token: 0x040000BF RID: 191
		private GameObject Prefab;
	}
}
