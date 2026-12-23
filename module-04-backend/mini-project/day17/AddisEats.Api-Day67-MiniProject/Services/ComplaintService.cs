using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class ComplaintService
{
    private static readonly List<Complaint> Complaints = new();
    private static readonly object Gate = new();

    public Complaint Add(int orderId, string text)
    {
        lock (Gate)
        {
            var complaint = new Complaint
            {
                Id = Complaints.Count == 0
                    ? 1 : Complaints.Max(c => c.Id) + 1,
                OrderId = orderId,
                Text = text
            };
            Complaints.Add(complaint);
            return complaint;
        }
    }
}
