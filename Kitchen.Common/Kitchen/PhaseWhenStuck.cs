using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200051B RID: 1307
	[RequireComponent(typeof(BoxCollider))]
	[RequireComponent(typeof(HingeJoint))]
	public class PhaseWhenStuck : MonoBehaviour
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x00012988 File Offset: 0x00010B88
		private MemoryManagerHandle Handle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00041244 File Offset: 0x0003F444
		private void Awake()
		{
			this.Joint = base.GetComponent<HingeJoint>();
			this.Collider = base.GetComponent<BoxCollider>();
			if (this.ReplaceRenderersDuringPhasing != null)
			{
				if (this.MaterialsReplaced == null)
				{
					this.MaterialsReplaced = new List<Material>();
				}
				foreach (Renderer renderer in this.ReplaceRenderersDuringPhasing)
				{
					this.MaterialsReplaced.Add(renderer.material);
					this.Handle.Register<Material>(renderer.material);
				}
			}
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x000412EC File Offset: 0x0003F4EC
		private void SetMaterials(bool is_phased)
		{
			if (this.ReplaceRenderersDuringPhasing == null)
			{
				return;
			}
			if (this.PhaseMaterial == null)
			{
				return;
			}
			for (int i = 0; i < this.ReplaceRenderersDuringPhasing.Count; i++)
			{
				Renderer renderer = this.ReplaceRenderersDuringPhasing[i];
				if (is_phased)
				{
					renderer.sharedMaterial = this.PhaseMaterial;
				}
				else
				{
					renderer.material = this.MaterialsReplaced[i];
				}
			}
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00041358 File Offset: 0x0003F558
		private void Update()
		{
			if (this.PhaseTime > 0f)
			{
				this.PhaseTime -= Time.deltaTime;
				if (this.PhaseTime <= 0f)
				{
					this.OpenTimer = 0f;
					this.SetMaterials(false);
					this.Collider.enabled = true;
				}
				return;
			}
			if (Mathf.Abs(this.Joint.angle - this.Joint.spring.targetPosition) > 10f)
			{
				this.OpenTimer += Time.deltaTime;
				if (this.OpenTimer > 4f)
				{
					this.PhaseTime = 3f;
					this.SetMaterials(true);
					this.Collider.enabled = false;
					return;
				}
			}
			else
			{
				this.OpenTimer = 0f;
			}
		}

		// Token: 0x04000D0E RID: 3342
		public HingeJoint Joint;

		// Token: 0x04000D0F RID: 3343
		public BoxCollider Collider;

		// Token: 0x04000D10 RID: 3344
		public float OpenTimer;

		// Token: 0x04000D11 RID: 3345
		public float PhaseTime;

		// Token: 0x04000D12 RID: 3346
		public Material PhaseMaterial;

		// Token: 0x04000D13 RID: 3347
		public List<Renderer> ReplaceRenderersDuringPhasing = new List<Renderer>();

		// Token: 0x04000D14 RID: 3348
		private List<Material> MaterialsReplaced = new List<Material>();
	}
}
