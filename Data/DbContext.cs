using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClientFlow.Data;

public class ClientFlowContext : IdentityDbContext
{
    public ClientFlowContext(DbContextOptions<ClientFlowContext> options)
    : base(options)
    {
    }
}

