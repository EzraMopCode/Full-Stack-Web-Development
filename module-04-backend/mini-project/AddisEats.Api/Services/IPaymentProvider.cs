namespace AddisEats.Api.Services;

public interface IPaymentProvider
{
    string ProviderName { get; }
    string Charge(decimal amountEtb);
}
