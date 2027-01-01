using WebApi.Public.ResponseDtos;
using Repository.Guitar;

namespace WebApi.Public.Services
{
    public class MakersService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeRes>> Get()
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectMakers();

            return rows.Select(CodeRes.FromRow).ToArray();
        }
    }
}
