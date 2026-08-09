using System;
using System.Collections;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000516 RID: 1302
	public class MenuBackgroundItemScroller : MonoBehaviour
	{
		// Token: 0x06000F54 RID: 3924 RVA: 0x00040C68 File Offset: 0x0003EE68
		private void Start()
		{
			Camera main = Camera.main;
			if (main == null)
			{
				return;
			}
			base.transform.parent = main.transform;
			base.transform.Reset();
			Vector3[] array = new Vector3[4];
			main.CalculateFrustumCorners(new Rect(0f, 0f, 1f, 1f), main.farClipPlane, Camera.MonoOrStereoscopicEye.Mono, array);
			this.StartLineA = array[0];
			this.StartLineB = array[2];
			this.Backdrop.transform.localPosition = new Vector3(0f, 0f, this.StartLineA.z * 0.999f);
			this.Items.ShuffleInPlace<Item>();
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00040D24 File Offset: 0x0003EF24
		private void Update()
		{
			if (GameData.Main != null && !this.IsCreated)
			{
				this.IsCreated = true;
				base.StartCoroutine(this.CreateRows());
			}
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00040D4F File Offset: 0x0003EF4F
		private IEnumerator CreateRows()
		{
			this.ItemLocations.Clear();
			float num = (this.StartLineA.x + this.StartLineB.x) / 2f;
			for (float num2 = Mathf.Floor(this.StartLineA.x); num2 < Mathf.Ceil(this.StartLineB.x) + 0.5f; num2 += 1f)
			{
				if (Mathf.Abs(num2 - (this.StartLineA.x + this.StartLineB.x) / 2f) >= 4.5f)
				{
					for (float num3 = this.StartLineA.y; num3 < this.StartLineB.y; num3 += 1f)
					{
						float num4 = 2f * Mathf.Abs(num - num2) / Mathf.Abs(num - this.StartLineA.x);
						if (global::UnityEngine.Random.value < num4)
						{
							this.ItemLocations.Add(new Vector3(num2, num3, this.StartLineA.z) * 0.99f);
						}
					}
				}
			}
			this.ItemLocations.ShuffleInPlace<Vector3>();
			int i = 0;
			foreach (Vector3 vector in this.ItemLocations)
			{
				this.CreateItem(vector, -1);
				int num5 = i;
				i = num5 + 1;
				if (num5 % 10 == 0)
				{
					yield return null;
				}
			}
			List<Vector3>.Enumerator enumerator = default(List<Vector3>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00040D60 File Offset: 0x0003EF60
		private GameObject CreateItem(Vector3 pos, int index = -1)
		{
			List<Item> items = this.Items;
			int num;
			if (index <= -1)
			{
				int index2 = this.Index;
				this.Index = index2 + 1;
				num = index2 % this.Items.Count;
			}
			else
			{
				num = index;
			}
			Item item = items[num];
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(item.Prefab, base.transform, true);
			gameObject.transform.localPosition = pos;
			gameObject.transform.localRotation = Quaternion.AngleAxis(global::UnityEngine.Random.value * 360f, Vector3.back) * Quaternion.LookRotation(Vector3.up, Vector3.back);
			ItemGroupView itemGroupView;
			if (gameObject.TryGetComponent<ItemGroupView>(out itemGroupView))
			{
				ItemList randomConfiguration = GameData.Main.ItemSetView.GetRandomConfiguration(item.ID, null, true);
				itemGroupView.ForceNoColourblind = true;
				itemGroupView.PerformUpdate(item.ID, randomConfiguration, false);
			}
			return gameObject;
		}

		// Token: 0x04000CFA RID: 3322
		public List<Item> Items = new List<Item>();

		// Token: 0x04000CFB RID: 3323
		public Vector3 StartLineA;

		// Token: 0x04000CFC RID: 3324
		public Vector3 StartLineB;

		// Token: 0x04000CFD RID: 3325
		public GameObject Backdrop;

		// Token: 0x04000CFE RID: 3326
		private bool IsCreated;

		// Token: 0x04000CFF RID: 3327
		private int Index;

		// Token: 0x04000D00 RID: 3328
		public List<Vector3> ItemLocations = new List<Vector3>();
	}
}
