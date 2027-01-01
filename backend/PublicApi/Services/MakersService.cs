using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class MakersService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeResponse>> Get()
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectMakers();

            return rows.Select(CodeResponse.FromRow).ToArray();
        }
    }
}
