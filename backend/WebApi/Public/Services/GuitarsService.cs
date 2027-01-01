using WebApi.Public.RequestDtos;
using WebApi.Public.ResponseDtos;
using Repository.Guitar;

namespace WebApi.Public.Services
{
    public class GuitarsService
    {
        private readonly GuitarRepository _repository;

        public GuitarsService(GuitarRepository repository)
        {
            _repository = repository;
        }

        public async Task<GuitarsRes> Get(GuitarsReq req)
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

            GuitarsRes res = new GuitarsRes()
            {
                TotalCount = totalCount,
                Page       = req.Page,
                PageSize   = req.PageSize,
                TotalPages = (int)Math.Ceiling((decimal)totalCount / (decimal)req.PageSize),
                HasPrev    = req.Page > 1,
                HasNext    = req.Page * req.PageSize < totalCount,
                Guitars    = guitars.Select(GuitarRes.FromRow).ToArray(),
            };
            return res;
        }
    }
}
