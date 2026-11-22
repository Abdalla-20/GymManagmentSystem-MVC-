namespace GymManagmentSystem.BLL.Services.Booking.ViewModels
{
    public class MemberForSessionViewModel
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public int sessionId { get; set; }
        public int BookingDate { get; set; }
        public bool IsAttended { get; set; }
    }
}
