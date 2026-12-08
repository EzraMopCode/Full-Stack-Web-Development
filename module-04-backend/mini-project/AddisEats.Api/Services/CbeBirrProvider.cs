namespace AddisEats.Api.Services;

public class CbeBirrProvider : IPaymentProvider
{
    public string ProviderName => "CBE Birr";

    public string Charge(decimal amountEtb) =>
        $"Charged {amountEtb:N2} ETB via {ProviderName}.";
}
