using CSLib.Database;
using PublicApi.ResponseDtos;
using CSLib.Database;
using PublicApi.Sql;

namespace PublicApi.Services
{
    public class ColorsService
    {
        private readonly IDatabase _posgre;

        public ColorsService(IConfiguration Configuration)
        {
            _posgre = new PostgreSQL(ConnectionString.Get(Configuration));
        }

        public async Task<IEnumerable<CodeResponse>> Get()
        {
            IEnumerable<CodeResponse> colors = await _posgre.Select<CodeResponse>(ColorsSQL.GetColors());
            return colors;
        }
    }
}
