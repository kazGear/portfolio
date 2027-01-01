using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class BodyMaterialsService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeResponse>> Get()
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectBodyMaterials();

            return rows.Select(CodeResponse.FromRow).ToArray();
        }
    }
}
