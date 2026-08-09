using System;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000047 RID: 71
	public class FranchiseUpgradeSubview : MonoBehaviour, INewsItemSubview
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00006900 File Offset: 0x00004B00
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
			GameObject prefab = GameData.Main.GetPrefab(id);
			if (prefab == null)
			{
				this.NoPrefab.SetActive(true);
				return;
			}
			this.NoPrefab.SetActive(false);
			this.Prefab = global::UnityEngine.Object.Instantiate<GameObject>(prefab, this.Container.transform);
			this.Prefab.transform.localPosition = Vector3.zero;
		}

		// Token: 0x040000C0 RID: 192
		public GameObject Container;

		// Token: 0x040000C1 RID: 193
		public GameObject NoPrefab;

		// Token: 0x040000C2 RID: 194
		private int CurrentID;

		// Token: 0x040000C3 RID: 195
		private GameObject Prefab;
	}
}
