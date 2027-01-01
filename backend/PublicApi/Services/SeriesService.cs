using PublicApi.RequestDtos;
using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class SeriesService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeResponse>> Get(SeriesRequest req)
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectSeries(req.MakerCd);

            return rows.Select(CodeResponse.FromRow).ToArray();
        }
    }
}
