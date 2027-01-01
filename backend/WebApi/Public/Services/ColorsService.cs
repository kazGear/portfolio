using WebApi.Public.ResponseDtos;
using Repository.Guitar;

namespace WebApi.Public.Services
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
