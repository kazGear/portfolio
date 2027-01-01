using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class ColorsService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeRes>> Get()
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectColors();

            return rows.Select(CodeRes.FromRow).ToArray();
        }
    }
}
