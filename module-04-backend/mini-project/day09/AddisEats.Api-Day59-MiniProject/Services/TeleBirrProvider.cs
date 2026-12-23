namespace AddisEats.Api.Services;

// Exercise version: no real network call is made.
public class TeleBirrProvider : IPaymentProvider
{
    public bool Charge(string phone, decimal amountEtb)
        => !string.IsNullOrWhiteSpace(phone) && amountEtb > 0m;
}
