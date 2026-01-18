using HRManagement.Domain.Interfaces.Repositories.Requests;
using HRManagement.Domain.Interfaces.Specifications.Absraction;
using HRManagement.Domain.Models.Requests;
using HRManagement.Infrastructure.Data.Context;
using HRManagement.Infrastructure.Data.Repositories.Abstraction;

namespace HRManagement.Infrastructure.Data.Repositories.Users;
public class RequestRepository(
HRManagementDbContext context,
    ISpecificationCombiner<Request> specificationCombiner) :
    BaseRepository<Request, int>(context, specificationCombiner), IRequestRepository
{ 
}