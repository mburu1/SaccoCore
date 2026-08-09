using AutoMapper;
using SaccoCore.Application.Loans.Queries.GetLoanSchedule;
using SaccoCore.Application.Members.Queries.GetMemberById;
using SaccoCore.Domain.Loans;
using SaccoCore.Domain.Members;

namespace SaccoCore.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Status maps via AutoMapper's default enum-to-string conversion.
        CreateMap<Member, MemberDto>();

        CreateMap<AmortizationScheduleEntry, AmortizationScheduleEntryDto>();
    }
}
