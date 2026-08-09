using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200046F RID: 1135
	public static class PrefabSnapshot
	{
		// Token: 0x06000C72 RID: 3186 RVA: 0x00038814 File Offset: 0x00036A14
		private static void CacheShaderValues()
		{
			PrefabSnapshot.NightFade = Shader.GetGlobalFloat(PrefabSnapshot.Fade);
			Shader.SetGlobalFloat(PrefabSnapshot.Fade, 0f);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x00038834 File Offset: 0x00036A34
		private static void ResetShaderValues()
		{
			Shader.SetGlobalFloat(PrefabSnapshot.Fade, PrefabSnapshot.NightFade);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00038845 File Offset: 0x00036A45
		public static void ClearCache()
		{
			PrefabSnapshot.Snapshots.Clear();
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00038851 File Offset: 0x00036A51
		public static bool HasSnapshot(int cache_id)
		{
			if (PrefabSnapshot.Snapshots == null)
			{
				PrefabSnapshot.Snapshots = new Dictionary<int, Texture2D>();
			}
			return PrefabSnapshot.Snapshots.ContainsKey(cache_id);
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x00038870 File Offset: 0x00036A70
		public static Texture2D GetSnapshot(GameObject prefab, bool skip_cache = false)
		{
			int instanceID = prefab.GetInstanceID();
			if (PrefabSnapshot.Snapshots == null)
			{
				PrefabSnapshot.Snapshots = new Dictionary<int, Texture2D>();
			}
			if (skip_cache || !PrefabSnapshot.Snapshots.ContainsKey(instanceID) || PrefabSnapshot.Snapshots[instanceID] == null)
			{
				PrefabSnapshot.CacheShaderValues();
				Quaternion quaternion = Quaternion.LookRotation(new Vector3(0f, 0f, 1f), Vector3.up);
				SnapshotTexture snapshotTexture = Snapshot.RenderPrefabToTexture(128, 128, prefab, quaternion, 0.5f, 0.5f, -10f, 10f, 1f, default(Vector3));
				PrefabSnapshot.ResetShaderValues();
				PrefabSnapshot.Snapshots[instanceID] = snapshotTexture.Snapshot;
			}
			return PrefabSnapshot.Snapshots[instanceID];
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00038934 File Offset: 0x00036B34
		public static Texture2D GetCosmeticSnapshot(PlayerCosmetic cosmetic, int width = 512, int height = 512)
		{
			int id = cosmetic.ID;
			if (PrefabSnapshot.Snapshots == null)
			{
				PrefabSnapshot.Snapshots = new Dictionary<int, Texture2D>();
			}
			if (!PrefabSnapshot.Snapshots.ContainsKey(id) || PrefabSnapshot.Snapshots[id] == null)
			{
				PrefabSnapshot.CacheShaderValues();
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>((cosmetic.CosmeticType == CosmeticType.Hat) ? GameData.Main.ReferableObjects.CosmeticHatSnapshotPrefab : GameData.Main.ReferableObjects.CosmeticBodySnapshotPrefab);
				PlayerCosmeticSubview component = gameObject.GetComponent<PlayerCosmeticSubview>();
				component.SetCosmetic(cosmetic);
				SnapshotTexture snapshotTexture = Snapshot.RenderToTexture(width, height, component.gameObject, 1f, 1f, -10f, 10f, component.transform.localPosition);
				PrefabSnapshot.ResetShaderValues();
				gameObject.SetActive(false);
				global::UnityEngine.Object.Destroy(gameObject);
				PrefabSnapshot.Snapshots[id] = snapshotTexture.Snapshot;
			}
			return PrefabSnapshot.Snapshots[id];
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00038A18 File Offset: 0x00036C18
		public static Texture2D GetCardSnapshot(UnlockCardElement element, ICard card, int width = 512, int height = 512)
		{
			UnlockCard unlockCard = card as UnlockCard;
			int num;
			if (unlockCard == null)
			{
				Dish dish = card as Dish;
				num = ((dish != null) ? dish.ID : 0);
			}
			else
			{
				num = unlockCard.ID;
			}
			int num2 = num;
			if (PrefabSnapshot.Snapshots == null)
			{
				PrefabSnapshot.Snapshots = new Dictionary<int, Texture2D>();
			}
			if (num2 != 0 || !PrefabSnapshot.Snapshots.ContainsKey(num2) || PrefabSnapshot.Snapshots[num2] == null)
			{
				PrefabSnapshot.CacheShaderValues();
				element.SetUnlock(card);
				SnapshotTexture snapshotTexture = Snapshot.RenderToTexture(width, height, element.gameObject, 1f, 1f, -10f, 10f, element.transform.localPosition);
				PrefabSnapshot.ResetShaderValues();
				PrefabSnapshot.Snapshots[num2] = snapshotTexture.Snapshot;
			}
			return PrefabSnapshot.Snapshots[num2];
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00038ADC File Offset: 0x00036CDC
		public static Texture2D GetItemSnapshot(GameObject prefab)
		{
			int instanceID = prefab.GetInstanceID();
			if (PrefabSnapshot.Snapshots == null)
			{
				PrefabSnapshot.Snapshots = new Dictionary<int, Texture2D>();
			}
			if (!PrefabSnapshot.Snapshots.ContainsKey(instanceID) || PrefabSnapshot.Snapshots[instanceID] == null)
			{
				PrefabSnapshot.CacheShaderValues();
				Quaternion quaternion = Quaternion.LookRotation(new Vector3(1f, -1f, 1f), new Vector3(0f, 1f, 1f));
				SnapshotTexture snapshotTexture = Snapshot.RenderPrefabToTexture(512, 512, prefab, quaternion, 0.5f, 0.5f, -10f, 10f, 1f, default(Vector3));
				PrefabSnapshot.ResetShaderValues();
				PrefabSnapshot.Snapshots[instanceID] = snapshotTexture.Snapshot;
			}
			return PrefabSnapshot.Snapshots[instanceID];
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00038BAC File Offset: 0x00036DAC
		public static Texture2D GetApplianceSnapshot(GameObject prefab, bool skip_cache = false)
		{
			int instanceID = prefab.GetInstanceID();
			if (PrefabSnapshot.Snapshots == null)
			{
				PrefabSnapshot.Snapshots = new Dictionary<int, Texture2D>();
			}
			if (skip_cache || !PrefabSnapshot.Snapshots.ContainsKey(instanceID) || PrefabSnapshot.Snapshots[instanceID] == null)
			{
				PrefabSnapshot.CacheShaderValues();
				Quaternion quaternion = Quaternion.LookRotation(new Vector3(1f, -1f, 1f), new Vector3(0f, 1f, 1f));
				SnapshotTexture snapshotTexture = Snapshot.RenderPrefabToTexture(512, 512, prefab, quaternion, 0.5f, 0.5f, -10f, 10f, 0.5f, -0.25f * new Vector3(0f, 1f, 1f));
				PrefabSnapshot.ResetShaderValues();
				PrefabSnapshot.Snapshots[instanceID] = snapshotTexture.Snapshot;
			}
			return PrefabSnapshot.Snapshots[instanceID];
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00038C94 File Offset: 0x00036E94
		public static Texture2D GetFoodSnapshot(GameObject prefab, ItemView.ViewData data)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
			gameObject.GetComponent<ItemView>().UpdateData(data);
			PrefabSnapshot.CacheShaderValues();
			Quaternion quaternion = Quaternion.LookRotation(new Vector3(0f, -0.5f, 0.5f), Vector3.up);
			SnapshotTexture snapshotTexture = Snapshot.RenderPrefabToTexture(128, 128, gameObject, quaternion, 0.5f, 0.5f, -10f, 10f, 1f, default(Vector3));
			PrefabSnapshot.ResetShaderValues();
			global::UnityEngine.Object.Destroy(gameObject);
			return snapshotTexture.Snapshot;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00038D20 File Offset: 0x00036F20
		public static Texture2D GetLayoutSnapshot(SiteView prefab, LayoutBlueprint blueprint)
		{
			int id = blueprint.ID;
			Texture2D texture2D;
			if (PrefabSnapshot._CachedImages.TryGetValue(id, out texture2D) && texture2D != null)
			{
				return texture2D;
			}
			SiteView siteView = global::UnityEngine.Object.Instantiate<SiteView>(prefab);
			siteView.UpdateData(new SiteView.ViewData
			{
				Floorplan = blueprint
			});
			PrefabSnapshot.CacheShaderValues();
			Quaternion quaternion = Quaternion.LookRotation(new Vector3(0f, 0f, 1f), Vector3.up);
			SnapshotTexture snapshotTexture = Snapshot.RenderPrefabToTexture(128, 128, siteView.gameObject, quaternion, 1.5f, 1.5f, -10f, 10f, 1f, default(Vector3));
			PrefabSnapshot.ResetShaderValues();
			global::UnityEngine.Object.Destroy(siteView.GameObject);
			if (PrefabSnapshot._CachedImages.Count > PrefabSnapshot.CacheMaxSize)
			{
				PrefabSnapshot._CachedImages.Clear();
			}
			PrefabSnapshot._CachedImages[id] = snapshotTexture.Snapshot;
			return snapshotTexture.Snapshot;
		}

		// Token: 0x04000BC5 RID: 3013
		private static Dictionary<int, Texture2D> Snapshots = new Dictionary<int, Texture2D>();

		// Token: 0x04000BC6 RID: 3014
		private static float NightFade;

		// Token: 0x04000BC7 RID: 3015
		private static readonly int Fade = Shader.PropertyToID("_NightFade");

		// Token: 0x04000BC8 RID: 3016
		private static int CacheMaxSize = 20;

		// Token: 0x04000BC9 RID: 3017
		private static Dictionary<int, Texture2D> _CachedImages = new Dictionary<int, Texture2D>();
	}
}
