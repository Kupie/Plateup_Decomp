using System;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200058F RID: 1423
	public class ViewBoundsMaintainer
	{
		// Token: 0x06001117 RID: 4375 RVA: 0x00047863 File Offset: 0x00045A63
		public ViewBoundsMaintainer(CinemachineTargetGroup target_group)
		{
			this.TargetGroup = target_group;
			this.Targets = new List<CinemachineTargetGroup.Target>();
			this.DefaultTargets = target_group.m_Targets.ToList<CinemachineTargetGroup.Target>();
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00047890 File Offset: 0x00045A90
		public void Update(IObjectView view, MaintainInViewData mvd)
		{
			Transform transform = view.GameObject.transform;
			if (mvd.ShouldMaintain)
			{
				using (List<CinemachineTargetGroup.Target>.Enumerator enumerator = this.Targets.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.target == transform)
						{
							return;
						}
					}
				}
				this.Targets.Add(new CinemachineTargetGroup.Target
				{
					radius = mvd.Radius,
					target = transform,
					weight = 1f
				});
			}
			else
			{
				foreach (CinemachineTargetGroup.Target target in this.Targets)
				{
					if (target.target == transform)
					{
						this.Targets.Remove(target);
						break;
					}
				}
			}
			if (this.Targets.Count == 0)
			{
				this.TargetGroup.m_Targets = this.DefaultTargets.ToArray();
				return;
			}
			this.TargetGroup.m_Targets = this.Targets.ToArray();
		}

		// Token: 0x04000E5E RID: 3678
		private CinemachineTargetGroup TargetGroup;

		// Token: 0x04000E5F RID: 3679
		private List<CinemachineTargetGroup.Target> Targets;

		// Token: 0x04000E60 RID: 3680
		private List<CinemachineTargetGroup.Target> DefaultTargets;
	}
}
