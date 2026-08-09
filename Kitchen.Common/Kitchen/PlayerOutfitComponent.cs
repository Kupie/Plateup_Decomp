using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003FD RID: 1021
	public class PlayerOutfitComponent : MonoBehaviour
	{
		// Token: 0x06000B73 RID: 2931 RVA: 0x000336C5 File Offset: 0x000318C5
		private void Start()
		{
			if (this.Source != null)
			{
				this.SetupBones(this.Source);
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x000336E4 File Offset: 0x000318E4
		public void SetHatVisibility(bool visible)
		{
			if (this.Hats == null)
			{
				return;
			}
			foreach (Renderer renderer in this.Hats)
			{
				if (renderer != null)
				{
					renderer.gameObject.SetActive(visible);
				}
			}
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00033750 File Offset: 0x00031950
		public void SetupBones(SkinnedMeshRenderer source)
		{
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in this.Renderers)
			{
				skinnedMeshRenderer.bones = source.bones;
				skinnedMeshRenderer.updateWhenOffscreen = true;
			}
			foreach (Transform transform in source.bones)
			{
				if (transform.name == "Head" && this.AttachToHeadBone != null)
				{
					this.AttachToHeadBone.transform.parent = transform.transform;
					this.AttachToHeadBone.transform.Reset();
				}
			}
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0003380C File Offset: 0x00031A0C
		private void OnDestroy()
		{
			if (this.AttachToHeadBone != null)
			{
				global::UnityEngine.Object.Destroy(this.AttachToHeadBone);
			}
		}

		// Token: 0x04000A7D RID: 2685
		public SkinnedMeshRenderer Source;

		// Token: 0x04000A7E RID: 2686
		public List<SkinnedMeshRenderer> Renderers = new List<SkinnedMeshRenderer>();

		// Token: 0x04000A7F RID: 2687
		public List<Renderer> Hats = new List<Renderer>();

		// Token: 0x04000A80 RID: 2688
		public GameObject AttachToHeadBone;
	}
}
