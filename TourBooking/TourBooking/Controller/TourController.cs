

using Service.Services;
using Service.Services.IServices;

namespace TourBooking.Controller
{
    internal class TourController
    {
        private readonly ITourService _tourService;
        public TourController()
        {
            _tourService = new TourService();
        }
    }
}
