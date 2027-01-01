using PublicApi.RequestDtos;
using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class SeriesService(GuitarCatalogRepository repository)
    {
        public async Task<IEnumerable<CodeRes>> Get(SeriesReq req)
        {
            IEnumerable<GuitarCodeRow> rows = await repository.SelectSeries(req.MakerCd);

            return rows.Select(CodeRes.FromRow).ToArray();
        }
    }
}
