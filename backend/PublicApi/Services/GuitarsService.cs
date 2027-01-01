using PublicApi.RequestDtos;
using PublicApi.ResponseDtos;
using Repository.Guitar;

namespace PublicApi.Services
{
    public class GuitarsService
    {
        private readonly GuitarRepository _repository;

        public GuitarsService(GuitarRepository repository)
        {
            _repository = repository;
        }

        public async Task<GuitarsResponse> Get(GuitarsRequest req)
        {
            var search = new GuitarSearch(
                req.MakerCd,
                req.Name,
                req.Series,
                req.ColorCd,
                req.Color,
                req.BodyMaterialTopCd,
                req.BodyMaterialBackCd,
                req.MinPrice,
                req.MaxPrice,
                req.Order,
                req.Sort,
                req.Page,
                req.PageSize);
            var (guitars, totalCount) = await _repository.SelectGuitars(search);

            GuitarsResponse res = new GuitarsResponse()
            {
                TotalCount = totalCount,
                Page       = req.Page,
                PageSize   = req.PageSize,
                TotalPages = (int)Math.Ceiling((decimal)totalCount / (decimal)req.PageSize),
                HasPrev    = req.Page > 1,
                HasNext    = req.Page * req.PageSize < totalCount,
                Guitars    = guitars.Select(GuitarResponse.FromRow).ToArray(),
            };
            return res;
        }
    }
}
