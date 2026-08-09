using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002F4 RID: 756
	public class LayoutMaterialSet
	{
		// Token: 0x06000935 RID: 2357 RVA: 0x0002773B File Offset: 0x0002593B
		public LayoutMaterialSet(Dictionary<LayoutPrefabSet.MaterialType, Material> defaults)
		{
			this.Defaults = defaults;
			this.Materials = new Dictionary<int, Dictionary<LayoutMaterialType, Material>>();
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00027755 File Offset: 0x00025955
		public Material Get(Room room, LayoutMaterialType mat_type)
		{
			return this.Get(room.ID, mat_type, room.Type);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0002776C File Offset: 0x0002596C
		public Material Get(int room, LayoutMaterialType mat_type, RoomType room_type)
		{
			if (!this.Materials.ContainsKey(room))
			{
				this.Materials[room] = new Dictionary<LayoutMaterialType, Material>();
			}
			if (!this.Materials[room].ContainsKey(mat_type))
			{
				LayoutPrefabSet.MaterialType materialType = new LayoutPrefabSet.MaterialType
				{
					Room = room_type,
					Type = mat_type
				};
				Material material;
				if (this.Defaults.TryGetValue(materialType, out material))
				{
					this.Materials[room][mat_type] = new Material(material);
				}
				else
				{
					materialType.Room = RoomType.Unassigned;
					this.Materials[room][mat_type] = new Material(this.Defaults[materialType]);
				}
			}
			return this.Materials[room][mat_type];
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00027830 File Offset: 0x00025A30
		public void Dispose()
		{
			if (this.Materials != null)
			{
				foreach (KeyValuePair<int, Dictionary<LayoutMaterialType, Material>> keyValuePair in this.Materials)
				{
					foreach (KeyValuePair<LayoutMaterialType, Material> keyValuePair2 in keyValuePair.Value)
					{
						global::UnityEngine.Object.Destroy(keyValuePair2.Value);
					}
				}
			}
		}

		// Token: 0x040007F3 RID: 2035
		public Dictionary<LayoutPrefabSet.MaterialType, Material> Defaults;

		// Token: 0x040007F4 RID: 2036
		public Dictionary<int, Dictionary<LayoutMaterialType, Material>> Materials;
	}
}
