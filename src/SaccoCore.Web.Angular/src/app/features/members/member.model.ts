// Mirrors SaccoCore.Domain.Members.MemberStatus (returned as a string via AutoMapper).
export type MemberStatus = 'PendingKyc' | 'Active' | 'Dormant' | 'Suspended' | 'Exited';

// Mirrors SaccoCore.Application.Members.Queries.GetMemberById.MemberDto.
export interface Member {
  id: string;
  memberNumber: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  status: MemberStatus;
}

// Mirrors SaccoCore.Application.Members.Commands.CreateMember.CreateMemberCommand.
export interface CreateMemberRequest {
  firstName: string;
  lastName: string;
  nationalId: string;
  phoneNumber: string;
  email: string | null;
  dateOfBirth: string; // yyyy-MM-dd, binds to a .NET DateOnly
}
