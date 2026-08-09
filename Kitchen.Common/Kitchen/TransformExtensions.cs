using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004DA RID: 1242
	public static class TransformExtensions
	{
		// Token: 0x06000E5B RID: 3675 RVA: 0x0003DD6F File Offset: 0x0003BF6F
		public static GameObject AddChild(this Transform t)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.parent = t;
			gameObject.transform.Reset();
			gameObject.SetLayer(t.gameObject.layer);
			return gameObject;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0003DD9E File Offset: 0x0003BF9E
		public static void Reset(this Transform t)
		{
			t.localPosition = Vector3.zero;
			t.localScale = Vector3.one;
			t.localRotation = Quaternion.identity;
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0003DDC1 File Offset: 0x0003BFC1
		public static void ParentTo(this Transform t, Transform parent)
		{
			t.parent = parent;
			t.Reset();
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0003DDD0 File Offset: 0x0003BFD0
		public static void ParentTo(this Transform t, GameObject parent)
		{
			t.ParentTo(parent.transform);
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0003DDE0 File Offset: 0x0003BFE0
		public static void RemoveChildren(this Transform t)
		{
			foreach (object obj in t)
			{
				Transform transform = obj as Transform;
				if (transform != null)
				{
					global::UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
		}
	}
}
