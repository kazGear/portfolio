using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class BodyMaterialsService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeRes>> Get()
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectBodyMaterials();

            return rows.Select(CodeRes.FromRow).ToArray();
        }
    }
}
