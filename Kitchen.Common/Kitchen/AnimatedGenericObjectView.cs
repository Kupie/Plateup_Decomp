using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200059A RID: 1434
	public class AnimatedGenericObjectView : GenericObjectView
	{
		// Token: 0x06001124 RID: 4388 RVA: 0x00047C36 File Offset: 0x00045E36
		public override void Remove()
		{
			if (this.Animator != null)
			{
				this.Animator.Play("Remove");
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00047C56 File Offset: 0x00045E56
		[UsedImplicitly]
		public void RemoveAnimationComplete()
		{
			this.MarkedForRemoval = true;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x00047C5F File Offset: 0x00045E5F
		private void Update()
		{
			if (this.MarkedForRemoval)
			{
				base.Remove();
			}
		}

		// Token: 0x04000EB6 RID: 3766
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000EB7 RID: 3767
		private bool MarkedForRemoval;
	}
}
