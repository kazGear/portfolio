using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class ColorsService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeResponse>> Get()
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectColors();

            return rows.Select(CodeResponse.FromRow).ToArray();
        }
    }
}
