using TravelHospitality.Api.Models;

namespace TravelHospitality.Api.Services;

public class BookingService
{
    private readonly Store _store;
    public BookingService(Store store) => _store = store;

    public BookingDto ToDto(Booking b) => new(b.Id, b.ListingId,
        b.CheckIn, b.CheckOut, b.Guests, b.TotalEtb,
        b.Status.ToString());

    // Returns (booking, errorCode, status).
    public (Booking?, string?, int) Create(int listingId,
        int guestId, BookingRequest req)
    {
        lock (_store.Gate)
        {
            var listing = _store.Listings
                .FirstOrDefault(l => l.Id == listingId);
            if (listing is null)
                return (null, "LISTING_NOT_FOUND", 404);
            if (req.CheckOut <= req.CheckIn)
                return (null, "DATES_INVALID", 422);
            if (req.CheckIn < DateOnly.FromDateTime(DateTime.UtcNow))
                return (null, "CHECKIN_IN_PAST", 422);
            if (req.CheckOut.DayNumber - req.CheckIn.DayNumber > 90)
                return (null, "STAY_TOO_LONG", 422);
            if (req.Guests > listing.MaxGuests)
                return (null, "TOO_MANY_GUESTS", 422);
            // Hard rule: no overlapping confirmed booking.
            var clash = _store.Bookings.Any(b =>
                b.ListingId == listingId &&
                b.Status == BookingStatus.Confirmed &&
                req.CheckIn < b.CheckOut &&
                b.CheckIn < req.CheckOut);
            if (clash)
                return (null, "BOOKING_TIME_TAKEN", 409);
            var nights = req.CheckOut.DayNumber -
                         req.CheckIn.DayNumber;
            var booking = new Booking
            {
                Id = _store.Bookings.Count == 0
                    ? 1 : _store.Bookings.Max(b => b.Id) + 1,
                ListingId = listingId,
                GuestId = guestId,
                CheckIn = req.CheckIn,
                CheckOut = req.CheckOut,
                Guests = req.Guests,
                TotalEtb = nights * listing.PricePerNightEtb
            };
            _store.Bookings.Add(booking);
            return (booking, null, 201);
        }
    }
}
