using System;

namespace Kitchen
{
	// Token: 0x020002AE RID: 686
	public struct FlagSorter
	{
		// Token: 0x06000863 RID: 2147 RVA: 0x00022972 File Offset: 0x00020B72
		public FlagSorter(TransferFlags proposal_flag, TransferFlags accept_flag)
		{
			this.Priority = 0;
			this.ProposalFlag = proposal_flag;
			this.AcceptFlag = accept_flag;
			this.SortIndex = 30;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00022996 File Offset: 0x00020B96
		public bool Sort(TransferFlags target)
		{
			return this.Sort(this.ProposalFlag, target);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x000229A5 File Offset: 0x00020BA5
		public bool SortReversed(TransferFlags target)
		{
			return this.SortReversed(this.ProposalFlag, target);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000229B4 File Offset: 0x00020BB4
		public bool SortAccept(TransferFlags target)
		{
			return this.Sort(this.AcceptFlag, target);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x000229C3 File Offset: 0x00020BC3
		public bool SortAcceptReversed(TransferFlags target)
		{
			return this.SortReversed(this.AcceptFlag, target);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x000229D2 File Offset: 0x00020BD2
		public bool SortEither(TransferFlags target)
		{
			return this.Sort(this.AcceptFlag | this.ProposalFlag, target);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x000229E8 File Offset: 0x00020BE8
		public bool SortEitherReversed(TransferFlags target)
		{
			return this.SortReversed(this.AcceptFlag | this.ProposalFlag, target);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00022A00 File Offset: 0x00020C00
		public bool Sort(TransferFlags flag_set, TransferFlags target_flag)
		{
			bool flag = (flag_set & target_flag) == target_flag;
			this.Priority = (flag ? this.Priority.AddPriority(this.SortIndex) : this.Priority.RemovePriority(this.SortIndex));
			this.SortIndex--;
			return flag;
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00022A50 File Offset: 0x00020C50
		public bool SortReversed(TransferFlags flag_set, TransferFlags target_flag)
		{
			bool flag = (flag_set & target_flag) != target_flag;
			this.Priority = (flag ? this.Priority.AddPriority(this.SortIndex) : this.Priority.RemovePriority(this.SortIndex));
			this.SortIndex--;
			return !flag;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00022AA6 File Offset: 0x00020CA6
		public static implicit operator int(FlagSorter p)
		{
			return p.Priority.Value;
		}

		// Token: 0x04000728 RID: 1832
		public Priority Priority;

		// Token: 0x04000729 RID: 1833
		public TransferFlags ProposalFlag;

		// Token: 0x0400072A RID: 1834
		public TransferFlags AcceptFlag;

		// Token: 0x0400072B RID: 1835
		private int SortIndex;
	}
}
