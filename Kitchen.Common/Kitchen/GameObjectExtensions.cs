using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004D4 RID: 1236
	public static class GameObjectExtensions
	{
		// Token: 0x06000E4E RID: 3662 RVA: 0x0003DB44 File Offset: 0x0003BD44
		public static void SetLayer(this GameObject go, int layer)
		{
			Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = layer;
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0003DB78 File Offset: 0x0003BD78
		public static string GetGameObjectPath(this GameObject obj)
		{
			string text = obj.name;
			while (obj.transform.parent != null)
			{
				obj = obj.transform.parent.gameObject;
				text = "/" + obj.name + text;
			}
			return text;
		}
	}
}
