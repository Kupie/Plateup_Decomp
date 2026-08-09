using System;

namespace Photon.Chat
{
	// Token: 0x02000015 RID: 21
	public class ErrorCode
	{
		// Token: 0x040000A1 RID: 161
		public const int Ok = 0;

		// Token: 0x040000A2 RID: 162
		public const int OperationNotAllowedInCurrentState = -3;

		// Token: 0x040000A3 RID: 163
		public const int InvalidOperationCode = -2;

		// Token: 0x040000A4 RID: 164
		public const int InternalServerError = -1;

		// Token: 0x040000A5 RID: 165
		public const int InvalidAuthentication = 32767;

		// Token: 0x040000A6 RID: 166
		public const int GameIdAlreadyExists = 32766;

		// Token: 0x040000A7 RID: 167
		public const int GameFull = 32765;

		// Token: 0x040000A8 RID: 168
		public const int GameClosed = 32764;

		// Token: 0x040000A9 RID: 169
		public const int ServerFull = 32762;

		// Token: 0x040000AA RID: 170
		public const int UserBlocked = 32761;

		// Token: 0x040000AB RID: 171
		public const int NoRandomMatchFound = 32760;

		// Token: 0x040000AC RID: 172
		public const int GameDoesNotExist = 32758;

		// Token: 0x040000AD RID: 173
		public const int MaxCcuReached = 32757;

		// Token: 0x040000AE RID: 174
		public const int InvalidRegion = 32756;

		// Token: 0x040000AF RID: 175
		public const int CustomAuthenticationFailed = 32755;

		// Token: 0x040000B0 RID: 176
		public const int AuthenticationTicketExpired = 32753;
	}
}
