using WebApi.Public.RequestDtos;
using WebApi.Public.ResponseDtos;
using Repository.Guitar;

namespace WebApi.Public.Services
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
