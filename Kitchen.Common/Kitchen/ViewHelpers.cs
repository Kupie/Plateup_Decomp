using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000598 RID: 1432
	public static class ViewHelpers
	{
		// Token: 0x06001120 RID: 4384 RVA: 0x00047B08 File Offset: 0x00045D08
		public static Vector3 WorldToScreen(Camera camera, Vector3 position)
		{
			Vector3 vector = camera.WorldToScreenPoint(position);
			return new Vector3(vector.x / (float)camera.pixelWidth, vector.y / (float)camera.pixelHeight, 0f);
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00047B44 File Offset: 0x00045D44
		public static Vector3 ScaleToBounds(Bounds bounds, Vector3 position)
		{
			return new Vector3(position.x * bounds.size.x + bounds.min.x, position.y * bounds.size.y + bounds.min.y, 0f);
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00047B9C File Offset: 0x00045D9C
		public static Bounds GetOrthoCameraBounds(Camera camera)
		{
			Bounds bounds = ViewHelpers.Bounds;
			if (ViewHelpers.PreviousOrthagraphicSize == camera.orthographicSize && ViewHelpers.PreviousAspect == camera.aspect)
			{
				return ViewHelpers.Bounds;
			}
			ViewHelpers.PreviousOrthagraphicSize = camera.orthographicSize;
			ViewHelpers.PreviousAspect = camera.aspect;
			float num = camera.orthographicSize * 2f;
			float num2 = num * camera.aspect;
			float num3 = num * 0.99f;
			float num4 = (num3 - num) * 0.5f;
			Vector3 vector = new Vector3(0f, num4);
			Vector3 vector2 = new Vector3(num2, num3);
			ViewHelpers.Bounds = new Bounds(vector, vector2);
			return ViewHelpers.Bounds;
		}

		// Token: 0x04000E6C RID: 3692
		private static Bounds Bounds;

		// Token: 0x04000E6D RID: 3693
		private static float PreviousOrthagraphicSize;

		// Token: 0x04000E6E RID: 3694
		private static float PreviousAspect;
	}
}
