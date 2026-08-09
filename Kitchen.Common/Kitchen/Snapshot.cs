using System;
using System.Collections.Generic;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000474 RID: 1140
	public static class Snapshot
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0003912B File Offset: 0x0003732B
		[HideInInspector]
		public static int SnapshotLayer
		{
			get
			{
				if (Snapshot._SnapshotLayer == 0)
				{
					Snapshot._SnapshotLayer = LayerMask.NameToLayer("Snapshot Camera");
				}
				return Snapshot._SnapshotLayer;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00039148 File Offset: 0x00037348
		[HideInInspector]
		private static int SnapshotLayerMask
		{
			get
			{
				if (Snapshot._SnapshotLayerMask == 0)
				{
					Snapshot._SnapshotLayerMask = LayerMask.GetMask(new string[] { "Snapshot Camera" });
				}
				return Snapshot._SnapshotLayerMask;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x0003917D File Offset: 0x0003737D
		[HideInInspector]
		public static int SnapshotTemporaryLayer
		{
			get
			{
				if (Snapshot._SnapshotTemporaryLayer == 0)
				{
					Snapshot._SnapshotTemporaryLayer = LayerMask.NameToLayer("Snapshot Temporary");
				}
				return Snapshot._SnapshotTemporaryLayer;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0003919C File Offset: 0x0003739C
		[HideInInspector]
		private static Camera SnapshotCamera
		{
			get
			{
				if (Snapshot._SnapshotCamera == null)
				{
					GameObject gameObject = GameObject.Find("Snapshot Camera");
					if (gameObject)
					{
						Snapshot._SnapshotCamera = gameObject.GetComponent<Camera>();
					}
					else
					{
						Snapshot._SnapshotCamera = new GameObject("Snapshot Camera", new Type[] { typeof(Camera) }).GetComponent<Camera>();
						Snapshot._SnapshotCamera.cullingMask = Snapshot.SnapshotLayerMask;
						Snapshot._SnapshotCamera.enabled = false;
						Snapshot._SnapshotCamera.orthographic = true;
						Snapshot._SnapshotCamera.clearFlags = CameraClearFlags.Depth;
						Snapshot._SnapshotCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
					}
				}
				return Snapshot._SnapshotCamera;
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00039258 File Offset: 0x00037458
		public static SnapshotTexture RenderPrefabToTexture(int pixel_width, int pixel_height, GameObject prefab, Quaternion rotation, float target_width, float target_height, float near = -10f, float far = 10f, float scale = 1f, Vector3 position = default(Vector3))
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefab);
			gameObject.transform.rotation = rotation;
			gameObject.transform.localScale = Vector3.one * scale;
			SnapshotTexture snapshotTexture = Snapshot.RenderToTexture(pixel_width, pixel_height, gameObject, target_width, target_height, near, far, position);
			if (PlatformSettings.IsEditor)
			{
				global::UnityEngine.Object.DestroyImmediate(gameObject);
				return snapshotTexture;
			}
			global::UnityEngine.Object.Destroy(gameObject);
			return snapshotTexture;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x000392B5 File Offset: 0x000374B5
		public static SnapshotTexture RenderToTexture(int pixel_width, int pixel_height, GameObject target, float target_width, float target_height, float near = -10f, float far = 10f, Vector3 offset = default(Vector3))
		{
			return new SnapshotTexture(Snapshot.SaveSnapshot(Snapshot.TakeSnapshot(Snapshot.SetupSnapshotAbove(pixel_width, pixel_height, target.transform.position - offset, target_width, target_height, near, far), target, pixel_width, pixel_height)), target_width, target_height);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x000392EC File Offset: 0x000374EC
		private static RenderTexture TakeSnapshot(Camera camera, GameObject target, int pixel_width, int pixel_height)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(pixel_width, pixel_height, 0, RenderTextureFormat.ARGB32);
			RenderTexture targetTexture = camera.targetTexture;
			int layer = target.layer;
			camera.targetTexture = temporary;
			List<GameObject> list = Snapshot.SetLayerActive(target, Snapshot.SnapshotTemporaryLayer);
			Snapshot.SetLayer(target, Snapshot.SnapshotLayer);
			camera.Render();
			camera.targetTexture = targetTexture;
			Snapshot.SetLayer(target, layer);
			Snapshot.RevertLayerActive(list);
			return temporary;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00039348 File Offset: 0x00037548
		private static List<GameObject> SetLayerActive(GameObject obj, int layer)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (Transform transform in obj.GetComponentsInChildren<Transform>(true))
			{
				if (transform.gameObject.layer == layer && !transform.gameObject.activeInHierarchy)
				{
					list.Add(transform.gameObject);
					transform.gameObject.SetActive(true);
				}
			}
			return list;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x000393AC File Offset: 0x000375AC
		private static void RevertLayerActive(List<GameObject> objs)
		{
			foreach (GameObject gameObject in objs)
			{
				gameObject.SetActive(false);
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x000393F8 File Offset: 0x000375F8
		private static void SetLayer(GameObject obj, int layer)
		{
			Transform[] componentsInChildren = obj.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = layer;
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0003942C File Offset: 0x0003762C
		private static Texture2D SaveSnapshot(RenderTexture snapshot)
		{
			int width = snapshot.width;
			int height = snapshot.height;
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = snapshot;
			Texture2D texture2D = new Texture2D(width, height);
			texture2D.anisoLevel = 2;
			texture2D.ReadPixels(new Rect(0f, 0f, (float)width, (float)height), 0, 0);
			texture2D.Apply(false);
			RenderTexture.ReleaseTemporary(snapshot);
			RenderTexture.active = active;
			return texture2D;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00039490 File Offset: 0x00037690
		private static Camera SetupSnapshotAbove(int pixel_width, int pixel_height, Vector3 origin, float target_width, float target_height, float near = -10f, float far = 10f)
		{
			return Snapshot.SetupSnapshotCamera(pixel_width, pixel_height, origin, -Vector3.up, Vector3.forward, target_width, target_height, near, far);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x000394BC File Offset: 0x000376BC
		private static Camera SetupSnapshotCamera(int pixel_width, int pixel_height, Vector3 origin, Vector3 cam_forward, Vector3 cam_up, float target_width, float target_height, float near = -10f, float far = 10f)
		{
			Camera snapshotCamera = Snapshot.SnapshotCamera;
			snapshotCamera.transform.position = origin - cam_forward;
			snapshotCamera.transform.rotation = Quaternion.LookRotation(cam_forward, cam_up);
			snapshotCamera.aspect = (float)pixel_width / (float)pixel_height;
			snapshotCamera.orthographicSize = target_height;
			snapshotCamera.nearClipPlane = near;
			snapshotCamera.farClipPlane = far;
			return snapshotCamera;
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00039518 File Offset: 0x00037718
		public static void Blur(RenderTexture source, Material blurMaterial)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height);
			Graphics.Blit(source, temporary, blurMaterial, 0);
			Graphics.Blit(temporary, source, blurMaterial, 1);
			RenderTexture.ReleaseTemporary(temporary);
		}

		// Token: 0x04000BD8 RID: 3032
		public static List<Texture2D> DebugSnapshotHistory;

		// Token: 0x04000BD9 RID: 3033
		private static int _SnapshotLayer;

		// Token: 0x04000BDA RID: 3034
		private static LayerMask _SnapshotLayerMask;

		// Token: 0x04000BDB RID: 3035
		private static int _SnapshotTemporaryLayer;

		// Token: 0x04000BDC RID: 3036
		private static Camera _SnapshotCamera;
	}
}
