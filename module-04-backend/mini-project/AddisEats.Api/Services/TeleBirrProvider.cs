namespace AddisEats.Api.Services;

public class TeleBirrProvider : IPaymentProvider
{
    public string ProviderName => "TeleBirr";

    public string Charge(decimal amountEtb) =>
        $"Charged {amountEtb:N2} ETB via {ProviderName}.";
}
