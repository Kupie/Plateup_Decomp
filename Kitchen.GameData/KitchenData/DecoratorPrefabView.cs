using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000020 RID: 32
	public class DecoratorPrefabView : DataView
	{
		// Token: 0x0600003B RID: 59 RVA: 0x0000337C File Offset: 0x0000157C
		public override void Initialise(GameData data)
		{
			base.Initialise(data);
			this.Container = new GameObject("DecoratorPrefabContainer");
			this.Container.SetActive(false);
			this.Prefabs = new Dictionary<Decor, GameObject>();
			foreach (Decor decor in data.Get<Decor>())
			{
				this.Prefabs[decor] = this.CreateSpecificPrefab(decor);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003404 File Offset: 0x00001604
		public override void Dispose()
		{
			base.Dispose();
			if (this.Container != null)
			{
				global::UnityEngine.Object.DestroyImmediate(this.Container);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003425 File Offset: 0x00001625
		public GameObject GetPrefab(Decor decor)
		{
			return this.Prefabs[decor];
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003434 File Offset: 0x00001634
		private GameObject CreateSpecificPrefab(Decor decor)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(decor.ApplicatorAppliance.Prefab, this.Container.transform, true);
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			Material material = new Material(decor.Material);
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				Material[] sharedMaterials = meshRenderer.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					if (sharedMaterials[j].name == "DECORATION_REPLACE")
					{
						sharedMaterials[j] = material;
					}
				}
				meshRenderer.sharedMaterials = sharedMaterials;
			}
			return gameObject;
		}

		// Token: 0x040000E7 RID: 231
		private Dictionary<Decor, GameObject> Prefabs;

		// Token: 0x040000E8 RID: 232
		private GameObject Container;
	}
}
