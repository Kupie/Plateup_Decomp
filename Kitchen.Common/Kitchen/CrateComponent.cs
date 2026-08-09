using System;
using System.Collections.Generic;
using KitchenData;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200050B RID: 1291
	public class CrateComponent : SerializedMonoBehaviour
	{
		// Token: 0x06000F28 RID: 3880 RVA: 0x0004041C File Offset: 0x0003E61C
		public void SetAppliance(int app)
		{
			foreach (KeyValuePair<Appliance, GameObject> keyValuePair in this.AppliancePrefabs)
			{
				keyValuePair.Value.SetActive(keyValuePair.Key.ID == app);
			}
		}

		// Token: 0x04000CD7 RID: 3287
		[SerializeField]
		public Dictionary<Appliance, GameObject> AppliancePrefabs = new Dictionary<Appliance, GameObject>();
	}
}
